using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Mini {
 readonly Bitmap[,] tripDots=new Bitmap[16,12];
 Bitmap TripDots(int id,int frame){
  if(tripDots[id,frame]==null){
   using(var original=TripOriginal(id,frame))tripDots[id,frame]=PetDots(original,id);
  }
  return tripDots[id,frame];
 }
 void DrawStumble(Graphics g,int id,double seconds,int cx,int foot,int size,bool preview){
  double t=(preview?seconds%3.6:seconds)*20;
  if(t>=58){
   DrawAction(g,id,Idle,0,cx,foot,size,preview);
   return;
  }
  int index=TripIndex(id,t);
  bool inRoom=!preview&&!outside&&id!=0;
  int unit=ActionWidth(id,size,preview);
  if(StandingAfterTrip(id,index)){
   BlitGround(g,TripDots(id,index),cx,foot,unit);
   return;
  }
  // Leave headroom for the first airborne cel.
  if(inRoom)unit=Math.Min(unit,166);
  int lift=Air(id,t);
  if(inRoom)lift=Round(lift*.5);
  int y=foot-Round(unit*((id==0?61:60)+lift)/61.0);
  int x=cx-unit/2;
  var state=g.Save();
  g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
  g.DrawImage(TripDots(id,index),x,y,unit,Round(unit*64/61.0));
  int dp=Math.Max(1,Round(unit/61.0));
  int[] times=recoveryTimes[rhythms[id]];
  int impact=id==0?11:times[2];
  if(t>impact-8&&t<impact-1){
   Tile(g,cx+Round(unit*.37),foot-Round(unit*.79),dp,"00/00/00/00/../00",Color.FromArgb(214,72,48));
  }
  if(t>impact&&t<impact+7){
   int u=(int)(t-impact);
   Tile(g,x+dp,foot-dp*(5+u),dp,u<4?"..00./.0110/01110/.000.":".0/0.",brown,Color.Bisque);
  }
  if(t>=impact+8&&t<(id==0?36:times[5])&&size>90){
   for(int j=0;j<2;j++){
    int sx=cx+(j==0?-1:1)*Round(unit*.35);
    int sy=foot-Round(unit*(.58+j*.08+.04*Math.Sin(t*.35+j*3)));
    Tile(g,sx-2*dp,sy,dp,"..0../.010./01110/.010./..0..",Color.FromArgb(214,123,41),Color.LemonChiffon);
   }
  }
  g.Restore(state);
 }
}
