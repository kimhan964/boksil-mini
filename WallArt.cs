using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Mini {
 readonly Bitmap[,] wallDots=new Bitmap[16,12];
 static readonly double[] wallScale={1,1.00,1,.99,1,1,.96,.96,.98,.98,.98,.92,.91,.95,.92,.94};
 // Offset the seat to the centre of the chest, excluding long tails.
 static readonly int[] offsets={0,8,7,0,0,0,38,14,29,18,21,0,0,0,0,0};
 static bool Seated(int id,int index){return id==0?index>=8:index==2||index==6;}
 Bitmap WallOriginal(int id,int index){
  LoadTrip(id,true);
  bool kick=id!=0&&index==6;
  var src=kick?Activity(id,2):wallDrawings[id,index];
  bool sit=Seated(id,index);
  double scale=wallScale[id];
  if(kick)scale*=Math.Min(wallDrawings[id,2].Height/(double)src.Height,339.0/(src.Width*scale));
  if(index==4&&id>=6&&id<=10)scale*=1.06;
  int w=Round(src.Width*scale),h=Round(src.Height*scale);
  var frame=new Bitmap(366,384);
  using(var g=Graphics.FromImage(frame)){
   g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   g.PixelOffsetMode=PixelOffsetMode.Half;
   int x=id==0&&index==7?(366-w)/2:366-w,y=354-h;
   if(id>0&&index>=3){
    int reference=Round(wallDrawings[id,0].Height*wallScale[id]);
    y=Math.Min(372-h,354-reference+Round((reference-h)*.25));
   }
   if(sit){
    x=Math.Max(1,(366-w)/2-offsets[id]);y=362-h;
    int seat=id==0?315:327;
    using(var dark=new Pen(Color.FromArgb(86,44,29),13))
    using(var cord=new Pen(Color.FromArgb(255,202,105),6)){
     foreach(int u in new[]{82,284}){
      g.DrawLine(dark,u,0,u,seat);g.DrawLine(cord,u,0,u,seat);
      for(int j=9;j<seat-10;j+=32){
       g.FillEllipse(Brushes.SaddleBrown,u-11,j-11,22,22);
       g.FillEllipse(Brushes.Wheat,u-6,j-6,12,12);
      }
     }
    }
    g.FillRectangle(Brushes.SaddleBrown,54,seat-7,258,38);
    g.FillRectangle(Brushes.LightCoral,64,seat,238,22);
    g.FillRectangle(Brushes.Bisque,64,seat,238,8);
   }
   g.DrawImage(src,x,y,w,h);
  }
  return frame;
 }
 void ShowWallArt(Graphics g,int id,Part part,double p,double beat,int action,int cx,int foot,int size){
  bool sit=part==Part.Across,slide=part==Part.Down&&action!=Climb;
  double u=beat-Math.Floor(beat);
  int f=(int)(u*4);
  if(id==0){
   if(sit)f=8+new int[]{0,2,1,3}[(int)(beat*1.6)%4];
   else if(slide)f=5;
   else if(part==Part.Hang)f=action==KickOff?6:4;
   else if(part==Part.Down)f=3-f;
  }else if(sit)f=(beat*.83%1)>.32&&(beat*.83%1)<.72?6:2;
  else if(slide)f=1;
  else if(part==Part.Hang){
   // A tucked brace before pushing off. Effort marks belong to the slide only.
   f=p<.24?3:p<.68?0:5;
  }else{
   // One reach, one pull per change in vertical speed.
   if(part==Part.Down)u=1-u;
   f=u<.26?4:u<.50?3:u<.76?(id>=11?4:0):3;
   if(part==Part.Down&&p<.09)f=5;
  }
  if(wallDots[id,f]==null)using(var original=WallOriginal(id,f))wallDots[id,f]=PetDots(original,id);
  Bitmap pose=wallDots[id,f];
  var state=g.Save();
  g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
  int bob=sit?Round(Pulse(beat*.83%1)*2):0;
  int y=foot-size-Round(size*bob/61.0);
  g.DrawImage(pose,cx-size/2,y,size,Round(size*64.0/61));
  g.Restore(state);
 }
 void ReviewWalls(){
  using(var plate=new Bitmap(4*222,3*234))
  using(var g=Graphics.FromImage(plate)){
   g.Clear(Color.FromArgb(255,248,229));
   for(int i=0;i<12;i++)using(var art=WallOriginal(0,i)){
    int x=i%4*222,y=i/4*234;
    g.DrawImage(art,x,y,219,230);
    if(i<8)g.DrawLine(Pens.Tan,x+220,y,x+220,y+230);
   }
   plate.Save("벽놀이/토끼-원화동작.png");
  }
  int[] order={0,3,4,5,1,2};
  using(var sheet=new Bitmap(15*125,order.Length*132))
  using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(255,248,229));
   for(int id=1;id<16;id++)for(int j=0;j<order.Length;j++)using(var frame=WallOriginal(id,order[j])){
    g.DrawImage(frame,(id-1)*125,j*132,125,131);
    g.DrawLine(Pens.Tan,id*125-1,j*132,id*125-1,j*132+131);
   }
   sheet.Save("벽놀이/단짝들-원화동작.png");
  }
 }
}
