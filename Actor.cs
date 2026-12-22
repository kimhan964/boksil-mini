using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

partial class Mini {
 // A species has just one set of mini drawings. Menus never change the active pet.
 sealed class Drawings {
  public Bitmap stand,blink,special;
  public Steps steps;
 }
 readonly Drawings[] designs=new Drawings[16];
 Drawings Design(int id,Bitmap atlas=null){
  if(designs[id]!=null)return designs[id];
  if(id==0)return designs[0]=new Drawings{stand=motion[3].At(0,false),blink=motion[3].At(31,false)};
  int k=id-1,row=k/5;
  if(atlas==null){
   using(Stream src=typeof(Mini).Assembly.GetManifestResourceStream("pets"+row+".png"))
   using(var sheet=new Bitmap(src))return Design(id,sheet);
  }
  Point off;
  var d=new Drawings();
  d.stand=Cut(atlas,standing[k,0],standing[k,1],row==0?448:430,row==0?694:682,out off);
  d.blink=EyesClosed(atlas,d.stand,k,off.X,off.Y);
  d.special=Cut(atlas,special[k,0],special[k,1],row==0?711:705,987,out off);
  d.steps=new Steps(d.stand,id);
  return designs[id]=d;
 }
 void DrawAction(Graphics g,int id,int a,double seconds,int cx,int foot,int size,bool preview){
  if(preview&&a>=0&&a<=2){DrawCare(g,id,a,seconds,cx,foot,size,true);return;}
  if(OnWall(a)){DrawWall(g,id,a,seconds,cx,foot,size,preview);return;}
  if(a==Stumble){DrawStumble(g,id,seconds,cx,foot,size,preview);return;}
  Drawings d=Design(id);
  bool rabbit=id==0,roomView=!preview&&!outside;
  var state=g.Save();
  g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
  g.TranslateTransform(cx,foot);
  if(preview){float scale=size/184f;g.ScaleTransform(scale,scale);}
  if(roomView&&!rabbit)g.ScaleTransform(.91f,.91f);
  int h=rabbit?168:Math.Min(147,164*d.stand.Height/d.stand.Width);
  int w=Round(h*d.stand.Width/(double)d.stand.Height);
  int f=(int)(seconds*20);
  int lift=0;
  double beat=seconds%1.6;
  bool travel=a==Walk||a==Run||a==11;
  double phase=16*(seconds/(a==Walk?1.1:a==11?.8:.64)%1);
  bool close=(f%79==47||f%79==48||a==9||a==Doze||a==Pajama||a==4||a==3&&beat<.62);
  bool leapPose=false;
  int x=rabbit?-60:-w/2;
  Bitmap p=rabbit?motion[3].At(f,false):d.stand;
  if(a==4&&rabbit)p=motion[4].At(f,false);
  else if(close)p=d.blink;
  if(travel){
   bool jump=a==11||gait[id]==Gait.Leap;
   int amplitude=roomView?5:a==11?21:a==Run?15:height[id];
   double u=phase/16;
   lift=Round(amplitude*(jump?Pulse((phase-4)/8):gait[id]==Gait.Float?Pulse((phase-1)/14):Math.Pow(Math.Sin(2*Math.PI*u),2)));
   if(rabbit){
    leapPose=phase>=4.7&&phase<11.4;
    p=motion[3].At((int)phase,true);
   }else p=d.steps.At(phase);
  }
  if(a==8||a==Spin||a==3||a==Struggle){
   double u=seconds%(a==Spin?.55:.82);
   lift=Round((a==3?4:roomView?6:12)*Pulse((u-.08)/.39));
   if(a==Struggle||a==8)p=rabbit?motion[3].At(f%16,true):d.steps.At(phase);
  }
  if(a==Butterfly)lift=Round((roomView?6:15)*(Pulse((f-15)/16.0)+Pulse((f-70)/16.0)));
  if(a==Stretch)lift=Round(4*Pulse(seconds/2.3));
  if(a==10||a==Recover)lift=Round(5*Pulse(seconds/.32));
  if(a==Fly){p=rabbit?motion[3].At(f%16,true):d.steps.At(phase);lift=Round(4*Pulse(seconds%.72/.72));}
  if(a==Carry||a==Struggle)lift=6;
  if(a==Sofa||a==Bed)g.DrawImage(IconArt(a==Sofa?"sofa":"daybed"),-90,-144,180,153);
  bool prone=false;
  if(a==Roll){
   double u=seconds%1.2/1.2;
   var turn=g.Save();g.TranslateTransform(0,-h*.43f);
   g.RotateTransform((float)(Ease(u)*360));g.TranslateTransform(0,h*.43f);
   g.DrawImage(TripDots(id,id==0?10:2),-80,-155,160,168);prone=true;g.Restore(turn);
  }
  if(a==Bed){
   if(rabbit)g.DrawImage(motion[2].At(f,false),-80,-148,160,148);
   else DrawCare(g,id,2,seconds,0,0,156,false);
   prone=true;
  }
  if(!prone){
   if(leapPose)g.DrawImage(leap,-64,-158-lift,128,158);
   else g.DrawImage(p,x,-h-lift,w,h);
  }
  DrawDetails(g,id,a,f,h,lift);
  g.Restore(state);
 }
 void DrawDetails(Graphics g,int id,int a,int f,int h,int lift){
  int y=-lift;
  if(a==3)g.DrawImage(love,48,-h+19-(f/2)%19,25,25);
  if(a==4)Tile(g,47,-h+19,3,".0000./011110/011110/.00110/....0.",brown,Color.White);
  if(a==6||a==7||a==8||a==9||a==10)Props(g,a,0,y,f);
  if(a==Spin)Note(g,46,-h+30-(f%28),Color.LightPink);
  if(a==Doze||a==Pajama)
   for(int j=0;j<3;j++){int z=(f+13*j)%40;Tile(g,38+z,-94-z,z<18?2:3,"00000/...0./..0../.0.../00000",Color.FromArgb(49,82,151));}
  if(a==Butterfly){
   int bx=Round(68*Math.Sin(f*.108)),by=Round(-128+16*Math.Cos(f*.18));
   Tile(g,bx-10,by,4,f%6<3?"00...00/010.010/0110110/.22022./.01010./..0.0..":"..0.0../.01010./.02020./..101../..202..",brown,Color.LightPink,Color.Gold);
  }
  if(a==Fly){
   int span=10+Round(Math.Abs(Math.Cos(f*1.1))*24);
   g.FillRectangle(Brushes.SaddleBrown,1,-h-9,6,19);
   g.FillRectangle(Brushes.DarkOliveGreen,4-span,-h-12,span*2,8);
   g.FillRectangle(Brushes.YellowGreen,6-span,-h-13,span*2-4,4);
  }
  if(a==Stretch||a==Look||a==Peek)Star(g,48,-h+26-(f%20)/2);
  if(a==Drink)g.DrawImage(IconArt("water-cup"),-12,-50-Round(24*Pulse((f%35)/29.0)),54,54);
  if(a==Sprout){
   Tile(g,19,-34,4,"000000000/011111110/001111100/.0111110./.0111110./.0111110./..00000..",brown,Color.SandyBrown);
   int t=Math.Min(7,f/4);
   g.FillRectangle(Brushes.ForestGreen,34,-34-4*t,4,4*t);
   Tile(g,12,-55-t*4,4,"0000....0000/01110..01110/.0111001110./..00011000../.....00.....",Color.DarkOliveGreen,Color.YellowGreen);
  }
  if(a==Pajama){
   Tile(g,-29,-48,4,"00000000000000/01211111111210/01121111112110/01112111121110/01111211211110/01111122111110/00000000000000",brown,Color.LightSkyBlue,Color.White);
   Star(g,12,-42);
  }
  if(a==Leaf)Tile(g,12,-63-(f%24<12?4:0),5,".......00/....00010/..0011110/.01112110/011121110/01121110./0121110../021000.../00.......",brown,Color.YellowGreen,Color.OliveDrab);
  if(a==Plush||a==BallToy||a==MouseToy||a==Acorn){
   string icon=a==Acorn?"acorn":a==Plush?"toy_plush":a==BallToy?"toy_ball":"toy_mouse";
   g.DrawImage(IconArt(icon),-16,-49-Round(7*Pulse((f%27)/27.0)),55,55);
  }
  if(a==Struggle){Star(g,-66,-100+f%13);Star(g,57,-91-f%13);}
 }
}
