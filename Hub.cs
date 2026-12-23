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
 void UseFurniture(string id){
  var entry=homeItems.Find(r=>r[1]==id);
  if(entry==null||int.Parse(entry[3])>Points)return;
  if(id=="toy_mouse"||id=="toy_ball"){Perform(id=="toy_mouse"?MouseToy:BallToy);return;}
  if(outside)Toggle();
  SetSlot(Slot(id),id);SaveBond();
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
 partial class Hub:Form {
  Mini m; int page,selected,previewAnimal,decorGroup;
  bool paused,flip;double elapsed;DateTime last;
  Panel body;Timer timer=new Timer();
  Label title,summary,progress,status,description;
  Button run,pause,practice;ComboBox picker;
  PictureBox preview;
  List<Button> tiles=new List<Button>();
  static Color Paper=ColorTranslator.FromHtml("#fff8ed"),Ink=ColorTranslator.FromHtml("#5b3931"),Honey=ColorTranslator.FromHtml("#ffd7b7"),Pale=ColorTranslator.FromHtml("#f8ecdd"),Mint=ColorTranslator.FromHtml("#cdebdc");
  // The game is DPI aware and the hub uses pixel coordinates throughout.
  static Font Small=new Font("Malgun Gothic",12,GraphicsUnit.Pixel),Strong=new Font("Malgun Gothic",14,FontStyle.Bold,GraphicsUnit.Pixel),Big=new Font("Malgun Gothic",19,FontStyle.Bold,GraphicsUnit.Pixel);
  public Hub(Mini owner){
   m=owner;DoubleBuffered=true;Text="복슬복슬 미니 · 함께하는 하루";BackColor=Paper;ForeColor=Ink;Font=Small;
   AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;
   StartPosition=FormStartPosition.Manual;ClientSize=new Size(634,Math.Min(670,m.Area().Height-46));
   KeyPreview=true;KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Hide();};
   FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}};
   timer.Interval=50;timer.Tick+=(s,e)=>{
    var now=DateTime.UtcNow;if(!paused)elapsed+=(now-last).TotalSeconds;last=now;
    if(preview!=null&&!preview.IsDisposed){preview.Invalidate();UpdatePractice();}
   };
   VisibleChanged+=(s,e)=>{last=DateTime.UtcNow;timer.Enabled=Visible;};
   Disposed+=(s,e)=>timer.Dispose();
  }
  static void Clear(Control parent){
   while(parent.Controls.Count>0){var c=parent.Controls[0];parent.Controls.Remove(c);c.Dispose();}
  }
  Label Txt(Control parent,string value,int x,int y,int w,int h,Font font=null){
   var l=new Label{Text=value,UseMnemonic=false,Bounds=new Rectangle(x,y,w,h),TextAlign=ContentAlignment.MiddleLeft,Font=font??Small,ForeColor=Ink,BackColor=Color.Transparent,AutoEllipsis=true};
   parent.Controls.Add(l);return l;
  }
  void Play(int a){Hide();m.Perform(a);}
  Panel PageBody(int top){
   var pane=new Panel{Bounds=new Rectangle(14,top,606,ClientSize.Height-top-14),AutoScroll=true,TabStop=true};
   Controls.Add(pane);return pane;
  }
  void Go(int n){BeginInvoke((Action)(()=>Page(n)));}
  public void Page(int n){
   SuspendLayout();page=n;preview=null;tiles.Clear();Clear(this);previewAnimal=m.species;
   var portrait=new PictureBox{Bounds=new Rectangle(16,8,64,63),BackColor=Rose};Controls.Add(portrait);RoundBox(portrait);
   portrait.Paint+=(sender,args)=>m.DrawAction(args.Graphics,previewAnimal,Idle,0,32,60,59,true);
   title=Txt(this,m.LabelFor(m.species),91,6,197,33,Big);
   int points=m.growth[m.species];
   summary=Txt(this,(points>=36?"성체":points>=12?"중간":"새끼")+"   ·   교감 "+m.bond[m.species]+"   ·   우리 집 "+m.Points,92,39,247,26,Caption);
   summary.ForeColor=Soft;
   var edit=IconBtn(this,"","edit",288,14,38,32,NamePet,Pale,22);edit.AccessibleName="이름 짓기";
   edit.Visible=n!=4;
   picker=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Font=Strong,Bounds=new Rectangle(339,24,155,32),AccessibleName="단짝 선택"};
   for(int i=0;i<16;i++)picker.Items.Add(m.LabelFor(i));
   picker.SelectedIndex=m.species;Controls.Add(picker);
   picker.SelectionChangeCommitted+=(s,e)=>{
    int id=picker.SelectedIndex;
    if(page==4){previewAnimal=id;portrait.Invalidate();RefreshCards();SelectCard(selected);return;}
    m.Pick(id);Go(page);
   };
   IconBtn(this,"크기 설정","gear",505,15,113,44,()=>Go(6),n==6?Rose:Pale,26);
   int[] order={0,5,1,2,4,3};
   string[] tabs={"홈","행동","식탁","꾸미기","도감","기록"};
   string[] icons={"ui-together","toy-basket","ui-table","ui-home","reading-book","ui-journal"};
   for(int i=0;i<order.Length;i++){
    int j=order[i];var tab=IconBtn(this,tabs[i],icons[i],15+i*102,80,96,44,()=>Go(j),n==j?Rose:Pale,28);
    if(n==j)tab.ForeColor=Color.FromArgb(131,49,49);
   }
   if(n==6)Options();else if(n==4)Codex();else if(n==5)Daily();else if(n==2)Furnish();else if(n==1)Meals();else if(n==3)Journal();else Together();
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
   IconBtn(body,m.outside?"기기로 돌아가기":"바탕화면에 꺼내기",m.outside?"device":"screen",4,4,218,54,()=>{Hide();m.Toggle();},Mint,32).Font=Strong;
   IconBtn(body,"자유 산책","pose-"+Run,230,4,162,54,()=>{Hide();if(!m.outside)m.Toggle();else m.BeginGame(Game.Roam);},Sky,42);
   IconBtn(body,tricks[m.species],"pose-"+(m.species==0?0:5),400,4,180,54,()=>Play(5),Butter,43);
   ZoomRow(m.outside,71);
   Txt(body,"돌보기",6,125,185,33,Big);
   Txt(body,"단짝을 돌보면 교감이 쌓여요",245,127,334,28).TextAlign=ContentAlignment.MiddleRight;
   string[] care={"밥 주기","목욕하기","재우기","쓰다듬기"};
   Color[] tints={Color.FromArgb(255,237,191),Sky,Color.FromArgb(235,226,255),Color.MistyRose};
   for(int i=0;i<4;i++){
    int a=i;var b=IconBtn(body,care[i],"pose-"+i,4+i*146,165,138,99,()=>Play(a),tints[i],62);
    b.TextImageRelation=TextImageRelation.ImageAboveText;
   }
   Txt(body,"장난감 상자",6,277,300,35,Big);
   Txt(body,"우리 집 교감  "+m.Points,310,280,269,30,Caption).TextAlign=ContentAlignment.MiddleRight;
   string[] labels={"도토리 오뚝이","마우스 산책","러그 놀이","실뜨개 공","생쥐 따라잡기","당근 인형"};
   string[] keys={"acorn","cursor","play_rug","toy_ball","toy_mouse","toy_plush"};
   int[] req={0,0,0,4,10,0};int[] acts={Acorn,-1,11,BallToy,MouseToy,Plush};
   for(int i=0;i<labels.Length;i++){
    int k=i;bool open=m.Points>=req[k];
    var b=IconBtn(body,labels[i]+(open?"":"\n잠김  "+m.Points+" / "+req[k]),keys[i],4+i%3*195,320+i/3*73,186,65,()=>{
     if(!open){selected=k==3?20:21;Go(4);return;}
     Hide();if(k==1)m.BeginGame(Game.Follow);else m.Perform(acts[k]);
    },open?Color.White:Pale,44);
    if(!open)b.ForeColor=Soft;
   }
   var next=m.secrets[m.NextSecret()-m.FirstSecretCard];
   string tip=next.Open?"비밀 행동을 모두 배웠어요!   ·   도감 열기":"다음 비밀 행동   ·   "+next.Name+"     "+next.Task+"  "+next.Count+" / "+next.Required+"회    ›";
   IconBtn(body,tip,"reading-book",4,470,576,43,ShowSecrets,Butter);
  }
  void ShowSecrets(){
   BeginInvoke((Action)(()=>{
    int target=m.NextSecret();selected=target;Page(4);
    ((ComboBox)Controls["filter"]).SelectedItem=SecretGroup;
    SelectCard(target);body.ScrollControlIntoView(tiles[target]);
   }));
  }
  void Daily(){
   body=PageBody(133);Txt(body,"행동 고르기",6,0,270,36,Big);
   var auto=new CheckBox{Text="쉬는 동안 무작위 행동",Checked=m.autoPlay,Bounds=new Rectangle(383,4,199,30)};body.Controls.Add(auto);
   auto.CheckedChanged+=(s,e)=>{m.autoPlay=auto.Checked;m.SaveBond();};
   int[] ids={Climb,Slide,Overhead,KickOff,Peek,Stumble,Run,11,8,4,Look,Drink,7,6,Sprout,Pajama,Leaf,Roll,Fly,Spin,Butterfly,Stretch,Doze};
   string[] text={"벽 오르내리기","주르륵 미끄럼","구슬 그네","벽 차고 폴짝","가장자리 빼꼼","넘어졌다 일어나기","신나게 달리기","폴짝 점프","기분 좋은 춤","잠깐 토라지기","궁금해서 빼꼼","차 한 모금","작은 노래","책 읽고 공부","새싹 돌보기","잠옷 입기","나뭇잎 방패","데굴데굴 구르기","프로펠러 비행","폴짝폴짝 춤","나비 따라가기","기지개","꾸벅꾸벅"};
   for(int i=0;i<ids.Length;i++){
    int a=ids[i];bool open=m.Available(a);
    IconBtn(body,text[i]+(open?"":"\n잠김  "+m.Points+" / "+(a==Roll?8:20)),open?"pose-"+a:"lock",4+i%3*195,104+i/3*66,186,59,()=>{if(open)Play(a);else{selected=a==Roll?13:14;Go(4);}},open?OnWall(a)?Mint:Color.White:Pale,open?47:30);
   }
   IconBtn(body,"달리다가 넘어지기","pose-"+Stumble,4,43,284,53,()=>{Play(Run);m.runningTrip=true;},Butter,45).Font=Strong;
   IconBtn(body,"비밀 행동   "+m.secrets.Count(r=>r.Open)+" / "+m.secrets.Length,"reading-book",296,43,284,53,ShowSecrets,Rose,34).Font=Strong;
  }
  void Meals(){
   Txt(this,"미니 식탁",20,132,170,39,Big);
   Txt(this,"직접 먹이기  +2   ·   같은 단짝은 8초마다 교감이 쌓여요",200,135,398,33,Caption).TextAlign=ContentAlignment.MiddleRight;
   body=PageBody(174);
   string[] groups={"정식","간식","음료"};
   Color[] tints={Butter,Rose,Sky};
   for(int row=0;row<groups.Length;row++){
    int top=row*157;
    var label=Txt(body,groups[row],4,top,65,28,Strong);
    label.TextAlign=ContentAlignment.MiddleCenter;label.BackColor=tints[row];RoundBox(label);
    int col=0;
    foreach(var meal in menuMeals.Where(item=>(int)item.Group==row)){
     var b=Btn(body,meal.Name,4+col++*195,top+34,186,112,()=>{Hide();m.Feed(meal);});
     var img=new Bitmap(72,71);
     using(var g=Graphics.FromImage(img))meal.Draw(g,36,34+meal.Art.Height*3/2);
     b.Image=img;b.TextImageRelation=TextImageRelation.ImageAboveText;
     b.Disposed+=(s,e)=>img.Dispose();
    }
   }
  }
  public void CheckMeals(){
   m.Check(m.testing&&!m.outside,"isolated meal check");
   m.Pick(0,false);Show();Page(1);
   m.Check(body.Controls.OfType<Button>().Count()==9&&menuMeals.Length==9,"compact menu");
   var progress=m.secrets.Single(r=>r.Key=="hand_feed");
   progress.Count=0;
   using(var sheet=new Bitmap(3*240,3*166))
   using(var g=Graphics.FromImage(sheet)){
    g.Clear(Color.FromArgb(207,231,224));
    for(int i=0;i<menuMeals.Length;i++){
     var meal=menuMeals[i];
     m.Check(Pixels(meal.Art).All(p=>p==0||(uint)p>>24==255),"food edges "+meal.Name);
     int x=i%3*240,y=i/3*166,before=m.Points;
     m.lastAward.Remove("0-hand_feed");
     Show();body.Controls.OfType<Button>().Single(b=>b.Text==meal.Name).PerformClick();
     m.Check(!Visible&&m.serving==meal&&m.act==(meal.Group==Course.Drink?Drink:0),"meal click "+meal.Name);
     m.Check(m.Points==before+2&&progress.Count==Math.Min(i+1,progress.Required),"meal credit");
     m.tick=m.started+16;
     using(var b=m.DisplayFrame())g.DrawImageUnscaled(b,x+3,y+8);
     m.Toggle();m.Pick(i,false);m.Feed(meal);m.tick=m.started+16;
     using(var b=m.DisplayFrame()){
      b.MakeTransparent(Color.Magenta);g.DrawImageUnscaled(b,x+147,y+38);
     }
     m.Care(Idle);m.Check(m.serving==null,"serving cleared");m.Toggle();m.Pick(0,false);
    }
    sheet.Save("meal-preview.png");
   }
   using(var sheet=new Bitmap(4*344,4*204))
   using(var g=Graphics.FromImage(sheet)){
    g.Clear(Color.FromArgb(207,231,224));
    for(int i=0;i<16;i++){
     m.Pick(i,false);
     int x=i%4*344,y=i/4*204;
     for(int mode=0;mode<2;mode++){
      m.Feed(menuMeals[6]);m.tick=m.started+16;
      using(var b=mode==0?m.DisplayFrame():m.Frame()){
       b.MakeTransparent(Color.Magenta);
       g.DrawImageUnscaled(b,x+(mode==0?0:151),y+(mode==0?27:6));
      }
      m.Toggle();
     }
    }
    sheet.Save("meal-pets.png");
   }
  }
  void Furnish(){
   Txt(this,"집 꾸미기",18,131,157,39,Big);
   string[] filters={"전체","가구","벽 장식","러그","장난감"};
   for(int j=0;j<filters.Length;j++){
    int k=j;Btn(this,filters[j],181+j*87,133,81,35,()=>{decorGroup=k;Go(2);},decorGroup==k?Honey:Pale);
   }
   string[] names={"가구","벽 장식","러그"};
   for(int j=0;j<3;j++){
    int k=j;string item=m.AtSlot(k);
    if(item=="")Txt(this,names[k]+"  ·  비어 있음",18+j*199,174,187,41,Caption).TextAlign=ContentAlignment.MiddleCenter;
    else IconBtn(this,names[k]+" 빼기",item,18+j*199,174,187,41,()=>{
     m.RemoveItem(k);Go(2);
    },Mint,32);
   }
   body=PageBody(224);int i=0;
   foreach(var row in m.homeItems.OrderBy(r=>int.Parse(r[3]))){
    string id=row[1];int need=int.Parse(row[3]);bool open=m.Points>=need;
    int group=id.StartsWith("toy_")?4:Slot(id)+1;
    if(decorGroup!=0&&group!=decorGroup)continue;
    bool used=m.AtSlot(Slot(id))==id;
    string state=used?"배치 중":!open?"잠김 · "+m.Points+" / "+need:id=="toy_ball"||id=="toy_mouse"?"바탕화면에서 놀기":names[Slot(id)]+" 놓기";
    var b=Btn(body,row[2]+"\n"+state,i%3*196,i/3*133,188,125,()=>{
     if(open){Hide();m.UseFurniture(id);}
     else m.hint.Show("교감 "+(need-m.Points)+"을 더 모으면 열려요.",this,180,170,1800);
    },used?Mint:open?Color.White:Pale);
    SmallIcon(b,id,id=="sofa"||id=="daybed"||id=="bathtub"?80:64);
    b.TextImageRelation=TextImageRelation.ImageAboveText;
    if(!open)b.ForeColor=Soft;
    b.AccessibleName=row[2]+" "+state;
    i++;
   }
  }
  void Journal(){
   body=PageBody(136);Txt(body,"생활 기록",6,0,270,41,Big);
   IconBtn(body,"행동 도감 열기","reading-book",291,0,289,44,()=>Go(4),Honey);
   Txt(body,"우리 집 교감 "+m.Points+"   ·   같은 단짝의 같은 돌봄은 종류에 따라 8초 또는 45초마다 기록돼요.",6,52,580,36);
   int j=0;foreach(var r in m.homeItems.OrderBy(x=>int.Parse(x[3]))){
    int n=int.Parse(r[3]);string v=m.Points>=n?"해금 완료":(n-m.Points)+" 더 모으면 해금";
    var art=new PictureBox{Bounds=new Rectangle(8,94+j*39,33,33)};
    var icon=m.IconArt(r[1]);art.Paint+=(s,e)=>{var box=FitProp(icon,16,32,32,32);box.Y=(32-box.Height)/2;Stamp(e.Graphics,icon,box);};
    body.Controls.Add(art);Txt(body,r[2]+"     "+v,50,94+j*39,360,35,Caption);
    var meter=new Meter{Bounds=new Rectangle(415,104+j*39,154,14)};
    meter.Set(m.Points,n);body.Controls.Add(meter);j++;
   }
  }
  // A click on the pet itself can grant progress while the book is open.
  public void ProgressChanged(){
   if(page!=4){if(page==0||page==5||page==2||page==3)Page(page);return;}
   var group=((ComboBox)Controls["filter"]).SelectedIndex;
   int id=previewAnimal,target=selected;
   Page(4);previewAnimal=id;picker.SelectedIndex=id;
   ((ComboBox)Controls["filter"]).SelectedIndex=group;
   if(tiles[target].Visible){SelectCard(target);body.ScrollControlIntoView(tiles[target]);}
   Invalidate(true);
  }
  void Codex(){
   title.Text="행동 도감";
   summary.Text="미리 볼 단짝을 선택하세요";
   preview=new PictureBox{Bounds=new Rectangle(16,132,166,161),BackColor=Color.White};Controls.Add(preview);RoundBox(preview);
   preview.Paint+=(s,e)=>{
    if(flip){e.Graphics.TranslateTransform(166,0);e.Graphics.ScaleTransform(-1,1);}
    m.DrawAction(e.Graphics,previewAnimal,m.actionsByCard[selected],elapsed,83,146,149,true);
   };
   title=Txt(this,"",195,128,414,32,Strong);
   status=Txt(this,"",195,162,415,26);
   progress=Txt(this,"",195,189,414,23);
   Controls.Add(new Meter{Name="bar",Bounds=new Rectangle(196,215,403,12)});
   description=Txt(this,"",195,229,414,60);
   pause=Btn(this,"일시 정지",16,300,106,36,()=>{paused=!paused;pause.Text=paused?"재생":"일시 정지";},Pale);
   IconBtn(this,"방향 바꾸기","flip",129,300,138,36,()=>{flip=!flip;preview.Invalidate();},Pale,28);
   practice=Btn(this,"",274,300,149,36,()=>{
    var task=m.SecretFor(m.actionsByCard[selected]);
    if(task==null||task.Open||m.WaitSeconds(previewAnimal,task.Key,DateTime.UtcNow.Ticks)>0)return;
    Hide();if(m.species!=previewAnimal)m.Pick(previewAnimal);m.Perform(task.Practice);
   },Butter);
   run=IconBtn(this,"직접 하기","play",430,300,176,36,()=>{
    if(!Ready(selected))return;
    var card=m.cards[selected];Hide();if(m.species!=previewAnimal)m.Pick(previewAnimal);
    if(card[4].StartsWith("home_")&&selected!=16&&selected!=27)m.UseFurniture(card[4].Substring(5));else m.Perform(m.actionsByCard[selected]);
   },Mint,24);
   Txt(this,"해금 "+Enumerable.Range(0,m.cards.Count).Count(Ready)+" / "+m.cards.Count+"    ·    잠긴 행동도 미리 볼 수 있어요.",18,341,411,33);
   var filter=new ComboBox{Name="filter",DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(434,345,171,32),Font=Caption,AccessibleName="행동 분류"};
   filter.Items.AddRange(new object[]{"전체 행동","잠긴 행동","해금한 행동",SecretGroup});
   foreach(string group in m.cards.Select(row=>row[1]).Where(g=>g!=SecretGroup).Distinct())filter.Items.Add(group);
   filter.SelectedIndex=0;Controls.Add(filter);
   body=PageBody(379);
   for(int k=0;k<m.cards.Count;k++){
    int index=k;var b=Btn(body,"",4+k%4*146,k/4*111,138,104,()=>SelectCard(index));
    b.Font=Small;b.TextAlign=ContentAlignment.BottomCenter;b.Padding=new Padding(0,0,0,5);
    b.Paint+=(sender,e)=>{
     m.DrawAction(e.Graphics,previewAnimal,m.actionsByCard[index],index==6?1.4:.57,69,60,61,true);
     if(!Ready(index))Tile(e.Graphics,110,9,2,"..00000../.0222220./.02...20./.02...20./000000000/011111110/011101110/011101110/011111110/000000000",brown,Color.Wheat,Color.LightSteelBlue);
    };
    tiles.Add(b);
   }
   RefreshCards();SelectCard(selected);
   body.ScrollControlIntoView(tiles[selected]);
   var empty=Txt(body,"모든 행동을 해금했어요!",10,24,555,48,Strong);empty.Visible=false;
   filter.SelectedIndexChanged+=(s,e)=>{
    body.SuspendLayout();body.AutoScrollPosition=Point.Empty;
    int group=filter.SelectedIndex,count=0,first=-1;
    for(int i=0;i<tiles.Count;i++){
     bool show=group==0||group==1&&!Ready(i)||group==2&&Ready(i)||group>2&&m.cards[i][1]==filter.Text;
     tiles[i].Visible=show;
     if(!show)continue;
     tiles[i].Location=new Point(4+count%4*146,count/4*111);
     if(first<0)first=i;
     count++;
    }
    empty.Visible=count==0;body.ResumeLayout(true);
    if(first>=0)SelectCard(first);
   };

  }
  bool Ready(int index){
   var rule=m.SecretFor(m.actionsByCard[index]);
   return rule==null?int.Parse(m.cards[index][5])<=m.Points:rule.Open;
  }
  void UpdatePractice(){
   var rule=m.SecretFor(m.actionsByCard[selected]);
   practice.Visible=rule!=null&&!rule.Open;
   if(rule==null||rule.Open)return;
   int wait=m.WaitSeconds(previewAnimal,rule.Key,DateTime.UtcNow.Ticks);
   practice.Enabled=wait==0;
   practice.Text=rule.Task+(wait==0?"  +1회":"  ·  "+wait+"초 후");
  }
  public void CheckBook(){
   Page(4);
   m.Check(tiles.Count==44&&Enumerable.Range(0,tiles.Count).Count(Ready)==30,"initial codex");
   var filter=(ComboBox)Controls["filter"];
   filter.SelectedIndex=1;m.Check(tiles.Count(b=>b.Visible)==14&&!run.Enabled,"locked filter");
   filter.SelectedIndex=2;m.Check(tiles.Count(b=>b.Visible)==30&&run.Enabled,"unlocked filter");
   filter.SelectedIndex=0;
   SelectCard(14);run.PerformClick();m.Perform(Fly);m.UseFurniture("daybed");
   m.Check(!run.Enabled&&!m.outside&&m.Points==0&&m.placed=="","locked previews");
   Page(0);
   body.Controls.OfType<Button>().Single(b=>b.Text.StartsWith("다음 비밀 행동")).PerformClick();
   Application.DoEvents();
   m.Check(tiles.Count(b=>b.Visible)==6&&selected==m.FirstSecretCard&&!run.Enabled&&practice.Enabled,"secret shortcut");
   m.Perform(FirstSecret);m.Check(m.act!=FirstSecret,"locked reward blocked");
   practice.PerformClick();
   m.Check(!Visible&&m.act==3&&m.secrets[0].Count==1,"practice click");
   Show();Page(4);((ComboBox)Controls["filter"]).SelectedItem=SecretGroup;
   m.Check(!practice.Enabled&&progress.Text.Contains("1 / 2"),"cooldown display");
   m.Earn("pet");m.Earn("hand_feed");
   m.Check(m.Points==3&&!m.Available(BallToy),"duplicate reward");
   m.Pick(1);Page(4);((ComboBox)Controls["filter"]).SelectedItem=SecretGroup;
   m.Check(practice.Enabled,"independent cooldown");
   practice.PerformClick();Show();Page(4);((ComboBox)Controls["filter"]).SelectedItem=SecretGroup;
   m.Check(run.Enabled&&!practice.Visible&&m.secrets[0].Open,"unlocked secret");
   run.PerformClick();
   m.Check(m.act==FirstSecret&&m.Points==4,"secret playback without care reward");
   m.Pick(0);Show();Page(4);((ComboBox)Controls["filter"]).SelectedItem=SecretGroup;
   SelectCard(m.NextSecret());elapsed=1.2;
   using(var screen=new Bitmap(Width,Height)){
    DrawToBitmap(screen,new Rectangle(0,0,Width,Height));screen.Save("screen-unlock.png");
   }
   m.Check(m.Points==4&&m.Available(BallToy)&&Ready(20),"shared progress");
   m.Perform(1);ProgressChanged();
   m.Check(((ComboBox)Controls["filter"]).Text==SecretGroup&&selected==m.FirstSecretCard+1&&m.secrets[2].Count==1,"live codex update");
   int otherPoints=m.bond[0];
   for(int n=4;n<=56;n++){
    m.bond[1]=n-otherPoints;
    for(int i=0;i<m.FirstSecretCard;i++){
     m.Check(Ready(i)==(n>=int.Parse(m.cards[i][5])),"threshold "+i);
     if(Ready(i))m.Check(m.Available(m.actionsByCard[i]),"playable "+i);
    }
   }
   m.Check(m.secrets.Count(r=>r.Open)==1,"bond alone cannot grant secret actions");
   for(int i=0;i<m.secrets.Length;i++){
    var task=m.secrets[i];
    for(int count=task.Count;count<task.Required;count++){
     m.Check(!m.Available(FirstSecret+i),"premature secret");
     m.lastAward.Remove(m.species+"-"+task.Key);
     m.Perform(task.Practice);m.Perform(task.Practice);
     m.Check(task.Count==count+1,"practice and cooldown "+task.Key);
    }
    m.Check(m.Available(FirstSecret+i),"earned "+task.Name);
   }
   Page(4);SelectCard(25);
   m.Check(run.Enabled&&Enumerable.Range(0,tiles.Count).All(Ready),"all actions unlocked");
   ((ComboBox)Controls["filter"]).SelectedIndex=1;
   m.Check(!tiles.Any(b=>b.Visible),"empty locked filter");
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
    var row=m.cards[i];var rule=m.SecretFor(m.actionsByCard[i]);
    string label=rule==null?"교감  "+m.Points+" / "+row[5]:rule.Task+"  "+rule.Count+" / "+rule.Required;
    tiles[i].BackColor=Ready(i)?Color.White:Pale;
    tiles[i].Text=row[2]+"\n"+(Ready(i)?rule==null?"가능":"해금 완료":label);
    tiles[i].Invalidate();
   }
  }
  void SelectCard(int i){
   tiles[selected].BackColor=Ready(selected)?Color.White:Pale;selected=i;tiles[i].BackColor=Honey;
   var card=m.cards[i];int n=int.Parse(card[5]);bool open=Ready(i);
   title.Text=card[2]+"  ·  "+m.LabelFor(previewAnimal);
   var rule=m.SecretFor(m.actionsByCard[i]);
   UpdatePractice();
   if(rule!=null){
    status.Text=SecretGroup+"    ·    "+(open?"해금 완료":"잠김   ·   "+rule.Task+" "+(rule.Required-rule.Count)+"회 남음");
    progress.Text=rule.Task+"  "+rule.Count+" / "+rule.Required+"회     ·     모든 단짝 합산";
    ((Meter)Controls["bar"]).Set(rule.Count,rule.Required);
    description.Text=rule.Description+"\n"+(open?"직접 하거나 무작위 행동으로 볼 수 있어요.":"같은 단짝은 "+IntervalFor(rule.Key)+"초마다 한 번씩 기록돼요.");
   }else{
    status.Text=card[1]+"    ·    "+(n==0?"처음부터 가능":open?"해금 완료":"잠김   ·   교감 "+(n-m.Points)+" 더 모으면 열려요");
    progress.Text="우리 집 교감 "+m.Points+(n==0?"  ·  모든 친구 합산":" / "+n);
    ((Meter)Controls["bar"]).Set(m.Points,n);
    description.Text=card[6]+"\n"+(open?"직접 하기를 누르면 이 단짝으로 함께해요.":"쓰다듬기 +1   ·   직접 먹이기 +2   ·   공놀이 +2");
   }
   run.Enabled=open;run.Text=open?"직접 하기":"해금 전";paused=false;pause.Text="일시 정지";elapsed=0;preview.Invalidate();
  }
 }
 void TestUI(){
  try{
   using(var window=new Hub(this)){
    window.Location=new Point(-8000,-8000);window.Show();Application.DoEvents();
    for(int i=0;i<7;i++){
     window.Page(i);window.CreateControl();window.PerformLayout();Application.DoEvents();
     using(Bitmap b=new Bitmap(window.Width,window.Height)){window.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));b.Save("screen"+i+".png");}
    }
    window.CheckZoomControls();
    for(int id=1;id<names.Length;id++){
     Pick(id,false);window.Page(0);window.Page(5);
    }
    Pick(0,false);window.CheckBook();
    CheckFurniture();window.CheckMeals();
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
   using(var sheet=new Bitmap(6*146,4*150))using(var g=Graphics.FromImage(sheet)){
    g.Clear(Color.OldLace);
    for(int i=0;i<secrets.Length;i++){
     var task=secrets[i];int phase=Duration(task.First);
     int[] moments={15,phase-16,phase+13,phase+Duration(task.Second)-14};
     for(int j=0;j<4;j++)DrawAction(g,0,FirstSecret+i,moments[j]*.05,73+146*i,144+150*j,138,true);
    }
    sheet.Save("secret-poses.png");
   }
   File.WriteAllText("ui-test.txt","PASS 9 pixel meals in both modes, meal rewards, 23 items, 7 pages, 16 icon sets, zoom controls, filters, 30/44 to 44/44, secret shortcuts, practice and preview, locked actions, cooldown, shared points, trip and recovery.");
  }catch(Exception e){File.WriteAllText("ui-error.txt",e.ToString());Environment.ExitCode=1;}
 }
}


