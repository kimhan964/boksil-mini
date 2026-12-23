using System;
using System.Drawing;
using System.Windows.Forms;

partial class Mini {
 enum Game { Roam, Follow, Ball, Mouse }
 int edgeVisits;int runCount;bool runningTrip;int lastTrip=-500;
 int trackX;
 int rollOrigin,rollTravel;
 bool Tracking {get{return act==Run||act==Walk||act==Roll||act==Stumble;}}
 void Track(double portion){
  Rectangle bounds=Area();
  double age=Age()+(portion<1?1:0);
  if(act==Roll){
   int destination=rollOrigin+Round(rollTravel*RollProgress(Age()+(portion<1?portion:0)));
   if(Left!=destination)Place(new Point(destination,Top));
   return;
  }
  double stop=species==0?18:recoveryTimes[rhythms[species]][2]+5;
  double speed=act==Walk?2:act==Run?6:5*(1-Ease(age/stop));
  if(act==Run&&gait[species]==Gait.Leap){
   // The body covers most ground during the same airborne phase as DrawAction.
   double phase=16*((age-.5)*.05/.64%1);
   double stride=.60+1.6*Pulse((phase-4)/8);
   if(runningTrip)stride+=(1-stride)*Ease((age-RunToTrip+4)/4);
   speed*=stride;
  }
  if(act!=Stumble)speed*=Ease((age+1)/5)*(runningTrip?1:Ease((Duration(act)-age)/6));
  int dx=Round(speed*scale/2.0*portion)*facing;
  if(trackX+dx<bounds.Left||trackX+Width+dx>bounds.Right){
   if(act==Stumble||portion<1)return;
   facing=-facing;dx=-dx;
  }
  int x=trackX+dx;
  if(x!=Left)Place(new Point(x,Top));
  if(portion==1)trackX=Left;
 }
 Game game;
 int hop=-1,originX,travel,runLeft,grip,drop,vy,vx,previousX;
 bool falling,preferred;

