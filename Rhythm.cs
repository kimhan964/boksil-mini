using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Mini {
 // Same cycle for the contact poses, travel and elevation. Distances in native art pixels.
 enum Gait { Leap, Trot, Waddle, Float }
 static readonly Gait[] gait={
  Gait.Leap,Gait.Trot,Gait.Trot,Gait.Waddle,Gait.Trot,Gait.Leap,Gait.Leap,Gait.Trot,
  Gait.Leap,Gait.Trot,Gait.Trot,Gait.Waddle,Gait.Waddle,Gait.Leap,Gait.Float,Gait.Waddle};
 static readonly int[] periods={16,17,15,21,13,14,13,19,14,18,16,22,21,17,22,19};
 static readonly int[] strides={90,46,49,32,37,82,71,30,89,44,50,34,28,60,77,38};
 static readonly int[] height={22,5,6,3,5,18,21,3,19,4,5,3,3,14,26,4};
 static readonly int[] curiosity={12,8,14,13,15,11,12,13,14,6,11,13,6,8,14,15};
 // Draw once per decision, never once per paint. Use Care rather than
 // Perform so a spontaneous animation cannot grant rewards or change modes.
 readonly Random random;
 int roomWait;
 readonly int[] recent={-1,-1,-1};
 int[] roomChoices,desktopChoices;
 static readonly int[] roomBase={Walk,Look,11,5,6,7,8,4,Stretch,Butterfly,Doze,Spin,Plush,Acorn,Drink,Sprout,Pajama,Leaf};
 static readonly int[] desktopBase={Run,Look,11,5,6,7,8,4,Stretch,Butterfly,Doze,Spin,Plush,Acorn,Drink,Leaf,Roll,Fly};
 static readonly int[] wallChoices={Peek,Climb,Slide,KickOff,Overhead};
 void RoomTick(){
  if(!autoPlay||held||MenuOpen||tick<until)return;
  if(species==0&&until==0&&tick<80)return;
  if(roomWait==0){roomWait=random.Next(30,71);return;}
  if(--roomWait==0)StartRandomAction(roomChoices);
 }
 int ChooseAction(int[] choices){
  // Weighted reservoir sampling keeps repeated entries out of the lists.
  int result=Idle,total=0;
  foreach(int a in choices){
   if(a==act||Array.IndexOf(recent,a)>=0||!Available(a))continue;
   int weight=a==curiosity[species]?4:a==5||a==Walk||a==Run||a==Stretch?2:1;
   total+=weight;
   if(random.Next(total)<weight)result=a;
  }
  return result;
 }
 void StartRandomAction(int[] choices){
  int next=ChooseAction(choices);
  recent[2]=recent[1];recent[1]=recent[0];recent[0]=next;
  Care(next);
  if(next==Walk&&!outside)until=tick+22; // one complete step on the rug
  if(next==Run&&tick-lastTrip>400)runningTrip=random.Next(2)==0;
 }
 static double Clamp01(double t){return Math.Max(0,Math.Min(1,t));}
 static double Ease(double t){t=Clamp01(t);return t*t*(3-2*t);}
 static double Pulse(double t){double s=Math.Sin(Clamp01(t)*Math.PI);return s*s;}
 static int Round(double t){return (int)Math.Round(t);}
 int cycle=16,edgeSide,edgeBase;
 double fraction;
 double Now {get{return tick+fraction;}}
 double Pace {get{return hop<0?0:Math.Min(16,(hop+fraction)*16/cycle);}}
 readonly Stopwatch clock=new Stopwatch();
 double previous,accum;
 void AdvanceTime(){
  double time=clock.Elapsed.TotalMilliseconds;
  accum+=Math.Min(100,time-previous);previous=time;
  while(accum>=50){accum-=50;fraction=0;Step();}
  fraction=accum/50;
  if(outside&&edgeSide!=0&&OnWall(act)&&tick<until&&!held&&!MenuOpen)WallAt(Age()+fraction);
  if(outside&&hop>=0&&!held&&!MenuOpen)MoveStride();
  if(outside&&tick<until&&Tracking&&!falling&&!held&&!MenuOpen)Track(fraction);
  if(outside||Hopping()||tick<until)Invalidate();
 }
 double Travel(double phase){
  if(gait[species]==Gait.Leap)return Ease((phase-4)/8);
  if(gait[species]==Gait.Float)return Ease((phase-2)/12);
  return phase<8?.5*Ease(phase/8):.5+.5*Ease((phase-8)/8);
 }
 void MoveStride(){
  int next=originX+Round(travel*Travel(Pace));
  if(next!=Left)Place(new Point(next,Top));
 }
 const int RunToTrip=38;
 const int Peek=12,Doze=13,Look=14,Butterfly=15,Fly=16,Stumble=17,Stretch=18;
 int Duration(int action){
  var rule=SecretFor(action);
  if(rule!=null)return Duration(rule.First)+Duration(rule.Second);
  switch(action){
   case 2:return 300;case 9:return 30;case 10:return 9;case 11:return 32;
   case Peek:return outside?124:74;case Doze:return 92;case Look:return 58;
   case Butterfly:return 100;case Fly:return 86;case Stumble:return 61;case Climb:return 180;case Run:return 90;case Walk:return 88;case Roll:return 48;case Recover:return 13;case Bed:return 96;case 6:return 96;case Spin:return 92;case Stretch:return 46;
   default:return 70;
  }
 }
 // Only the window moves beyond the work area during the two intentional peeks.
 void FinishExcursion(){
  if(!outside||edgeSide==0)return;
  Place(new Point(OnWall(act)?(tick>=until?landing:Left):edgeBase,Floor()));edgeSide=0;
 }
 void Excursion(){
  double u=(double)Age()/Duration(act);
  if(act==Fly){
   Location=new Point(edgeBase,Floor()-Round(Math.Min(Height,Area().Height-Height)*Pulse(u)*(.79+.07*Math.Sin(6*Math.PI*u))));
   return;
  }
  var r=Area();
  if(OnWall(act)){WallAt(Age());return;}
  double enter=Ease(u/.21)-Ease((u-.80)/.2);
  double peek=Pulse((u-.22)/.23)+Pulse((u-.52)/.23);
  double hide=Width*(.50-.26*peek);
  int wall=edgeSide<0?r.Left-Round(hide):r.Right-Width+Round(hide);
  Location=new Point(edgeBase+Round((wall-edgeBase)*enter),Floor());
  facing=-edgeSide;
 }
}





