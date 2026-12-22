using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;

partial class Mini {
 Hub hub;
 bool quickMenu;
 bool MenuOpen {get{return ContextMenuStrip.Visible||hub!=null&&hub.Visible;}}
 void ShowHub(int tab){
  if(hub==null||hub.IsDisposed)hub=new Hub(this);
  hub.TopMost=TopMost;
  if(!hub.Visible){
   var r=Area();int x=Right+10+hub.Width<=r.Right?Right+10:Left-hub.Width-10;
   hub.Location=new Point(Math.Max(r.Left,x),Math.Max(r.Top,Math.Min(r.Bottom-hub.Height,Top+Height/2-hub.Height/2)));
   hub.Show(this);
  }
  hub.Page(tab);hub.Activate();
 }
 void Dish(Graphics g,int id,int cx,int y){
  g.DrawImage(foodSheet,new Rectangle(cx-28,y-43,56,50),new Rectangle(id%10*64,id/10*64,64,64),GraphicsUnit.Pixel);
 }
 void UseFurniture(string id){
  var entry=homeItems.Find(r=>r[1]==id);
  if(entry==null||int.Parse(entry[3])>Points)return;
  if(id=="toy_mouse"||id=="toy_ball"){Perform(id=="toy_mouse"?MouseToy:BallToy);return;}
  if(outside)Toggle();
  placed=id;SaveBond();
  switch(id){
   case "daybed":Perform(Bed);break;
   case "toy_plush":Perform(Plush);break;
   case "table":Perform(Drink);break;
   case "shelf":case "reading_chair":case "wall_shelf":Perform(6);break;
   case "bathtub":Perform(1);break;
   case "record_player":case "turntable":Perform(7);break;
   case "sofa":case "window_seat":Perform(Sofa);break;
   case "plant_stand":Perform(Sprout);break;
   case "play_rug":Perform(11);break;
   case "lamp":case "fireplace":Perform(Doze);break;
   default:Perform(Look);Earn("decorate");break;
  }
 }
 class Hub:Form {
  Mini m; int page,selected,previewAnimal,foodGroup;
  bool paused,flip;double elapsed;DateTime last;
  Panel body;Timer timer=new Timer();
  Label title,summary,progress,status,description;
  Button run,pause;ComboBox picker;
  PictureBox preview;
  List<Button> tiles=new List<Button>();
  static Color Paper=ColorTranslator.FromHtml("#faf8f3"),Ink=ColorTranslator.FromHtml("#59493d"),Honey=ColorTranslator.FromHtml("#ead4bd"),Pale=ColorTranslator.FromHtml("#f2f0e9"),Mint=ColorTranslator.FromHtml("#deecdf");
  static Font Small=new Font("Malgun Gothic",9),Strong=new Font("Malgun Gothic",10,FontStyle.Bold),Big=new Font("Malgun Gothic",14,FontStyle.Bold);
  public Hub(Mini owner){
   m=owner;Text="복슬복슬 미니 · 함께하는 하루";BackColor=Paper;ForeColor=Ink;Font=Small;
   AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;
   StartPosition=FormStartPosition.Manual;ClientSize=new Size(634,Math.Min(698,m.Area().Height-62));
   KeyPreview=true;KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Hide();};
   FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}};
   timer.Interval=50;timer.Tick+=(s,e)=>{
    var now=DateTime.UtcNow;if(!paused)elapsed+=(now-last).TotalSeconds;last=now;
    if(preview!=null&&!preview.IsDisposed)preview.Invalidate();
   };
   VisibleChanged+=(s,e)=>{last=DateTime.UtcNow;timer.Enabled=Visible;};
   Disposed+=(s,e)=>timer.Dispose();
  }
  static void Clear(Control parent){
   while(parent.Controls.Count>0){var c=parent.Controls[0];parent.Controls.Remove(c);c.Dispose();}
  }
  Label Txt(Control parent,string value,int x,int y,int w,int h,Font font=null){
   var l=new Label{Text=value,Bounds=new Rectangle(x,y,w,h),TextAlign=ContentAlignment.MiddleLeft,Font=font??Small,ForeColor=Ink,BackColor=Color.Transparent,AutoEllipsis=true};
   parent.Controls.Add(l);return l;
  }
  Button Btn(Control parent,string text,int x,int y,int w,int h,Action action,Color? tint=null){
   var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,h),Font=Small,ForeColor=Ink,BackColor=tint??Color.White,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,UseVisualStyleBackColor=false};
   b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Honey;b.Click+=(s,e)=>action();
   b.Resize+=(s,e)=>RoundBox(b);parent.Controls.Add(b);RoundBox(b);return b;
  }
  void RoundBox(Control c){
   using(var p=new GraphicsPath()){
    int w=c.Width-1,h=c.Height-1;
    p.AddArc(0,0,20,20,180,90);p.AddArc(w-20,0,20,20,270,90);p.AddArc(w-20,h-20,20,20,0,90);p.AddArc(0,h-20,20,20,90,90);p.CloseFigure();
    var old=c.Region;c.Region=new Region(p);if(old!=null)old.Dispose();
   }
  }
  void SmallIcon(Button b,string key,int size){
   b.Image=new Bitmap(m.IconArt(key),size,size);b.TextImageRelation=TextImageRelation.ImageBeforeText;
   b.Disposed+=(s,e)=>b.Image.Dispose();
  }
  void Play(int a){Hide();m.Perform(a);}
  Panel PageBody(int top){
   var pane=new Panel{Bounds=new Rectangle(14,top,606,ClientSize.Height-top-14),AutoScroll=true,TabStop=true};
   Controls.Add(pane);return pane;
  }
  void Go(int n){BeginInvoke((Action)(()=>Page(n)));}
  public void Page(int n){
   SuspendLayout();page=n;preview=null;tiles.Clear();Clear(this);previewAnimal=m.species;
   var portrait=new PictureBox{Bounds=new Rectangle(17,8,65,68),SizeMode=PictureBoxSizeMode.Zoom,Image=m.species==0?m.poses[3]:m.friend};Controls.Add(portrait);
   title=Txt(this,m.LabelFor(m.species),91,8,235,32,Big);
   int points=m.growth[m.species];
   summary=Txt(this,(points>=36?"성체":points>=12?"중간":"새끼")+"  ·  교감 "+m.bond[m.species]+"     우리 집 교감 "+m.Points,93,40,300,26);
   Btn(this,n==4?"목록으로":"이름 짓기",347,19,83,37,()=>{if(n==4)Go(3);else NamePet();},Pale);
   picker=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Font=Strong,Bounds=new Rectangle(441,24,168,36)};
   if(n==4){portrait.Image=null;portrait.Paint+=(sender,args)=>m.DrawAction(args.Graphics,previewAnimal,Idle,0,32,64,65,true);}
   for(int i=0;i<16;i++)picker.Items.Add(m.LabelFor(i));
   picker.SelectedIndex=m.species;Controls.Add(picker);
   picker.SelectionChangeCommitted+=(s,e)=>{
    int id=picker.SelectedIndex;
    if(page==4){previewAnimal=id;portrait.Invalidate();RefreshCards();SelectCard(selected);return;}
    m.Pick(id);Go(page);
   };
   string[] tabs={"함께하기","식탁 준비","집 꾸미기","생활 기록"};
   string[] icons={"together","table","home","journal"};
   for(int i=0;i<4;i++){
    int j=i;var tab=Btn(this,tabs[i],15+i*152,78,145,44,()=>Go(j),(n==i||n==4&&i==3||n==5&&i==0)?Honey:Pale);
    SmallIcon(tab,"ui-"+icons[i],30);
   }
   if(n==4)Codex();else if(n==5)Daily();else if(n==2)Furnish();else if(n==1)Meals();else if(n==3)Journal();else Together();
   ResumeLayout(true);
  }
  void NamePet(){
   using(var f=new Form{Text="단짝 이름 짓기",ClientSize=new Size(325,164),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,BackColor=Paper,MaximizeBox=false,MinimizeBox=false}){
    Txt(f,"친구를 뭐라고 부를까요?  (1~10자)",16,10,300,32,Strong);
    var field=new TextBox{Text=m.LabelFor(m.species),Bounds=new Rectangle(18,52,287,30),MaxLength=10,Font=Strong};f.Controls.Add(field);
    Btn(f,"기본 이름",18,101,120,40,()=>field.Text=names[m.species],Pale);
    f.AcceptButton=Btn(f,"저장",152,101,151,40,()=>{var v=field.Text.Trim();if(v.Length>0&&!v.Contains("|")){m.nick[m.species]=v;m.SaveBond();f.Close();}},Honey);
    f.ShowDialog(this);Go(page);
   }
  }
  void Together(){
   body=PageBody(136);
   Txt(body,"오늘은 무얼 해볼까?",8,0,410,36,Big);
   Btn(body,m.outside?"기기 안으로 돌아가기":"바탕화면에 꺼내기",4,46,284,51,()=>{Hide();m.Toggle();},Mint);
   Btn(body,"다양한 행동",298,46,284,51,()=>Go(5),Honey);
   Btn(body,"행동 도감",4,105,284,51,()=>Go(4),Honey);
   Btn(body,tricks[m.species],298,105,284,51,()=>Play(5));
   Txt(body,"놀이감 꺼내기",8,170,490,31,Strong);
   string[] labels={"도토리 오뚝이","마우스 산책","포근한 러그 놀이","실뜨개 공 굴리기","생쥐 따라잡기","당근 애착 인형"};
   int[] req={0,0,0,4,10,0};int[] acts={Acorn,-1,11,BallToy,MouseToy,Plush};
   for(int i=0;i<labels.Length;i++){
    int k=i;bool open=m.Points>=req[k];
    Btn(body,labels[i]+(open?"":"   ·   잠김 "+m.Points+"/"+req[k]),4+i%2*294,209+i/2*48,284,41,()=>{
     if(!open){selected=k==3?20:21;Go(4);return;}
     Hide();if(k==1)m.BeginGame(Game.Follow);else m.Perform(acts[k]);
    },open?Color.White:Pale);
   }
   Btn(body,"자유롭게 뛰어놀기",4,362,284,42,()=>{Hide();if(!m.outside)m.Toggle();else m.BeginGame(Game.Roam);});
   Btn(body,"크기 · 항상 위 · 종료",298,362,284,42,()=>{Hide();m.quickMenu=true;try{m.ContextMenuStrip.Show(Cursor.Position);}finally{m.quickMenu=false;}});
   Txt(body,"쓰다듬기와 마우스 산책 +1   ·   직접 먹이기와 공놀이 +2\n모든 친구가 교감을 함께 모아요. 해금해도 점수는 그대로예요.",8,412,560,58);
  }
  void Daily(){
   body=PageBody(133);Txt(body,"다양한 행동",6,0,350,36,Big);
   var auto=new CheckBox{Text="쉬는 동안 다양한 행동 스스로 하기",Checked=m.autoPlay,Bounds=new Rectangle(294,4,285,30)};body.Controls.Add(auto);
   auto.CheckedChanged+=(s,e)=>{m.autoPlay=auto.Checked;m.SaveBond();};
   int[] ids={Climb,Slide,Overhead,KickOff,Peek,Stumble,Run,11,8,4,Look,Drink,7,6,Sprout,Pajama,Leaf,Roll,Fly,Spin,Butterfly,Stretch,Doze};
   string[] text={"벽을 짚고 오르내리기","벽에 매달렸다 주르륵","구슬 그네로 화면 건너기","벽을 차고 폴짝","화면 가장자리 빼꼼","앗, 넘어졌다 일어나기","신나게 달리기","폴짝 점프","기분 좋은 춤","잠깐 토라지기","궁금해서 빼꼼","차 한 모금","작은 노래","책 읽고 공부","새싹 돌보기","잠옷 입고 꾸벅","나뭇잎 방패 놀이","데굴데굴 굴러가기","대나무 프로펠러 비행","폴짝폴짝 춤","나비 따라가기","기지개","꾸벅꾸벅"};
   for(int i=0;i<ids.Length;i++){
    int a=ids[i];bool open=m.Available(a);
    Btn(body,text[i]+(open?"":"  ·  잠김 "+m.Points+"/"+(a==Roll?8:20)),4+i%2*293,98+i/2*48,284,41,()=>{if(open)Play(a);else{selected=a==Roll?13:14;Go(4);}},open?OnWall(a)?Mint:Color.White:Pale);
   }
   Btn(body,"달리다가 넘어지기",4,46,577,44,()=>{Play(Run);m.runningTrip=true;},Honey);
  }
  void Meals(){
   Txt(this,"식탁 준비",20,134,190,39,Big);
   string[] filters={"전체","정식","간식","음료"};
   for(int i=0;i<4;i++){int k=i;Btn(this,filters[i],228+i*97,134,90,36,()=>{foodGroup=k;Go(1);},foodGroup==k?Honey:Pale);}
   body=PageBody(185);int j=0;
   for(int i=0;i<m.foods.Count;i++){
    int k=i;var spec=m.foods[k];if(foodGroup!=0&&spec[3]!=filters[foodGroup])continue;
    var b=Btn(body,spec[2],j%3*196, j/3*90,188,82,()=>{Hide();m.Care(spec[3]=="음료"?Drink:0);m.food=k;m.Earn("hand_feed");});
    var img=new Bitmap(46,46);using(Graphics g=Graphics.FromImage(img))m.Dish(g,k,23,45);
    b.Image=img;b.TextImageRelation=TextImageRelation.ImageAboveText;b.Disposed+=(s,e)=>img.Dispose();j++;
   }
  }
  void Furnish(){
   Txt(this,"집 꾸미기",20,132,200,36,Big);Txt(this,"작은 방에 가구 한 개를 놓을 수 있어요.",20,168,440,26);
   Btn(this,"가구 넣어 두기",456,143,148,37,()=>{m.placed="";m.SaveBond();m.Invalidate();Go(2);},Pale);
   body=PageBody(205);int i=0;
   foreach(var row in m.homeItems.OrderBy(r=>int.Parse(r[3]))){
    string id=row[1];int need=int.Parse(row[3]);bool open=m.Points>=need;
    var b=Btn(body,row[2]+"\n"+(open?m.placed==id?"배치 중":"사용 가능":"잠김 · "+m.Points+" / "+need),i%3*196,i/3*118,188,110,()=>{Hide();m.UseFurniture(id);},open?Color.White:Pale);
    SmallIcon(b,id,54);b.TextImageRelation=TextImageRelation.ImageAboveText;b.Enabled=open;i++;
   }
  }
  void Journal(){
   body=PageBody(136);Txt(body,"생활 기록",6,0,270,41,Big);
   Btn(body,"행동 도감 열기",291,0,289,44,()=>Go(4),Honey);
   Txt(body,"우리 집 교감 "+m.Points+"   ·   같은 교감은 8초, 식사와 가구 이용은 45초마다 기록돼요.",6,52,580,36);
   int j=0;foreach(var r in m.homeItems.OrderBy(x=>int.Parse(x[3]))){
    int n=int.Parse(r[3]);string v=m.Points>=n?"해금 완료":(n-m.Points)+" 더 모으면 해금";
    Txt(body,r[2]+"     "+v,10,94+j*39,425,35,Strong);
    body.Controls.Add(new ProgressBar{Bounds=new Rectangle(415,103+j*39,145,14),Maximum=Math.Max(1,n),Value=n==0?1:Math.Min(n,m.Points)});j++;
   }
  }
  void Codex(){
   title.Text="작은 친구의 행동 도감";
   preview=new PictureBox{Bounds=new Rectangle(16,132,166,161),BackColor=Color.White};Controls.Add(preview);RoundBox(preview);
   preview.Paint+=(s,e)=>{
    if(flip){e.Graphics.TranslateTransform(166,0);e.Graphics.ScaleTransform(-1,1);}
    m.DrawAction(e.Graphics,previewAnimal,actionsByCard[selected],elapsed,83,146,149,true);
   };
   title=Txt(this,"",195,128,414,32,Strong);
   status=Txt(this,"",195,162,415,26);
   progress=Txt(this,"",195,189,414,23);
   Controls.Add(new ProgressBar{Name="bar",Bounds=new Rectangle(196,215,403,10)});
   description=Txt(this,"",195,229,414,60);
   pause=Btn(this,"일시 정지",16,300,106,36,()=>{paused=!paused;pause.Text=paused?"재생":"일시 정지";},Pale);
   Btn(this,"방향 바꾸기",129,300,111,36,()=>{flip=!flip;preview.Invalidate();},Pale);
   run=Btn(this,"직접 하기",430,300,176,36,()=>{
    if(!Ready(selected))return;
    var card=m.cards[selected];Hide();if(m.species!=previewAnimal)m.Pick(previewAnimal);
    if(card[4].StartsWith("home_")&&selected!=16&&selected!=27)m.UseFurniture(card[4].Substring(5));else m.Perform(actionsByCard[selected]);
   },Mint);
   Txt(this,"해금 "+Enumerable.Range(0,m.cards.Count).Count(Ready)+" / "+m.cards.Count+"   ·   잠긴 행동도 눌러서 미리 볼 수 있어요.",18,340,594,32);
   body=PageBody(375);int y=0;
   foreach(var group in Enumerable.Range(0,m.cards.Count).GroupBy(k=>m.cards[k][1])){
    Txt(body,group.Key,8,y,139,101,Strong);int col=0;
    foreach(int k in group){
     int index=k;var b=Btn(body,"",143+(col%3)*146,y+col/3*105,139,101,()=>SelectCard(index));
     b.Font=new Font("Malgun Gothic",8);b.TextAlign=ContentAlignment.BottomCenter;b.Padding=new Padding(0,0,0,5);
     b.Paint+=(sender,e)=>m.DrawAction(e.Graphics,previewAnimal,actionsByCard[index],index==6?1.4:.57,69,58,61,true);
     tiles.Add(b);col++;
    }
    y+=108+(col-1)/3*105;
   }
   RefreshCards();SelectCard(selected);
   body.ScrollControlIntoView(tiles[selected]);
  }
  bool Ready(int index){return int.Parse(m.cards[index][5])<=m.Points;}
  public void CheckBook(){
   Page(4);
   m.Check(tiles.Count==38&&Enumerable.Range(0,38).Count(Ready)==30,"initial codex");
   SelectCard(14);run.PerformClick();m.Perform(Fly);m.UseFurniture("daybed");
   m.Check(!run.Enabled&&!m.outside&&m.Points==0&&m.placed=="","locked previews");
   m.Earn("pet");m.Earn("pet");m.Earn("hand_feed");
   m.Check(m.Points==3&&!m.Available(BallToy),"duplicate reward");
   m.Pick(1);m.Earn("pet");
   m.Check(m.Points==4&&m.Available(BallToy)&&Ready(20),"shared progress");
   for(int n=4;n<=56;n++){
    m.bond[1]=n-3;
    for(int i=0;i<tiles.Count;i++){
     m.Check(Ready(i)==(n>=int.Parse(m.cards[i][5])),"threshold "+i);
     if(Ready(i))m.Check(m.Available(actionsByCard[i]),"playable "+i);
    }
   }
   RefreshCards();SelectCard(25);
   m.Check(run.Enabled&&Enumerable.Range(0,38).All(Ready),"all actions unlocked");
   m.Pick(0);Page(5);
   body.Controls.OfType<Button>().Single(b=>b.Text=="달리다가 넘어지기").PerformClick();
   m.Check(m.outside&&m.act==Run&&m.runningTrip,"run button");
   for(int i=0;i<38;i++)m.Step();
   m.Check(m.act==Stumble&&m.Age()==0,"run to trip");
   for(int i=0;i<61;i++)m.Step();
   m.Check(m.ActionNow()!=Stumble&&m.Bottom==m.Area().Bottom,"trip recovery");
  }
  void RefreshCards(){
   for(int i=0;i<tiles.Count;i++){
    var row=m.cards[i];tiles[i].Text=row[2]+"\n"+(Ready(i)?"가능":"잠김  "+m.Points+" / "+row[5]);tiles[i].Invalidate();
   }
  }
  void SelectCard(int i){
   tiles[selected].BackColor=Color.White;selected=i;tiles[i].BackColor=Honey;
   var card=m.cards[i];int n=int.Parse(card[5]);bool open=Ready(i);
   title.Text=card[2]+"  ·  "+m.LabelFor(previewAnimal);
   status.Text=n==0?"처음부터 가능":open?"해금 완료":"잠김   ·   교감 "+(n-m.Points)+" 더 모으면 열려요";
   progress.Text="우리 집 교감 "+m.Points+(n==0?"  ·  모든 친구 합산":" / "+n);
   var bar=(ProgressBar)Controls["bar"];bar.Maximum=Math.Max(1,n);bar.Value=open?bar.Maximum:m.Points;
   description.Text=card[6]+"\n"+(open?"직접 하기를 누르면 이 단짝으로 함께해요.":"쓰다듬기 +1   ·   직접 먹이기 +2   ·   공놀이 +2");
   run.Enabled=open;run.Text=open?"직접 하기":"해금 전";paused=false;pause.Text="일시 정지";elapsed=0;preview.Invalidate();
  }
 }
 void TestUI(){
  try{
   using(var window=new Hub(this)){
    window.Location=new Point(-8000,-8000);window.Show();Application.DoEvents();
    for(int i=0;i<6;i++){
     window.Page(i);window.CreateControl();window.PerformLayout();Application.DoEvents();
     using(Bitmap b=new Bitmap(window.Width,window.Height)){window.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));b.Save("screen"+i+".png");}
    }
    window.CheckBook();
   }
   using(Bitmap strip=new Bitmap(6*166,173))using(Graphics g=Graphics.FromImage(strip)){
    g.Clear(Color.OldLace);
    double[] times={.31,.36,.76,1.4,2.48,3.04};
    for(int i=0;i<times.Length;i++)DrawAction(g,0,i==0?Run:Stumble,times[i],83+166*i,156,166,true);
    strip.Save("trip-review.png");
   }
   using(Bitmap sheet=new Bitmap(900,900))using(Graphics g=Graphics.FromImage(sheet)){
    g.Clear(Color.OldLace);
    for(int i=0;i<36;i++)DrawAction(g,0,i,.78,i%6*150+75,i/6*150+134,142,true);
    sheet.Save("import-check.png");
   }
   File.WriteAllText("ui-test.txt","PASS 6 pages, 30/38 to 38/38, locked actions, cooldown, shared points, trip and recovery.");
  }catch(Exception e){File.WriteAllText("ui-error.txt",e.ToString());Environment.ExitCode=1;}
 }
}


