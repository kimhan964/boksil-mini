using System;
using System.Linq;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Mini {
 const int Climb=19,Roll=20,Drink=21,Sprout=22,Pajama=23,Leaf=24,Sofa=25,Bed=26,Plush=27,Carry=28,Struggle=29,Recover=30,Idle=31,Walk=32,Run=33,Spin=34,MouseToy=35,BallToy=36,Acorn=37;
 static readonly int[] actionsByCard={Peek,Climb,Idle,Walk,Run,11,Stumble,3,7,4,Doze,Bed,Pajama,Roll,Fly,Look,0,Drink,Plush,Leaf,BallToy,MouseToy,Plush,6,6,7,Sofa,1,6,Sprout,Carry,Struggle,10,9,Recover,Slide,Overhead,KickOff};
 const int ActionCount=KickOff+1;
 readonly Dictionary<string,Bitmap> icons=new Dictionary<string,Bitmap>();
 Bitmap IconArt(string key){return icons[key=="toy_plush"?"carrot-plush":key];}
 List<string[]> cards=new List<string[]>(),homeItems=new List<string[]>(),foods=new List<string[]>();
 Bitmap foodSheet;
 void LoadCompanion(){
  var asm=typeof(Mini).Assembly;
  using(var pack=new BinaryReader(asm.GetManifestResourceStream("mini-icons.pack"))){
   while(pack.BaseStream.Position<pack.BaseStream.Length){
    string key=pack.ReadString();
    using(var stream=new MemoryStream(pack.ReadBytes(pack.ReadInt32())))
    using(var source=new Bitmap(stream))icons.Add(key,new Bitmap(source));
   }
  }
  using(var input=asm.GetManifestResourceStream("foods.png"))using(var source=new Bitmap(input))foodSheet=new Bitmap(source);
  using(var reader=new StreamReader(asm.GetManifestResourceStream("catalog.txt"))){
   while(!reader.EndOfStream){
    var r=reader.ReadLine().Split('|');if(r[0]=="a")cards.Add(r);if(r[0]=="h")homeItems.Add(r);if(r[0]=="f")foods.Add(r);
   }
  }
  cards.Add("a|미니 벽놀이|벽에 매달렸다 주르륵|mini/slide||0|벽을 오르다 잠깐 멈춰 아래를 보고 주르륵 미끄러져요.".Split('|'));
  cards.Add("a|미니 벽놀이|구슬 그네로 화면 건너기|mini/swing||0|화면 위로 올라가 구슬 그네를 타고 반대편 벽으로 건너가요.".Split('|'));
  cards.Add("a|미니 벽놀이|벽을 차고 폴짝|mini/kick||0|뒷발로 벽을 밀어 바닥으로 폴짝 뛰어내려요.".Split('|'));
  LoadBond();
 }
 int[] bond=new int[16],growth=new int[16];
 string[] nick=new string[16];
 Dictionary<string,long> lastAward=new Dictionary<string,long>();
 int Points {get{return bond.Sum();}}
 bool autoPlay=true;
 string placed="";
 int food=-1;
 string BondPath{get{return Path.Combine(dataRoot,"companion-v1.txt");}}
 string LabelFor(int i){return string.IsNullOrWhiteSpace(nick[i])?names[i]:nick[i];}
 void LoadBond(){
  if(testing||!File.Exists(BondPath))return;
  try{
   string[] lines=File.ReadAllLines(BondPath);
   for(int i=0;i<16&&i<lines.Length;i++){
    var s=lines[i].Split('|');if(s.Length<3)continue;
    int.TryParse(s[0],out bond[i]);int.TryParse(s[1],out growth[i]);nick[i]=s[2];
   }
   if(lines.Length>16)autoPlay=lines[16]!="off";
   if(lines.Length>17&&homeItems.Any(r=>r[1]==lines[17]&&Points>=int.Parse(r[3])))placed=lines[17];
   foreach(string l in lines.Skip(18)){var p=l.Split('|');long t;if(p.Length==2&&long.TryParse(p[1],out t))lastAward[p[0]]=t;}
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void SaveBond(){
  if(testing)return;
  try{
   Directory.CreateDirectory(dataRoot);
   var rows=new List<string>();for(int i=0;i<16;i++)rows.Add(bond[i]+"|"+growth[i]+"|"+nick[i]);
   rows.Add(autoPlay?"on":"off");rows.Add(placed);
   foreach(var p in lastAward)rows.Add(p.Key+"|"+p.Value);
   File.WriteAllLines(BondPath+".tmp",rows);
   if(File.Exists(BondPath))File.Replace(BondPath+".tmp",BondPath,null);else File.Move(BondPath+".tmp",BondPath);
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void Earn(string kind){
  string key=species+"-"+kind;
  long now=DateTime.UtcNow.Ticks,t;int interval=kind.StartsWith("home_")||kind=="bowl"||kind=="water"?45:8;
  if(lastAward.TryGetValue(key,out t)&&now>=t&&now-t<TimeSpan.TicksPerSecond*interval)return;
  lastAward[key]=now;
  int before=Points,n=kind=="ball"||kind=="hand_feed"||kind=="snack"||kind=="cuddle"?2:1;
  bond[species]=Math.Min(9999,bond[species]+n);
  if(kind!="follow"&&kind!="rub"&&kind!="basket"&&kind!="decorate")growth[species]+=n;
  SaveBond();
  if(testing)return;
  var rewards=homeItems.Where(r=>int.Parse(r[3])>before&&int.Parse(r[3])<=Points).Select(r=>r[2]).ToList();
  if(before<8&&Points>=8)rewards.Add("데굴데굴 굴러가기");
  if(before<20&&Points>=20)rewards.Add("프로펠러 비행");
  if(rewards.Count>0)hint.Show("해금  ·  "+string.Join(", ",rewards),this,0,4,2400);
 }
 bool Available(int a){return Points>=(a==Roll?8:a==Fly?20:a==Bed?30:a==BallToy?4:a==MouseToy?10:0);}
 void Perform(int a){
  if(!Available(a))return;
  if(a==BallToy||a==MouseToy){BeginGame(a==BallToy?Game.Ball:Game.Mouse);return;}
  if(a==Peek||OnWall(a)||a==Fly||a==Roll||a==Run||a==Walk){
   if(!outside)Toggle();BeginGame(Game.Roam);
  }
  Care(a);
  if(a==0)Earn("hand_feed");if(a==1)Earn("home_groom");if(a==2||a==Doze)Earn("doze");
  if(a==3)Earn("pet");if(a==Drink)Earn("water");if(a==Sprout)Earn("plant");
  if(a==Sofa||a==Bed)Earn("home_rest");if(a==6)Earn("home_read");if(a==7)Earn("home_music");
  if(a==11)Earn("playful");if(a==Plush)Earn("basket");if(a==Acorn)Earn("acorn");
 }
}
