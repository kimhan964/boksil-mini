using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

partial class Mini {
 // The meadow is drawn on a 2 px grid. Game frames retain their original pixels.
 static Bitmap Meadow(){
  var b=new Bitmap(432,176);
  using(var g=Graphics.FromImage(b)){
   g.ScaleTransform(2,2);
   Action<int,int,int,int,int> box=(x,y,w,h,c)=>{
    using(var brush=new SolidBrush(Color.FromArgb(c|unchecked((int)0xff000000))))g.FillRectangle(brush,x,y,w,h);
   };
   box(0,0,216,88,0xa5dafa);box(0,13,216,20,0xb2e1fc);box(0,27,216,18,0xc1e8fa);box(0,38,216,15,0xd8f0ef);
   foreach(var p in new[]{new Point(-10,11),new Point(53,19),new Point(116,5),new Point(189,16)}){
    int x=p.X,y=p.Y;
    box(x+3,y+8,30,3,0xe6f4fa);box(x,y+7,35,2,0xfffcf2);
    box(x+4,y+5,26,3,0xfffcf2);box(x+9,y+2,11,4,0xfffcf2);
    box(x+12,y,6,3,0xfffcf2);box(x+21,y+3,6,4,0xfffcf2);
   }
   for(int x=0;x<216;x+=2){
    int ridge=Round(46+4*Math.Sin(x*.066)-3*Math.Cos((x+9)*.031));
    box(x,ridge,2,23,0x9ed4b4);box(x,ridge,2,2,0xbce1b1);
    int y=Round(55-3*Math.Cos(x*.12)+Math.Sin(x*.35));
    box(x,y,2,16,0x83c196);box(x,y,2,2,0xa7d58e);
   }
   box(0,58,216,30,0xc6e690);box(0,63,216,11,0xd9eea8);
   box(0,73,216,2,0xb3da83);box(0,75,216,13,0xa4d484);
   var rng=new Random(473);
   for(int i=0;i<134;i++){
    int x=rng.Next(216),y=rng.Next(57,88);
    box(x,y,2,1,y<73?0xbada85:0x87c278);
    if(i%3==0)box(x+2,y-1,1,1,0xfff3b5);
   }
   for(int i=0;i<20;i++){
    int x=(i*37+7)%216,y=i%2==0?58+i%5:78+i%7,c=i%3==0?0xffac9f:i%3==1?0xfffbeb:0xffdc68;
    box(x,y+1,1,3,0x72b573);box(x-1,y+3,3,1,0x72b573);
    box(x-1,y,3,1,c);box(x,y-1,1,3,c);box(x,y,1,1,0xffbd51);
   }
  }
  return b;
 }
 // Encode lossless indexed regions with GDI+ and keep the same global palette
 // for the full loop. Each update covers both the prior and the new footprint.
 static void WriteRunGif(Bitmap meadow,Bitmap atlas,int[] offsets,string path){
  var points=new Point[FlowLength*2];
  int distance=offsets[FlowLength-1],x0=(meadow.Width-122-distance)/2;
  for(int f=0;f<FlowLength;f++){
   points[f]=new Point(x0+offsets[f],22);
   points[f+FlowLength]=new Point(x0+distance-offsets[f],22);
  }
  WritePathGif(meadow,atlas,points,path,true);
 }
 static void WritePathGif(Bitmap meadow,Bitmap atlas,Point[] points,string path,bool roundTrip){
  var colors=new Dictionary<int,byte>();
  int[] bg=Pixels(meadow),sprites=Pixels(atlas);
  foreach(int[] set in new[]{bg,sprites})foreach(int c in set)if(c<0&&!colors.ContainsKey(c)){
   if(colors.Count==256)throw new InvalidDataException("flow palette");
   colors.Add(c,(byte)colors.Count);
  }
  byte[] basePixels=new byte[bg.Length],pet=new byte[sprites.Length];
  byte shadow=roundTrip?colors[Color.FromArgb(135,194,120).ToArgb()]:(byte)0;
  for(int j=0;j<bg.Length;j++)basePixels[j]=colors[bg[j]];
  for(int j=0;j<sprites.Length;j++)if(sprites[j]<0)pet[j]=colors[sprites[j]];
  using(var output=new BinaryWriter(File.Create(path))){
   output.Write(Encoding.ASCII.GetBytes("GIF89a"));
   output.Write((ushort)(meadow.Width*2));
   output.Write((ushort)(meadow.Height*2));output.Write(new byte[]{247,0,0});
   var table=new byte[768];
   foreach(var entry in colors){
    int n=entry.Value*3;table[n]=(byte)(entry.Key>>16);table[n+1]=(byte)(entry.Key>>8);table[n+2]=(byte)entry.Key;
   }
   output.Write(table);output.Write(new byte[]{33,255,11});output.Write(Encoding.ASCII.GetBytes("NETSCAPE2.0"));
   output.Write(new byte[]{3,1,0,0,0});
   for(int step=0;step<points.Length;step++){
    int f=roundTrip?step%FlowLength:step;
    bool flipped=roundTrip&&step>=FlowLength;
    int x=points[step].X,y=points[step].Y;
    Point last=points[Math.Max(0,step-1)];
    int left=step==0?0:Math.Min(x,last.X),top=step==0?0:Math.Min(y,last.Y);
    int w=step==0?meadow.Width:122+Math.Abs(x-last.X),h=step==0?meadow.Height:128+Math.Abs(y-last.Y);
    using(var rect=new Bitmap(w*2,h*2,PixelFormat.Format8bppIndexed)){
     var palette=rect.Palette;
     foreach(var entry in colors)palette.Entries[entry.Value]=Color.FromArgb(entry.Key);
     rect.Palette=palette;
     var data=rect.LockBits(new Rectangle(0,0,w*2,h*2),ImageLockMode.WriteOnly,rect.PixelFormat);
     byte[] buf=new byte[data.Stride*h*2];
     for(int j=0;j<h;j++){
      int sy=j+top-y;
      for(int k=0;k<w;k++){
       int sx=k+left-x;
       byte c=basePixels[(j+top)*meadow.Width+k+left];
       if(sy>=0&&sy<128&&sx>=0&&sx<122){
        if(roundTrip&&sy>=118&&sy<124&&Math.Abs(2*sx-121)<(sy<120||sy>=122?58:80))c=shadow;
        int n=(f/10*128+sy)*atlas.Width+f%10*122+(flipped?121-sx:sx);
        if(sprites[n]<0)c=pet[n];
       }
       int dst=j*2*data.Stride+k*2;
       buf[dst]=buf[dst+1]=buf[dst+data.Stride]=buf[dst+data.Stride+1]=c;
      }
     }
     Marshal.Copy(buf,0,data.Scan0,buf.Length);rect.UnlockBits(data);
     using(var stream=new MemoryStream()){
      rect.Save(stream,ImageFormat.Gif);byte[] bytes=stream.ToArray();
      int p=13+3*(2<<(bytes[10]&7));
      while(bytes[p]==33){
       p+=2;while(bytes[p]>0)p+=1+bytes[p];p++;
      }
      if(bytes[p]!=44||(bytes[p+9]&128)!=0||bytes[bytes.Length-1]!=59)throw new InvalidDataException("GIF layout");
      bool rest=step==points.Length-1||roundTrip&&f==FlowLength-1;
      output.Write(new byte[]{33,249,4,4,(byte)(rest?55:5),0,0,0,44});
      output.Write((ushort)(left*2));output.Write((ushort)(top*2));
      output.Write(bytes,p+5,bytes.Length-p-6);
     }
    }
   }
   output.Write((byte)59);
  }
 }
}
