using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

partial class Mini {
 // Full silhouettes, padded for the moving paw tips. Feet centres in the calced cutouts.
 sealed class Steps : IDisposable {
  readonly Bitmap[] frames=new Bitmap[32];
  readonly int[] pixels;
  readonly int w,h;
  readonly Gait kind;
  readonly double split;
  public Steps(Bitmap source,int species){
   kind=gait[species];w=source.Width;h=source.Height;
   pixels=new int[w*h];
   var data=source.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
   Marshal.Copy(data.Scan0,pixels,0,pixels.Length);source.UnlockBits(data);
   int left=w,right=0;
   for(int y=h-13;y<h;y++)for(int x=0;x<w;x++)if(pixels[y*w+x]!=0&&(pixels[y*w+x]>>24)!=0){left=Math.Min(x,left);right=Math.Max(x,right);}
   split=(left+right)*.5;
  }
  public Bitmap At(double phase){
   int index=Round(phase*2)%32;
   if(frames[index]!=null)return frames[index];
   double u=index/32.0,step=Math.Sin(2*Math.PI*u),swing=Math.Sin(4*Math.PI*u);
   double flight=Pulse((index-8)/16.0);
   int[] dst=new int[w*h];
   for(int y=0;y<h;y++){
    double ankle=Ease((y-h*.77)/(h*.16)),arm=Pulse((y-h*.45)/(h*.42));
    for(int x=0;x<w;x++){
     int side=x<split?-1:1;
     double dx=0,dy=0;
     if(kind==Gait.Float){
      double wing=Ease((Math.Abs(x-w*.5)-w*.29)/(.14*w))*arm;
      dy=-wing*17*Math.Sin(u*Math.PI*6);
      dx=side*wing*3*step;
     }else if(kind==Gait.Leap){
      dx=side*ankle*flight*9;
      dy=-ankle*flight*(side<0?10:4);
     }else {
      double stride=kind==Gait.Waddle?6:10;
      dx=-side*stride*ankle*step;
      dy=-ankle*Math.Max(0,side*swing)*(kind==Gait.Waddle?7:10);
      double paw=Ease((Math.Abs(x-split)-w*.18)/(w*.12))*arm;
      dy+=side*paw*step*4;
     }
     int sx=x-Round(dx),sy=y-Round(dy);
     if(sx>=0&&sx<w&&sy>=0&&sy<h)dst[y*w+x]=pixels[sy*w+sx];
    }
   }
   Bitmap b=new Bitmap(w,h,PixelFormat.Format32bppArgb);
   var data=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,b.PixelFormat);
   Marshal.Copy(dst,0,data.Scan0,dst.Length);b.UnlockBits(data);
   return frames[index]=b;
  }
  public void Dispose(){foreach(Bitmap b in frames)if(b!=null)b.Dispose();}
 }
}
