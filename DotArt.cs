using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.IO;

partial class Mini {
 static Bitmap InDots(Bitmap input,int w,int h,bool screen=false){
  return Quantize(input,w,h,screen,-1);
 }
 static Bitmap Quantize(Bitmap input,int w,int h,bool screen,int id){
  int sw=input.Width,sh=input.Height;
  int[] src=Pixels(input),grid=new int[w*h];
  int ink=Tint(71,32,26);
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   int x0=x*sw/w,x1=Math.Min(sw,((x+1)*sw+w-1)/w);
   int y0=y*sh/h,y1=Math.Min(sh,((y+1)*sh+h-1)/h);
   int r=0,g=0,b=0,n=0,dark=0;
   for(int yy=y0;yy<y1;yy++)for(int xx=x0;xx<x1;xx++){
    int c=src[yy*sw+xx];if((uint)c>>24<128||c==-65281)continue;
    int wt=(Math.Min((xx+1)*w,(x+1)*sw)-Math.Max(xx*w,x*sw))*
           (Math.Min((yy+1)*h,(y+1)*sh)-Math.Max(yy*h,y*sh));
    int cr=c>>16&255,cg=c>>8&255,cb=c&255;
    if(cr+2*cg+cb<245&&cb<135&&cb<cr+38){dark+=wt;continue;}
    r+=cr*wt;g+=cg*wt;b+=cb*wt;n+=wt;
   }
   if(n+dark<sw*sh*.47)continue;
   if(dark*100>=(n+dark)*(screen?32:27)){grid[y*w+x]=ink;continue;}
   r/=n;g/=n;b/=n;
   int fur=id<0?0:Coat(id,r,g,b);
   int col;
   if(fur!=0)col=fur|unchecked((int)0xff000000);
   else if(r>224&&g>127&&g<192&&r-g>48&&b>=g-16)col=Tint(255,154,145);
   else col=palette[((r>>3)<<10)|((g>>3)<<5)|(b>>3)];
   grid[y*w+x]=col;
  }
  for(int i=0;i<grid.Length;i++)if(grid[i]!=0){
   int x=i%w;
   if(x==0||x==w-1||i<w||i>=grid.Length-w||grid[i-1]==0||grid[i+1]==0||grid[i-w]==0||grid[i+w]==0)grid[i]=ink;
  }
  if(id==9)RaccoonCap(grid,w);
  Bitmap result=new Bitmap(w,h,PixelFormat.Format32bppArgb);
  var dest=result.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,result.PixelFormat);
  Marshal.Copy(grid,0,dest.Scan0,grid.Length);result.UnlockBits(dest);
  return result;
 }
}
