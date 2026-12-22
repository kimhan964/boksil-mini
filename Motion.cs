using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Collections.Generic;

partial class Mini {
 // Atlas-space landmarks. Each cycle returns to the original contact pose.
 class Motion {
  int w,h,id;
  int[] src;
  Dictionary<int,Bitmap> cache=new Dictionary<int,Bitmap>();
  public Motion(Bitmap b,int action){
   id=action;w=b.Width;h=b.Height;src=new int[w*h];
   BitmapData data=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
   Marshal.Copy(data.Scan0,src,0,src.Length);b.UnlockBits(data);
  }
  static double Ramp(double x){return x<0?0:x>1?1:x;}
  static double Near(double distance,double radius){return Ramp(2-2*Math.Abs(distance)/radius);}
  static double Beat(int t,int length){return .5-.5*Math.Cos(t*2*Math.PI/length);}
  public Bitmap At(int time,bool bounce){
   int length=new int[]{24,40,72,64,40,24}[id];
   int t=time%length,key=t+(bounce?length:0);
   Bitmap result;
   if(cache.TryGetValue(key,out result))return result;
   int[] dst=new int[src.Length];
   double breath=Beat(t,length),ear=Beat(t-1,length);
   double chew=new double[]{0,0,1,3,5,5,3,1,0,1,4,5,3,1,0,0,0,0,0,0,0,0,0,0}[t%24];
   double wave=t<30?Math.Sin(Math.PI*t/30)*Math.Sin(Math.PI*t/6):0;
   double dip=Beat(t,20),wag=Math.Sin(t*Math.PI/5);
   double twitch=t>40&&t<52?Math.Sin((t-40)*Math.PI/6):0;
   int cream=Color.FromArgb(255,240,230).ToArgb(),brown=Color.FromArgb(66,29,23).ToArgb();
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){
    double dx=0,dy=0;
    if(id==0||id==5){
     bool original=id==5;
     double u=original?(x-8)*1.22:x,v=original?(y-2)*1.25:y;
     double paws=Near(u-90,60)*Near(v-166,35);
     double head=Ramp((166-v)/30)*Ramp((u+2)/15)*Ramp((151-u)/15);
     dy=(chew*.64-2*breath)*head-chew*paws*.9;
     dx=chew*.36*paws-1.8*ear*Ramp((63-v)/50)*head;
     if(original){double edge=Ramp((h-y-1)/10)*Ramp(y/6.0)*Ramp(x/5.0)*Ramp((w-x)/6.0);dx*=edge;dy*=edge;}
    }else if(id==1){
     // Paws stay on the rim. Detached bubbles travel upwards independently.
     double head=Ramp((144-y)/28.0)*Ramp((x-30)/16.0)*Ramp((185-x)/16.0);
     dy=7*dip*head;dx=0;
     if((x<37&&y<113)||(x>173&&y<115)){
      dy=-9*breath;dx=x<37?2*dip:-2*dip;
     }
    }else if(id==2){
     double chest=Ramp((170-y)/39.0)*Ramp((x-10)/40.0);
     if(x>=140&&y<90){dy=-7*Beat(t,36);dx=2*breath;}
     else {dy=-3*breath*chest;dx=2*twitch*Ramp((89-y)/29.0);}
    }else if(id==3){
     double upper=Ramp((190-y)/41.0);
     dy=-3*Beat(t,32)*upper;
     dx=Ramp((83-y)/50.0)*(3*wave+3*twitch);
     double paw=Near(x-136,29)*Near(y-155,21)*Ramp((x-105)/23.0);
     dx+=4*wave*paw;dy-=8*wave*paw;
     if(bounce){
      int k=t%16;
      double squat=k==1?2:k==2?5:k==3?3:k==12?3:k==13?5:k==14?2:0;
      dy+=squat*upper;
      if(k>=4&&k<=11){
       double stride=Math.Sin((k-4)*Math.PI/7);
       dx+=stride*Ramp((y-177)/17.0)*(x<89?-6:6);
       dy-=stride*Ramp((y-175)/15.0)*(x<89?4:1);
      }
     }
    }else{
     dx=4*wag*Near(x-91,31)*Near(y-180,24);
     dy=-3*breath*Ramp((193-y)/42.0);
     
    }
    int sx=(int)Math.Round(x-dx),sy=(int)Math.Round(y-dy);
    if(sx<0||sy<0||sx>=w||sy>=h)continue;
    int pixel=src[sy*w+sx];
    if(id==3){
     if(sx>=153&&sy<150)pixel=0;
     if(t==31||t==32||t==57){
      int ex=sx<99?75:123,ey=sx<99?120:116;
      int d=Math.Abs(sx-ex),v=sy-ey;
      if(d<=10&&v>=-10&&v<=9)pixel=(d<9&&Math.Abs(v-(d<6?2:0))<=2)?brown:cream;
     }
    }
    dst[y*w+x]=pixel;
   }
   result=new Bitmap(w,h,PixelFormat.Format32bppArgb);
   BitmapData target=result.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
   Marshal.Copy(dst,0,target.Scan0,dst.Length);result.UnlockBits(target);
   cache.Add(key,result);return result;
  }
 }
 Motion[] motion=new Motion[6];
 void InitMotion(){
  for(int a=0;a<5;a++)motion[a]=new Motion(poses[a],a);
  using(Bitmap region=device.Clone(new Rectangle(144,170,152,172),PixelFormat.Format32bppArgb))motion[5]=new Motion(region,5);
 }
 int started;
 int Age(){return Math.Max(0,tick-started);}
 int HopPhase(){return outside?Math.Max(0,hop):(tick%240)%16;}
 bool Hopping(){
  if(!outside&&!autoPlay)return false;
  if(tick<until||held||MenuOpen)return false;
  int k=tick%240;
  return outside?hop>=0:(k>=96&&k<112)||(k>=160&&k<176);
 }
 static int Arc(int k){return k<4||k>12?0:(k-4)*(12-k);}
}




