using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
partial class Mini {
 void Check(bool ok,string name){
  if(!ok)throw new InvalidOperationException(name);
 }
 void ClickDevice(int x,int y){
  var click=new MouseEventArgs(MouseButtons.Left,1,x*ClientSize.Width/W,y*ClientSize.Height/H,0);
  OnMouseDown(click);OnMouseUp(click);
 }
 void CheckPlay(){
  Pick(0);
  CheckIdentity();
  Point before=Location;
  ClickDevice(49,244);
  Check(outside&&game==Game.Roam,"star toggle");
  Rectangle r=Area();int startX=Left;
  using(Bitmap jumps=new Bitmap(5*184,192))
  using(Graphics canvas=Graphics.FromImage(jumps)){
   canvas.Clear(Color.FromArgb(216,232,251));
   for(int k=0;k<5;k++){
    hop=2+3*k;
    using(Bitmap b=Frame()){b.MakeTransparent(Color.Magenta);canvas.DrawImageUnscaled(b,k*184,0);}
   }
   jumps.Save("jump.png");hop=-1;
   using(Bitmap sample=new Bitmap(950,515))
   using(Graphics scene=Graphics.FromImage(sample)){
    scene.Clear(Color.FromArgb(255,245,220));
    scene.FillRectangle(Brushes.LightBlue,477,0,473,515);
    scene.FillRectangle(Brushes.AliceBlue,477,468,473,47);
    Toggle();Care(6);
    using(Bitmap b=Frame()){b.MakeTransparent(Color.Magenta);scene.DrawImageUnscaled(b,10,6);}
    Toggle();hop=8;
    using(Bitmap b=Frame()){b.MakeTransparent(Color.Magenta);scene.DrawImageUnscaled(b,613,285);}
    Yarn(scene,839,435,0);
    sample.Save("modes.png");hop=-1;
   }
  }
  for(int i=0;i<17;i++){
   int old=Left;Step();
   Check(Left==old||hop>=5&&hop<=12,"contact sliding");
  }
  Check(Left!=startX&&Bottom==r.Bottom,"free movement");
  BeginGame(Game.Follow);
  int direction=facing;
  for(int i=-3;i<=3;i++)OutsideTick(new Point(Left+Width/2+i,Top));
  Check(facing==direction,"cursor jitter");
  Point target=new Point(r.Left+10,Top);
  for(int i=0;i<450;i++){tick++;OutsideTick(target);}
  Check(Left-r.Left<30,"cursor walk");
  BeginGame(Game.Ball);
  toy.Show(this);Application.DoEvents();
  Check(toy.IsHandleCreated,"toy window");
  toy.Hide();
  int ballX=toy.Left;
  for(int i=0;i<550&&toy.Left==ballX;i++){tick++;OutsideTick(target);}
  Check(toy.Left!=ballX,"kick ball");
  var oldToy=toy;BeginGame(Game.Roam);
  Check(toy==null&&oldToy.IsDisposed,"toy cleanup");
  Place(new Point(r.Left+50,r.Top+10));ReleasePet();
  for(int i=0;i<200&&falling;i++)Step();
  Check(!falling&&Bottom==r.Bottom&&act==9,"high landing");
  PetAt(50);Check(preferred,"rabbit touch");
  Toggle();Check(!outside&&Location==before,"home restoration");
  for(int percent=MinZoom;percent<=MaxZoom;percent+=ZoomStep){
   SetZoom(false,percent);
   Check(Width==(141*percent+50)/100&&Height==(150*percent+50)/100,"device size");
   using(var shown=DisplayFrame())Check(shown.Size==ClientSize,"device render");
   for(int k=0;k<3;k++){
    ClickDevice(142+69*k,k==1?452:442);
    Check(act==k,"device button "+k);
    ClickDevice(132+80*k,377);
    Check(act==k,"device icon "+k);
   }
   OnMouseDoubleClick(new MouseEventArgs(MouseButtons.Left,2,Width/2,Height/2,0));
   Check(outside,"device double click");Toggle();
   SetZoom(true,250-percent);
   Toggle();
   Check(ClientSize==new Size(184*(250-percent)/150,192*(250-percent)/150),"desktop size");
   using(var pet=DisplayFrame())Check(pet.Size==ClientSize,"desktop render");
   Toggle();Check(Zoom(false)==percent,"independent sizes");
  }
  SetZoom(false,DeviceDefault);SetZoom(true,PetDefault);
  string realPath=path;
  string tmp=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"BoksilMini-check-"+Guid.NewGuid().ToString("N"));
  System.IO.Directory.CreateDirectory(tmp);
  try{
   dataRoot=tmp;path=System.IO.Path.Combine(tmp,"rabbit.txt");testing=false;
   Pick(2);stats[0]=1;SavePet();
   species=0;RestoreChoice();
   Check(species==2&&stats[0]==1,"restore choice and stats");
   bond[2]=20;growth[2]=12;placed="shelf";wallItem="wall_clock";rugItem="play_rug";nick[2]="미니";autoPlay=false;
   SetZoom(false,135);SetZoom(true,85);SetPinned(false);
   lastAward.Clear();lastAward["0-pet"]=lastAward["1-pet"]=lastAward["0-hand_feed"]=DateTime.UtcNow.Ticks;
   SaveBond();
   System.IO.File.WriteAllLines(BondPath,System.IO.File.ReadAllLines(BondPath).Where(l=>!l.StartsWith("action|")));
   LoadBond();
   Check(secrets[0].Open&&secrets[1].Count==1,"legacy action credits");
   secrets[1].Count=2;
   SaveBond();SaveBond();devicePercent=petPercent=100;pinned=true;
   bond[2]=growth[2]=0;placed=wallItem=rugItem=nick[2]="";autoPlay=true;
   foreach(var task in secrets)task.Count=0;
   LoadBond();LoadBond();
   Check(Available(FirstSecret)&&secrets[1].Count==2&&!Available(FirstSecret+1),"action progress reloaded once");
   Check(devicePercent==135&&petPercent==85&&!pinned,"display options persisted");
   SetZoom(false,DeviceDefault);SetZoom(true,PetDefault);SetPinned(true);
   Check(bond[2]==20&&growth[2]==12&&nick[2]=="미니"&&!autoPlay&&placed=="shelf"&&wallItem=="wall_clock"&&rugItem=="play_rug"&&Available(Fly),"restore progress");
   placed=wallItem=rugItem="";autoPlay=true;
  }finally{
   testing=true;path=realPath;dataRoot=System.IO.Path.GetDirectoryName(realPath);
   foreach(string file in new string[]{"rabbit.txt","friend-2.txt","selected.txt","companion-v1.txt","companion-v1.txt.tmp"})System.IO.File.Delete(System.IO.Path.Combine(tmp,file));
   System.IO.Directory.Delete(tmp);
  }
  for(int i=0;i<16;i++){
   Pick(i);
   PetAt(new int[]{50,100,140,166}[likes[i]]);Check(preferred,"touch "+i);
   for(int modeIndex=0;modeIndex<2;modeIndex++){
    for(int a=0;a<ActionCount;a++){
     Care(a);tick+=8;
     using(Bitmap frame=Frame()){
      Check(frame.Width==(outside?184:W),"frame");
      if(!outside)Check(frame.GetPixel(170,365)==(species==0?device:skin).GetPixel(170,365),"menu overlap");
     }
     var secret=SecretFor(a);
     if(secret!=null){
      tick=started+Duration(secret.First)+13;
      using(var second=Frame())Check(second.Width==(outside?184:W),"secret finale");
     }
    }
    VerifyStride(i);Toggle();
   }
  }
  Pick(0);Toggle();
  foreach(int a in new int[]{Fly,Peek}){
   var here=Location;
   Care(a);for(int i=0;i<Duration(a)/2;i++)Step();
   Check(Location!=here,"travel away");
   for(int i=Duration(a)/2;i<Duration(a);i++)Step();
   Check(Location==here,"travel return");
  }
  Toggle();
  Gallery();CheckRandomPlay();
  System.IO.File.WriteAllText("play-test.txt","PASS random actions, cooldown, unlocks, manual priority. 16 pets x 2 modes x "+ActionCount+" action states. Star toggle, hop contact, follow, cursor jitter, ball chase, landing, favorite touch, sizes, return position, isolated save and reload including progress.");
 }
 void CheckRandomPlay(){
  Check(testing&&!outside,"isolated random play");
  Array.Clear(bond,0,bond.Length);
  foreach(var task in secrets)task.Count=0;
  autoPlay=false;Care(Idle);
  for(int i=0;i<250;i++)Step();
  Check(ActionNow()==Idle&&roomWait==0,"random off");
  autoPlay=true;
  var seen=new System.Collections.Generic.HashSet<int>();
  for(int id=0;id<16;id++){
   // Start each simulated session away from the 30-minute stat decay tick.
   tick=100;
   Pick(id,false);
   int[] before=(int[])stats.Clone();
   for(int count=0;count<32;count++){
    int[] previous=(int[])recent.Clone();
    tick=until-1;Step();
    int delay=roomWait;
    Check(delay>=30&&delay<=70,"room interval");
    for(int n=0;n<delay;n++)Step();
    Check(Available(act)&&Age()==0&&Array.IndexOf(roomChoices,act)>=0&&Array.IndexOf(previous,act)<0,"room draw");
    seen.Add(act);
   }
   Check(stats.SequenceEqual(before)&&Points==0,"no automatic rewards");
   Toggle();
   var bounds=Area();
   foreach(int[] pool in new[]{desktopChoices,wallChoices}){
    for(int i=0;i<32;i++){
     int[] previous=(int[])recent.Clone();
     StartRandomAction(pool);
     Check(Array.IndexOf(pool,act)>=0&&Array.IndexOf(previous,act)<0,"desktop draw");
     Check(Available(act)&&act!=Roll&&act!=Fly,"locked action chosen");
     seen.Add(act);
     tick=until;FinishExcursion();
     Check(bounds.Contains(Bounds),"random return");
    }
   }
   Toggle();
  }
  Check(secrets.All(r=>r.Count==0),"random practice disabled");
  Check(roomChoices.Concat(wallChoices).Where(Available).All(seen.Contains),"missing spontaneous action");
  bond[0]=20;
  for(int i=0;i<secrets.Length;i++){
   int a=FirstSecret+i;
   Check(roomChoices.Contains(a)&&desktopChoices.Contains(a)&&ChooseAction(new[]{a})==Idle,"locked random secret");
   secrets[i].Count=secrets[i].Required;
   Check(ChooseAction(new[]{a})==a,"unlocked random secret");
  }
  for(int i=0;i<1000;i++)seen.Add(ChooseAction(desktopChoices));
  Check(desktopChoices.All(seen.Contains),"unlocked choices");
  Pick(0,false);roomWait=1;
  Care(2);int end=until;
  while(tick+1<end){Step();Check(ActionNow()==2,"manual sleep interrupted");}
  Step();Check(ActionNow()==Idle&&roomWait>=30,"rest after sleep");
  Toggle();BeginGame(Game.Roam);
  for(int i=0;i<1400;i++)Step();
  Check(Points==20,"no desktop rewards");
  BeginGame(Game.Follow);int last=recent[0];
  for(int i=0;i<150;i++){tick++;OutsideTick(new Point(Left+Width/2,Top));}
  Check(recent[0]==last&&game==Game.Follow,"follow priority");
 }
 void CheckIdentity(){
  // At rest the ears and face stay registered for every upright activity.
  Check(icons.Count>0&&!icons.Keys.Any(k=>k.Contains("/")),"icons only");
  Check(typeof(Mini).Assembly.GetManifestResourceStream("companion.pack")==null,"no foreign sprites");
  Care(Idle);
  using(var idle=Frame()){
   foreach(int a in new int[]{6,7,Walk,Run,11,Look,Plush,Acorn}){
    Care(a);
    using(var test=Frame()){
     for(int y=180;y<279;y+=2)for(int x=166;x<255;x+=2)
      Check(idle.GetPixel(x,y)==test.GetPixel(x,y),"rabbit size or face "+a);
    }
   }
  }
 }
 void Gallery(){
  using(Bitmap grid=new Bitmap(314*4,333*3))
  using(Graphics g=Graphics.FromImage(grid)){
   g.Clear(Color.FromArgb(255,243,225));
   int[] ids={0,1,2,3,5,6,7,8,10,12,14,15};
   int[] acts={0,6,Butterfly,Doze,Stretch,1,2,8,5,Look,Fly,11};
   for(int i=0;i<ids.Length;i++){
    Pick(ids[i]);Care(acts[i]);tick+=i==11?8:22;
    using(Bitmap img=Render(2)){img.MakeTransparent(Color.Magenta);g.DrawImageUnscaled(img,(i%4)*314,i/4*333);}
   }
   grid.Save("room-check.png");
  }
 }
 void VerifyStride(int id){
  if(!outside)return;
  FinishExcursion();BeginGame(Game.Roam);
  double previousX=0;
  for(int f=0;f<32;f++){
   cycle=16;hop=f/2;fraction=(f%2)*.5;
   double x=Travel(Pace);
   Check(x>=previousX&&x>=0&&x<=1,"stride reversal");
   if(gait[id]==Gait.Leap)Check(Pace>=4||x==0,"early takeoff");
   previousX=x;
   using(Bitmap frame=Frame()){
    int n=0;
    for(int j=0;j<frame.Height;j+=5)for(int k=0;k<frame.Width;k+=5)if(frame.GetPixel(k,j).ToArgb()!=Color.Magenta.ToArgb())n++;
    Check(n>=90,"missing pose "+id);
   }
  }
  hop=-1;fraction=0;
 }
 void VerifyGames(){
  using(Bitmap grid=new Bitmap(4*368,4*192))
  using(Graphics g=Graphics.FromImage(grid)){
   g.Clear(Color.FromArgb(187,217,207));
   if(!outside)Toggle();
   for(int id=0;id<16;id++){
    Pick(id);
    for(int i=0;i<2;i++){
     Care(i==0?3:5);until=tick+(i==0?0:70);tick=1200+id*1200;started=tick;until=i==0?tick:tick+70;
     using(Bitmap m=Frame()){m.MakeTransparent(Color.Magenta);g.DrawImageUnscaled(m,(id%4)*368+i*184,id/4*192);}
    }
   }
   grid.Save("friends.png");
  }
  using(Bitmap naps=new Bitmap(4*184,4*192))
  using(Graphics g=Graphics.FromImage(naps)){
   g.Clear(Color.PaleTurquoise);
   for(int id=0;id<16;id++){
    Pick(id);Care(2);
    using(Bitmap m=Frame()){m.MakeTransparent(Color.Magenta);g.DrawImageUnscaled(m,(id%4)*184,id/4*192);}
   }
   naps.Save("naps.png");
  }
  Pick(1);Toggle();
  using(Bitmap grid=new Bitmap(4*224,3*224))
  using(Graphics g=Graphics.FromImage(grid)){
   for(int a=0;a<12;a++){
    Care(a);tick+=7;
    using(Bitmap frame=Frame())g.DrawImage(frame,new Rectangle((a%4)*224,(a/4)*224,224,224),new Rectangle(100,136,224,224),GraphicsUnit.Pixel);
   }
   grid.Save("actions.png");
  }
 }
}







