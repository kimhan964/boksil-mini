using System;
using System.Drawing;
using System.Linq;

partial class Mini {
 const int FirstSecret=KickOff+1;
 const string SecretGroup="비밀 행동";
 sealed class Secret {
  public readonly string Key,Task,Name,Description;
  public readonly int Required,Practice,First,Second;
  public int Count;
  public bool Open {get{return Count>=Required;}}
  public Secret(string key,string task,int practice,int required,string name,int first,int second,string description){
   Key=key;Task=task;Practice=practice;Required=required;Name=name;First=first;Second=second;Description=description;
  }
 }
 // Keys are also the stable save identifiers. Progress belongs to the household.
 readonly Secret[] secrets={
  new Secret("pet","쓰다듬기",3,2,"하트 폴짝",3,11,"눈을 살짝 감았다가 하트를 뿌리며 폴짝 뛰어요."),
  new Secret("hand_feed","밥 주기",0,3,"배부른 낮잠",Stretch,Doze,"배가 부르면 쭉 기지개를 켜고 달콤한 꿈을 꿔요."),
  new Secret("home_groom","목욕하기",1,2,"거품 톡톡",8,11,"춤추다가 둥실 뜬 비눗방울을 톡 터뜨려요."),
  new Secret("playful","폴짝 점프",11,3,"꽃잎 술래잡기",Butterfly,Spin,"나비를 따라 뛰다가 흩날리는 꽃잎과 함께 통통 튀어요."),
  new Secret("home_read","책 읽기",6,3,"꿈속 책방",6,Doze,"책을 읽다 꾸벅꾸벅, 이야기 속 별들이 떠올라요."),
  new Secret("home_music","작은 노래",7,4,"무지개 앙코르",7,8,"노래가 끝나면 알록달록한 음표에 맞춰 춤을 춰요.")
 };
 int ActionCount {get{return FirstSecret+secrets.Length;}}
 Secret SecretFor(int action){return action>=FirstSecret&&action<ActionCount?secrets[action-FirstSecret]:null;}
 int[] WithSecrets(int[] actions){return actions.Concat(Enumerable.Range(FirstSecret,secrets.Length)).ToArray();}
 int FirstSecretCard {get{return cards.Count-secrets.Length;}}
 int NextSecret(){
  int next=Enumerable.Range(0,secrets.Length).Where(i=>!secrets[i].Open)
   .OrderByDescending(i=>(double)secrets[i].Count/secrets[i].Required).FirstOrDefault();
  return FirstSecretCard+next;
 }
 static int IntervalFor(string key){return key.StartsWith("home_")||key=="bowl"||key=="water"?45:8;}
 int WaitSeconds(int id,string key,long now){
  long last;
  if(!lastAward.TryGetValue(id+"-"+key,out last)||now<last)return 0;
  return Math.Max(0,IntervalFor(key)-(int)((now-last)/TimeSpan.TicksPerSecond));
 }
 void LoadSecrets(string[] rows){
  // Legacy saves have a last-award timestamp per pet and activity, not a lifetime total.
  foreach(var rule in secrets){
   string prefix="action|"+rule.Key+"|";
   string row=rows.Skip(18).FirstOrDefault(r=>r.StartsWith(prefix,StringComparison.Ordinal));
   int count=0;
   if(row!=null)int.TryParse(row.Substring(prefix.Length),out count);
   else count=Enumerable.Range(0,bond.Length).Count(id=>lastAward.ContainsKey(id+"-"+rule.Key));
   rule.Count=Math.Min(rule.Required,Math.Max(0,count));
  }
 }
 // Only render the two component poses. Playing or previewing a reward never performs care.
 void DrawSecret(Graphics g,int id,Secret rule,double seconds,int cx,int foot,int size,bool preview){
  int split=Duration(rule.First);
  double time=seconds*20%(split+Duration(rule.Second));
  bool finale=time>=split;
  DrawAction(g,id,finale?rule.Second:rule.First,(finale?time-split:time)/20,cx,foot,size,preview);
  var state=g.Save();
  g.TranslateTransform(cx,foot);
  float scale=ActionWidth(id,size,preview)/183f;
  g.ScaleTransform(scale,scale);
  for(int i=0;i<4;i++){
   int t=((int)time-i*9)%36;
   if(t<0||t>31||time>split+Duration(rule.Second)-4)continue;
   int side=i%2==0?-1:1;
   int x=side*(70+Round(7*Math.Sin(t*.21+i)));
   int y=-62-3*t;
   int u=t<4||t>26?2:3;
   if(!finale&&side>0&&(rule.First==3||rule.First==Butterfly))continue;
   if(rule.First==7&&!finale)continue;
   switch(rule.Key){
    case "pet":
     Tile(g,x-3*u,y,u,".00.00./0210110/0111110/.01110./..010../...0...",brown,i<2?Color.HotPink:Color.LightCoral,Color.White);break;
    case "hand_feed":
     if(side<0)Tile(g,x-3*u,y,u,"..000../.010.../0110.../0110..0/0111001/.011110/..0000.",Color.Peru,Color.Khaki);
     else Star(g,x-7,y);break;
    case "home_groom":
     if(t>24)Star(g,x-7,y);
     else Tile(g,x-3*u,y,u,"..000../.02210./0211110/0211110/0111120/.01110./..000..",Color.SteelBlue,Color.PaleTurquoise,Color.White);break;
    case "playful":
     Tile(g,x-3*u,-213-y,u,"..00../.0110./011110/012210/.0110./..00..",Color.IndianRed,Color.LightPink,Color.LemonChiffon);break;
    case "home_music":
     Note(g,x-10,y,i==0?Color.LightCoral:i==1?Color.Gold:i==2?Color.Aquamarine:Color.Plum);break;
    default:Star(g,x-7,y);break;
   }
  }
  g.Restore(state);
 }
}
