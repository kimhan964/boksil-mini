using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Mini {
 readonly Bitmap[,] curls=new Bitmap[16,12], rollDots=new Bitmap[16,48];
 static double RollProgress(double tick){return Ease((tick-5)/26);}
 static int PageOf(int id){return id==0?0:(id-1)/5+1;}
 // Transform full-resolution drawings before sampling their ink bounds.
 // The ball rolls on the floor even when a tail changes the contact point.
 static Bitmap Ground(Bitmap src,double scale,double angle=0){
  using(var plate=new Bitmap(600,600)){
   using(var g=Graphics.FromImage(plate)){
    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
    g.PixelOffsetMode=PixelOffsetMode.Half;
    g.TranslateTransform(300,300);
    g.RotateTransform((float)angle);
    g.DrawImage(src,-src.Width/2,-src.Height/2,src.Width,src.Height);
   }
   var pixels=Pixels(plate);
   int l=600,t=600,r=0,b=0;
   for(int i=0;i<pixels.Length;i++)if((uint)pixels[i]>>24>=145){
    int x=i%600,y=i/600;
    l=Math.Min(l,x);t=Math.Min(t,y);r=Math.Max(r,x);b=Math.Max(b,y);
   }
   int sw=r-l+1,sh=b-t+1;
   scale=Math.Min(scale,Math.Min(342.0/sw,336.0/sh));
   int w=Round(sw*scale),h=Round(sh*scale);
   var result=new Bitmap(366,384);
   using(var g=Graphics.FromImage(result)){
    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
    g.PixelOffsetMode=PixelOffsetMode.Half;
    g.DrawImage(plate,new Rectangle((366-w)/2,360-h,w,h),l,t,sw,sh,GraphicsUnit.Pixel);
   }
   return result;
  }
 }
 static readonly int[] bunnyRoll={0,3,7,10,12,16,20,23,27,31,35,42};
 Bitmap Curl(int id,int pose,double angle=0){
  if(curls[id,0]==null)LoadExtraPoses(PageOf(id),0,"curl",curls);
  return Ground(curls[id,pose],id==0?1.08:id>=6&&id<=10?1.17:1.13,angle);
 }
 Bitmap RollOriginal(int id,int t){
  if(id==0){
   int i=0;
   while(i<11&&t>=bunnyRoll[i+1])i++;
   double a=i==4?(t-12)*6:i==5?(t-17)*10:i==6?(t-21)*7:
     i==7?new[]{0,9,23,39}[t-23]:i==8?new[]{-24,-13,-4,0}[t-27]:0;
   return Curl(0,i,a);
  }
  if(t<4||t>=43)return StandingOriginal(id);
  if(t<10)return Curl(id,0,Math.Max(0,t-6)*6);
  if(t<21)return Curl(id,1,new[]{30,45,65,87,110,132,155,178,200,220,240}[t-10]);
  if(t<27)return Curl(id,2,new[]{-25,-10,0,0,10,22}[t-21]);
  if(t<31)return Curl(id,1,new[]{-35,-19,-7,0}[t-27]);
  return TripOriginal(id,t<36||t>=41?2:7);
 }
 static void BlitGround(Graphics g,Bitmap pose,int cx,int foot,int size){
  var pixels=Pixels(pose);
  int i=pixels.Length-1;
  while(i>0&&(uint)pixels[i]>>24<128)i--;
  int h=Round(size*64.0/61);
  var state=g.Save();
  g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
  g.DrawImage(pose,cx-size/2,foot-Round((i/61+1)*h/64.0),size,h);
  g.Restore(state);
 }
 void DrawRoll(Graphics g,int id,double seconds,int cx,int foot,int size,bool preview){
  if(preview)seconds%=2.9;
  int t=Math.Min(47,Math.Max(0,(int)(seconds*20+.00001)));
  if(t<(id==0?3:4)||t>=(id==0?42:43)){DrawAction(g,id,Idle,0,cx,foot,size,preview);return;}
  // Hold keys reuse the same cached image.
  if(id==0){if(t<12||t>=31){int i=0;while(i<11&&bunnyRoll[i+1]<=t)i++;t=bunnyRoll[i];}}
  else if(t<7)t=t<4?0:4;
  else if(t>=31)t=t>=43?0:t>=36&&t<41?36:31;
  if(rollDots[id,t]==null)using(var shot=RollOriginal(id,t))rollDots[id,t]=PetDots(shot,id);
  BlitGround(g,rollDots[id,t],cx,foot,ActionWidth(id,size,preview));
 }
 void ProofRoll(){
  int[] times={0,5,9,11,14,17,20,23,26,29,33,38,44};
  using(var sheet=new Bitmap(108*times.Length,16*114))
  using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(255,248,229));
   for(int id=0;id<16;id++)for(int k=0;k<times.Length;k++)
    using(var shot=RollOriginal(id,times[k])){
     int x=k*108,y=id*114;
     g.DrawLine(Pens.Tan,x,y+106,x+108,y+106);
     g.DrawImage(shot,x,y,108,113);
    }
   sheet.Save("동작원화/구르기-흐름.png");
  }
 }
}
