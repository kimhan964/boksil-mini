using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.IO;

partial class Mini {
 static readonly int[] swatches={
  0x421e1a,0x703b2a,0xa5674b,0xd59c79,0xeec29c,0xffdebc,0xffefd8,0xfff8ed,0xffffff,
  0xba4545,0xe56260,0xff8882,0xffa69b,0xffc4b7,0xffddcc,0xe08035,0xffa957,0xffc56f,0xffda92,0xffedaa,
  0x87523d,0xb48063,0xd9b39e,0xf1d3c1,0x74605c,0x9a8480,0xbba8a4,0xd2c1bb,0xe9dad0,
  0x2e477a,0x5364a4,0x548acf,0x7db5f6,0xa7d5ff,0xcceaff,0xe6f7ff,0x9485bc,0xc8aaea,0xead6ff,
  0x3f6036,0x739651,0xa8c969,0xcee297,0xe3eecb,0x5a9975,0x95c8a0,0xbee2b9,0xd7eed0,
  0x914646,0xed8776,0xf9ba9e,0xffda93,0xd06b49,0xc99a57,0xf6d49f,0xf4e5be,0xb3b5c9,0xd4d7e0
 };
 static readonly int[] palette=BuildPalette();
 static int[] BuildPalette(){
  int[] lut=new int[32768];
  for(int i=0;i<lut.Length;i++){
   int r=(i>>10)*8+4,g=(i>>5&31)*8+4,b=(i&31)*8+4;
   int best=int.MaxValue;
   foreach(int c in swatches){
    int dr=r-(c>>16),dg=g-(c>>8&255),db=b-(c&255);
    int error=dr*dr*3+dg*dg*4+db*db*2;
    if(error<best){best=error;lut[i]=c|unchecked((int)0xff000000);}
   }
  }
  return lut;
 }
 // Build small, hard-edged sprites once per sheet. Preserve dark face details
 // during reduction, with a single chocolate outline along the silhouette.
 static int Tint(int r,int g,int b){
  return unchecked((int)0xff000000) | (Math.Min(255,r)<<16) | (Math.Min(255,g)<<8) | Math.Min(255,b);
 }
 static int[] Pixels(Bitmap source){
  var data=source.LockBits(new Rectangle(0,0,source.Width,source.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
  int[] pixels=new int[source.Width*source.Height];
  Marshal.Copy(data.Scan0,pixels,0,pixels.Length);source.UnlockBits(data);
  return pixels;
 }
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
