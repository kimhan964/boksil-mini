using System;
using System.Drawing;
partial class Mini {
 const int Slide=38,Overhead=39,KickOff=40;
 static bool OnWall(int a){return a==Climb||a==Slide||a==Overhead||a==KickOff;}
 enum Part { Approach,Up,Hang,Across,Down,Jump,Land }
 Rectangle route;
 int approach,up,hold,across,down;
 int wallX,farX,peak,landing;
 Part segment;
 double progress,beatWall;
 void PlanWall(){PlanWall(Area());}
 void PlanWall(Rectangle area){
  route=area;
  wallX=edgeSide>0?route.Right-Width:route.Left;
  farX=edgeSide>0?route.Left:route.Right-Width;
  double speed=scale*3.7;
  approach=Math.Max(5,(int)Math.Ceiling(Math.Abs(edgeBase-wallX)/speed));
  int room=Math.Max(1,route.Height-Height);
  peak=Round(room*(act==Overhead?1:act==KickOff?.44:act==Slide?.57:.71));
  double pace=species==0?1:wallPace[species];
  up=Math.Max(18,Round(peak/(4.2*scale*pace)));
  hold=(act==Slide?21:12)+(species==0?0:Round(16*(1-pace)));
  across=act==Overhead?Math.Max(36,Round((route.Width-Width)/(5.7*scale))):0;
  down=act==Climb?up:act==KickOff?23:Math.Max(16,Round(peak/(12.0*scale)));
  landing=act==Overhead?farX:act==KickOff?wallX-edgeSide*Math.Min(Width*3,route.Width-Width):wallX;
  until=tick+approach+up+hold+across+down+10;
  WallAt(0);
 }
 static double Pull(double u,int count){
  double v=Clamp01(u)*count,step=Math.Floor(v);
  return (step+.28*(v-step)+.72*Ease(v-step))/count;
 }
 void WallAt(double time){
  double t=time;
  int x=wallX,baseY=route.Bottom-Height,y=baseY-peak;
  facing=edgeSide;
  if(t<approach){
   segment=Part.Approach;progress=t/approach;
   x=edgeBase+Round((wallX-edgeBase)*Pull(progress,Math.Max(1,approach/12)));y=baseY;
   beatWall=progress*Math.Max(1,approach/12);
  }else if((t-=approach)<up){
   segment=Part.Up;progress=t/up;
   int steps=WallSteps(up);
   beatWall=progress*steps/2;
   y=baseY-Round(peak*Pull(progress,steps));
  }else if((t-=up)<hold){
   segment=Part.Hang;progress=t/hold;beatWall=0;
  }else if((t-=hold)<across){
   segment=Part.Across;progress=t/across;
   int steps=Math.Max(4,across/6);
   beatWall=progress*steps/2;
   x=wallX+Round((farX-wallX)*Ease(progress));facing=-edgeSide;
  }else if((t-=across)<down){
   progress=t/down;beatWall=progress*WallSteps(down)/2;
   if(act==Overhead)facing=-edgeSide;
   if(act==KickOff){
    segment=Part.Jump;facing=-edgeSide;
    x=wallX+Round((landing-wallX)*progress);
    y+=Round(peak*progress*progress-Math.Min(Height,roomAbove())*4*progress*(1-progress));
   }else{
    segment=Part.Down;x=landing;
    y+=Round(peak*(act==Climb?Pull(progress,WallSteps(down)):progress*progress));
   }
  }else{
   segment=Part.Land;progress=Clamp01((t-down)/10);x=landing;y=baseY;
   facing=act==Overhead?edgeSide:-edgeSide;
  }
  var dest=new Point(x,y);
  if(Location!=dest)Location=dest;
 }
 static readonly double[] wallPace={1,1.02,1.14,.82,1.06,.97,1.18,.89,1.09,1.05,1.07,.80,.84,.93,1.08,.9};
 int WallSteps(int duration){
  if(species==0)return Math.Max(3,duration/6);
  // Keep the number of grips proportional to distance on different displays.
  return Math.Max(3,Round(peak/(21.0*scale)));
 }
 int roomAbove(){return Math.Max(0,route.Height-Height-peak);}
 void DrawWall(Graphics g,int id,int a,double time,int cx,int foot,int size,bool preview){
  Part part=segment;double u=progress,b=beatWall;
  if(preview||!outside||edgeSide==0){
   u=time%2/2;b=time*1.6;
   part=a==Overhead?Part.Across:a==Slide?Part.Down:a==KickOff?Part.Jump:Part.Up;
  }
  if(a==KickOff&&(part==Part.Jump||part==Part.Land)){
   Launch(g,id,part==Part.Land,u,cx,foot,size,preview);
   return;
  }
  if(part==Part.Approach||part==Part.Land){
   int next=part==Part.Land?10:Run;
   double s=part==Part.Land?u*.5:b*.64;
   if(id!=0&&(part==Part.Approach||a!=KickOff)){
    // Close the gap between a centred running cel and the wall-aligned grip.
    var art=Design(id).stand;
    double w=Math.Min(164,147.0*art.Width/art.Height);
    double shift=Math.Max(0,(184-w)/2-5);
    double contact=part==Part.Approach?Ease((u-1)*approach/5+1):Ease(u/.55)-1;
    if(part==Part.Land&&u<.6){
     // The low landing pose can be wider than the upright body.
     shift=Math.Min(shift,5);
    }
    cx+=Round(shift*contact);
   }
   DrawAction(g,id,next,s,cx,foot,size,preview);
   return;
  }
  ShowWallArt(g,id,part,u,b,a,cx,foot,preview?size:183);
 }
}
