using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;

partial class Mini {
 readonly Bitmap[,] careKeys=new Bitmap[16,4];
 // A bath's rim is its widest continuous horizontal section below the paws.
 static Rectangle Rim(Bitmap art){
  int[] px=Pixels(art); int w=art.Width;
  Rectangle best=Rectangle.Empty;
  for(int y=art.Height*54/100;y<art.Height*74/100;y++){
   int start=0;
   for(int x=0;x<w;x++){
    if(px[y*w+x]>=0)start=x+1;
    else if(x-start+1>best.Width)best=new Rectangle(start,y,x-start+1,1);
   }
  }
  return best;
 }
 static void AlignRim(Graphics g,Bitmap src,Rectangle rim){
  double scale=282.0/rim.Width;
  g.DrawImage(src,42-Round(rim.X*scale),230-Round(rim.Y*scale),Round(src.Width*scale),Round(src.Height*scale));
 }
 Bitmap CareKey(int id,int k){
  int a=k/2;
  Bitmap baseArt=CarePicture(id,a),src=k%2==0?baseArt:Activity(id,a);
  if(a==0)return Ground(src,290.0/src.Height);
  var b=new Bitmap(366,384);
  using(var g=Graphics.FromImage(b)){
   g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   g.PixelOffsetMode=PixelOffsetMode.Half;
   var rim=Rim(baseArt);
   g.SetClip(new Rectangle(0,0,366,230));
   AlignRim(g,src,k%2==0?rim:Rim(src));
   g.SetClip(new Rectangle(0,230,366,154));
   AlignRim(g,baseArt,rim);
  }
  return b;
 }
 void MovingCare(Graphics g,int id,int a,double time,int cx,int foot,int size,bool preview){
  int t=(int)(time*20+.00001)%(a==0?36:52);
  bool open=a==0?t<10||t>=19&&t<24:t>=26&&t<43;
  int k=a*2+(open?1:0);
  if(careKeys[id,k]==null)using(var art=CareKey(id,k))careKeys[id,k]=PetDots(art,id);
  int width=ActionWidth(id,size,preview);
  BlitGround(g,careKeys[id,k],cx,foot,width);
  int unit=Math.Max(1,Round(size/50.0));
  if(a==1&&size>90)for(int i=0;i<3;i++){
   double u=(time*.56+i/3.0)%1;
   int x=cx+(i==1?1:-1)*(width*2/5)+Round(unit*Math.Sin(6*u+i));
   int y=foot-Round(width*(.32+.50*u));
   if(u<.12||u>.90)Tile(g,x,y,unit,"0",Color.White);
   else Tile(g,x-2*unit,y,unit,".000./01120/01220/02220/.000.",Color.FromArgb(73,128,183),Color.White,Color.FromArgb(178,229,251));
  }
 }

 // Pre-render on the art build. Opening a large source PNG mid-roll can
 // otherwise cost several animation ticks on the first play.
 const int atlasColumns=94+12;
 const string atlasPath="동작원화/행동도트.png";
 void BakeAtlas(){
  using(var sheet=new Bitmap(atlasColumns*61,16*64))
  using(var g=Graphics.FromImage(sheet)){
   for(int id=0;id<16;id++){
    for(int i=0;i<atlasColumns;i++){
     if(id==0&&(i>=48&&i<51||i>=90&&i<94))continue;
     if(id!=0&&(i>=75&&i<78||i>=85&&i<90))continue;
     using(var art=i<48?RollOriginal(id,i):i<51?TrickOriginal(id,i-48):
       i<55?StretchOriginal(id,i-51):i<66?JumpOriginal(id,i-55):
       i<78?TripOriginal(id,i-66):i<90?WallOriginal(id,i-78):i<94?CareKey(id,i-90):ReactionOriginal(id,i-94))
     using(var dots=PetDots(art,id))g.DrawImageUnscaled(dots,61*i,64*id);
    }
   }
   sheet.Save(atlasPath,ImageFormat.Png);
  }
 }
 void LoadAtlas(){
  using(var stream=typeof(Mini).Assembly.GetManifestResourceStream("motion.png")){
   if(stream==null)return; // Source-art build
   using(var decoded=new Bitmap(stream))
   using(var sheet=new Bitmap(decoded)){
    if(sheet.Width!=atlasColumns*61||sheet.Height!=16*64)throw new InvalidDataException("Motion atlas dimensions");
    for(int id=0;id<16;id++){
     int column=0;
     foreach(var frames in new[]{rollDots,trickDots,stretchDots,jumpDots,tripDots,wallDots,careKeys,reactionDots}){
      int n=frames.GetLength(1);
      for(int k=0;k<n;k++,column++)
       frames[id,k]=sheet.Clone(new Rectangle(61*column,64*id,61,64),PixelFormat.Format32bppArgb);
     }
    }
   }
  }
 }
}