 Ball toy;
 Rectangle Area(){return Screen.FromControl(this).WorkingArea;}
 int Floor(){return Area().Bottom-Height;}
 void BeginGame(Game next){
  FinishExcursion();if(!outside&&next!=Game.Roam)Toggle();
  if(toy!=null){toy.Close();toy.Dispose();toy=null;}
  game=next;hop=-1;lastRun=runLeft=0;until=tick;started=tick;
  if(next==Game.Ball||next==Game.Mouse){
   toy=new Ball(this);
   Rectangle r=Area();
   toy.Location=new Point(Left<r.Left+r.Width/2?r.Right-110:r.Left+80,r.Bottom-toy.Height);
   if(!testing)toy.Show(this);
  }
  walk.Checked=game==Game.Follow;ballMenu.Checked=game==Game.Ball;
  mode.Text=outside?"기기 안으로 돌아가기    Tab":"바탕화면에 꺼내기    Tab";
  Invalidate();
 }
 void ReleasePet(){
  if(!outside)return;
  falling=true;drop=Top;vy=0;hop=-1;until=tick;
 }
 void OutsideTick(Point mouse){
  if(toy!=null&&!MenuOpen)toy.Advance();
  if(held||MenuOpen)return;
  if(falling){
   vy=Math.Min(54,vy+5);
   int nx=Left+vx;vx=vx*8/10;
   if(Top+vy>=Floor()){
    Place(new Point(nx,Floor()));falling=false;
    bool high=Top-drop>Height;
    Care(high?9:10);
   }else Place(new Point(nx,Top+vy));
   return;
  }
  if(tick<until){
   if(edgeSide!=0)Excursion();
   if(Tracking){
    Track(1);
    if(act==Run&&runningTrip&&Age()>=RunToTrip){Care(Stumble);lastTrip=tick;return;}
   }
   return;
  }
  if(tick==until&&act==9){Care(Recover);return;}
  Rectangle area=Area();
  if(hop>=0){
   hop++;
   MoveStride();if(hop>=cycle){hop=-1;if(runLeft>0)runLeft--;if(autoPlay&&game==Game.Roam&&(Left<=area.Left||Right>=area.Right)){runLeft=0;lastRun=0;int visit=edgeVisits++;Care(visit%2==0?Peek:new int[]{Climb,Slide,KickOff,Overhead}[(visit/2+species)%4]);}}
   return;
  }

  int distance;
  if(game==Game.Ball||game==Game.Mouse){
   distance=toy.Left+toy.Width/2-(Left+Width/2);
   if(Math.Abs(distance)<Width/3){
    if(toy.grabbed)return;
    toy.Kick();Earn(game==Game.Ball?"ball":"home_play");Care(3);until=tick+12;return;
   }
  }else if(game==Game.Follow){
   if(Math.Abs(mouse.X-Left-Width/2)>Width)Earn("follow");
   distance=mouse.X-(Left+Width/2);
   if(Math.Abs(distance)<Width/2+8){
    if(Math.Abs(distance)>Width/3)facing=Math.Sign(distance);
    return;
   }
   distance-=Math.Sign(distance)*Width/2;
  }else{
   if(runLeft==0){
    if(lastRun>0){
     lastRun=0;
     if(!autoPlay){Care(Idle);return;}
     if((runCount++%3)==0&&tick-lastTrip>280){Care(Run);runningTrip=true;return;}
     int[] rests={curiosity[species],5,Stretch,Butterfly,8,Look,7,Doze,3,18};
     int next=rests[rest++%rests.Length];
     if(next==Peek&&Math.Min(Left-area.Left,area.Right-Right)>Width)next=Look;
     Care(next);return;
    }
    runLeft=3+rest%4;lastRun=1;
    if(Left<area.Left+Width)facing=1;
    else if(Right>area.Right-Width)facing=-1;
    else if(rest%3==1)facing=-facing;
   }
   distance=facing*Width;
  }
  if(Left<=area.Left&&distance<0||Right>=area.Right&&distance>0){
   if(game!=Game.Roam)return;
   distance=-distance;
  }
  facing=Math.Sign(distance);
  cycle=game==Game.Roam?periods[species]:Math.Max(10,periods[species]-4);
  int stride=strides[species]*scale/3;if(game!=Game.Roam)stride=Math.Max(26,stride*3/2);
  int target=Math.Max(area.Left,Math.Min(area.Right-Width,Left+facing*Math.Min(stride,Math.Abs(distance))));
  travel=target-Left;originX=Left;hop=0;
 }
 int lastRun,rest;
 sealed class Ball:Form {
  Mini ownerPet;
  public bool grabbed;
  int vel,dy,spin;
  Point grab;
  public Ball(Mini pet){
   ownerPet=pet;Text="실뜨개 공";ShowInTaskbar=false;FormBorderStyle=FormBorderStyle.None;
   BackColor=TransparencyKey=Color.Magenta;DoubleBuffered=true;StartPosition=FormStartPosition.Manual;
   ClientSize=new Size(39,39);Cursor=Cursors.Hand;TopMost=pet.TopMost;
   MouseDown+=(s,e)=>{grabbed=true;grab=e.Location;Capture=true;vel=dy=0;};
   MouseMove+=(s,e)=>{if(grabbed){var p=Cursor.Position;vel=Math.Max(-38,Math.Min(38,p.X-grab.X-Left));MoveTo(p.X-grab.X,p.Y-grab.Y);}};
   MouseUp+=(s,e)=>{grabbed=false;Capture=false;if(vel==0)Kick();};
  }
  protected override bool ShowWithoutActivation{get{return true;}}
  protected override void OnPaint(PaintEventArgs e){if(ownerPet.game==Game.Mouse)e.Graphics.DrawImage(ownerPet.IconArt("toy_mouse"),0,0,39,39);else Yarn(e.Graphics,3,3,spin);}
  void MoveTo(int x,int y){
   Rectangle r=ownerPet.Area();
   Location=new Point(Math.Max(r.Left,Math.Min(r.Right-Width,x)),Math.Max(r.Top,Math.Min(r.Bottom-Height,y)));
  }
  public void Kick(){
   Rectangle r=ownerPet.Area();vel=Left<r.Left+r.Width/2?29:-29;dy=-20;
  }
  public void Advance(){
   if(grabbed)return;
   if(ownerPet.game==Game.Mouse&&ownerPet.tick%62==0){Kick();dy=-5;vel=vel/2;}
   Rectangle r=ownerPet.Area();
   if(Left+vel<r.Left||Right+vel>r.Right)vel=-vel*3/4;
   dy+=3;
   if(Bottom+dy>=r.Bottom){MoveTo(Left+vel,r.Bottom-Height);dy=dy>6?-dy/2:0;}
   else MoveTo(Left+vel,Top+dy);
   if(vel!=0){spin++;vel-=Math.Sign(vel);Invalidate();}
  }
 }
 void InstallMenu(){
  ContextMenuStrip=new ContextMenuStrip();
  ContextMenuStrip.Opening+=(s,e)=>{if(ballMenu!=null)ballMenu.Enabled=Available(BallToy);if(!quickMenu){e.Cancel=true;BeginInvoke((Action)(()=>ShowHub(0)));}};
  var menu=ContextMenuStrip.Items;
  mode=new ToolStripMenuItem("바탕화면에 꺼내기    Tab",null,(s,e)=>Toggle());menu.Add(mode);
  choose=new ToolStripMenuItem("단짝 선택   ·   토끼");menu.Add(choose);
  for(int i=0;i<names.Length;i++){int n=i;choose.DropDownItems.Add(names[i],null,(s,e)=>Pick(n));}
  ((ToolStripMenuItem)choose.DropDownItems[0]).Checked=true;
  menu.Add(new ToolStripSeparator());
  menu.Add("자유롭게 뛰어놀기",null,(s,e)=>{if(!outside)Toggle();else BeginGame(Game.Roam);});
  walk=new ToolStripMenuItem("마우스 산책",null,(s,e)=>BeginGame(game==Game.Follow?Game.Roam:Game.Follow));menu.Add(walk);
  ballMenu=new ToolStripMenuItem("실뜨개 공 굴리기",null,(s,e)=>{if(Available(BallToy))BeginGame(game==Game.Ball?Game.Roam:Game.Ball);else ShowHub(4);});menu.Add(ballMenu);
  trick=new ToolStripMenuItem(tricks[0],null,(s,e)=>Care(5));menu.Add(trick);
  menu.Add("다양한 행동",null,(s,e)=>ShowHub(5));
  menu.Add("행동 도감",null,(s,e)=>ShowHub(4));
  menu.Add(new ToolStripSeparator());
  for(int i=0;i<3;i++){int n=i;menu.Add(labels[i],null,(s,e)=>Perform(n));}
  var sizes=new ToolStripMenuItem("크기 변경");menu.Add(sizes);
  string[] sizeNames={"아주 작게","작게","보통","크게"};
  for(int i=0;i<4;i++){
   int value=i+1;
   sizes.DropDownItems.Add(sizeNames[i],null,(s,e)=>{FinishExcursion();hop=-1;ResizePetAtFloor(value);});
  }
  sizes.DropDownOpening+=(s,e)=>{for(int i=0;i<4;i++)((ToolStripMenuItem)sizes.DropDownItems[i]).Checked=scale==i+1;};
  var pin=new ToolStripMenuItem("항상 위에");pin.Checked=true;
  pin.Click+=(s,e)=>{TopMost=!TopMost;pin.Checked=TopMost;if(toy!=null)toy.TopMost=TopMost;};menu.Add(pin);
  menu.Add("종료",null,(s,e)=>Close());
 }
 void ResizePetAtFloor(int newScale=0){
  int center=Left+Width/2,bottom=Bottom;scale=newScale==0?scale%4+1:newScale;
  var size=DisplaySize();
  ResizePet(new Point(center-size.Width/2,bottom-size.Height));
 }
 protected override bool ProcessCmdKey(ref Message msg,Keys key){
  if(key==Keys.Tab){Toggle();return true;}return base.ProcessCmdKey(ref msg,key);
 }
}






