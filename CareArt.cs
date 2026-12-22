using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

partial class Mini {
 void ReviewCare(){
  ReviewRabbit();
  using(var cover=new Bitmap(4*314,4*333))
  using(var board=Graphics.FromImage(cover)){
   board.Clear(Color.FromArgb(202,224,219));
   for(int page=0;page<4;page++){
    using(var atlas=new Bitmap(4*314,4*333))
    using(var g=Graphics.FromImage(atlas)){
     g.Clear(Color.FromArgb(202,224,219));
     for(int j=0;j<4;j++){
      Pick(page*4+j);
      for(int i=0;i<4;i++){
       Care(new int[]{5,0,1,2}[i]);tick+=6;
       using(var frame=Render(2)){
        frame.MakeTransparent(Color.Magenta);
        g.DrawImageUnscaled(frame,314*i,333*j);
        if(i==1)board.DrawImageUnscaled(frame,314*j,333*page);
       }
      }
     }
     atlas.Save("dot-care-"+(page+1)+".png");
    }
   }
   cover.Save("dot-friends.png");
  }
 }
 void ReviewRabbit(){
  Pick(0);
  Check(!outside,"room start");
  using(var image=new Bitmap(2*W,2*H))
  using(var g=Graphics.FromImage(image)){
   g.Clear(Color.FromArgb(202,224,219));
   for(int i=0;i<4;i++){
    Care(new int[]{0,Idle,1,2}[i]);
    using(var b=Render(3)){
     b.MakeTransparent(Color.Magenta);
     g.DrawImageUnscaled(b,W*(i%2),H*(i/2));
    }
   }
   image.Save("dot-rabbit.png");
  }
  Toggle();
  using(var strip=new Bitmap(8*122,128))
  using(var g=Graphics.FromImage(strip)){
   g.Clear(Color.FromArgb(202,224,219));
   int[] acts={Idle,6,Walk,Run,Stumble,Stumble,Stumble,Idle};
   int[] ages={0,0,2,6,7,18,48,0};
   for(int i=0;i<8;i++){
    Care(acts[i]);tick+=ages[i];facing=1;
    using(var cel=Render(2)){
     cel.MakeTransparent(Color.Magenta);
     g.DrawImageUnscaled(cel,122*i,0);
    }
   }
   strip.Save("dot-motion.png");
  }
  Toggle();
 }
 readonly Bitmap[,] careArt=new Bitmap[16,3];
 Bitmap CarePicture(int id,int a){
  if(id==0)return poses[a];
  if(careArt[id,a]!=null)return careArt[id,a];
  int page=(id-1)/5;
  // The empty gutters in each sheet are offset slightly from mathematical fifths.
  int[] column={0,326,617,922,1215,1536};
  using(var stream=typeof(Mini).Assembly.GetManifestResourceStream("care"+page+".png"))
  using(var sheet=new Bitmap(stream)){
   int[] pixels=Pixels(sheet);
   for(int j=0;j<3;j++)for(int k=0;k<5;k++){
    int l=sheet.Width,t=sheet.Height,r=0,b=0;
    for(int y=j*341;y<(j+1)*341;y++)for(int x=column[k];x<column[k+1];x++){
     if((uint)pixels[y*sheet.Width+x]>>24<158)continue;
     l=Math.Min(x,l);r=Math.Max(x,r);t=Math.Min(y,t);b=Math.Max(y,b);
    }
    int w=r-l+1,h=b-t+1;
    if(w<155||h<155||w>315||h>320)throw new InvalidOperationException("Sprite "+page+"-"+k+"-"+j);
    int[] cropped=new int[w*h];
    for(int y=0;y<h;y++)for(int x=0;x<w;x++){
     int c=pixels[(y+t)*sheet.Width+x+l];
     if((uint)c>>24>=158)cropped[y*w+x]=c|unchecked((int)0xff000000);
    }
    var sprite=new Bitmap(w,h);
    var data=sprite.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
    Marshal.Copy(cropped,0,data.Scan0,cropped.Length);sprite.UnlockBits(data);
    careArt[page*5+k+1,j]=sprite;
   }
  }
  return careArt[id,a];
 }
 void DrawCare(Graphics g,int id,int action,double time,int cx,int foot,int size,bool preview){
  var sprite=CarePicture(id,action);
  if(id==0){
   int rh=Round((action==2?148:168)*size/184.0);
   int rw=Round(rh*sprite.Width/(double)sprite.Height);
   var old=g.Save();
   g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
   g.DrawImage(motion[action].At((int)(time*20),false),cx-rw/2,foot-rh,rw,rh);
   g.Restore(old);return;
  }
  int maxW=preview?size:outside?166:action==0?158:172;
  int maxH=preview?size*9/10:outside?162:action==2?121:141;
  double ratio=Math.Min((double)maxW/sprite.Width,(double)maxH/sprite.Height);
  int w=Round(sprite.Width*ratio),h=Round(sprite.Height*ratio);
  var state=g.Save();
  g.InterpolationMode=InterpolationMode.NearestNeighbor;
  g.PixelOffsetMode=PixelOffsetMode.Half;
  int left=cx-w/2,top=foot-h;
  int unit=Math.Max(1,Round(size/49.0));
  if(action==0){
   double chew=time%1.8;
   int bounce=Round(unit*(Pulse(chew/.35)+Pulse((chew-.43)/.31)));
   top-=bounce;
   if(chew>1.02&&chew<1.58&&size>85)
    Tile(g,cx+w/2+unit,top+h/3,unit,"..0../.0.../...../..000/...../.0.../..0..",Color.FromArgb(168,76,38));
  }
  if(preview){
   using(var dots=InDots(sprite,Math.Max(1,w/Math.Max(1,unit)),Math.Max(1,h/Math.Max(1,unit))))
    g.DrawImage(dots,left,top,w,h);
  }else g.DrawImage(sprite,left,top,w,h);
  if(action==1&&size>90){
   for(int i=0;i<3;i++){
    double u=(time*.56+i/3.0)%1;
    int x=cx+(i==1?1:-1)*(w/2+unit*2)+Round(unit*Math.Sin(6*u+i));
    int y=foot-Round(h*(.27+.65*u));
    if(u<.12||u>.90)Tile(g,x,y,unit,"0",Color.White);
    else Tile(g,x-2*unit,y,unit,".000./01120/01220/02220/.000.",Color.FromArgb(73,128,183),Color.White,Color.FromArgb(178,229,251));
   }
  }
  if(action==2&&size>85){
   for(int i=0;i<3;i++){
    double t=(time*.42+i/3.0)%1;
    if(t>.84)continue;
    int x=cx+w/3+Round(t*size*.24),y=top+Round((.32-t*.34)*h);
    Tile(g,x,y,t<.4?unit-1:unit,"00000/...0./..0../.0.../00000",Color.FromArgb(45,79,138));
   }
  }
  g.Restore(state);
 }
}
