using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;

partial class Mini{
 // All poses come from full-resolution drawings. The contact point is the
 // lowest painted pixel, independent of spacing on the source sheet.
 readonly Bitmap[,] tripDrawings=new Bitmap[16,12];
 static readonly int[][] columns={
  new[]{0,384,768,1152,1536},new[]{0,330,632,928,1214,1536},
  new[]{0,326,610,925,1228,1536},new[]{0,313,610,920,1220,1536}
 };
 static readonly int[] rows={0,380,689,1024};
 static readonly int[] landmarks={0,3,6,8,10,12,16,30,39,45,49,54};
 static readonly int[] widths={0,52,50,49,48,52,51,47,51,51,51,49,50,51,51,50};
 readonly Bitmap[,] wallDrawings=new Bitmap[16,12];
 static readonly int[][] wallColumns={
  new[]{0,384,768,1152,1536},new[]{0,324,619,920,1202,1536},
  new[]{0,335,621,922,1218,1536},new[]{0,297,610,927,1220,1536}
 };
 void LoadTrip(int id,bool wall=false){
  var drawings=wall?wallDrawings:tripDrawings;
  if(drawings[id,0]!=null)return;
  int page=id==0?0:(id-1)/5+1;
  using(var stream=typeof(Mini).Assembly.GetManifestResourceStream((wall?"wall":"fall")+page+".png"))
  using(var sheet=new Bitmap(stream)){
   var pixels=Pixels(sheet);
   int[] cols=(wall?wallColumns:columns)[page];
   int[] bands=wall?(page==3?new[]{0,365,700,1024}:new[]{0,342,681,1024}):rows;
   for(int j=0;j<3;j++)for(int k=0;k<cols.Length-1;k++){
    int left=sheet.Width,top=sheet.Height,right=-1,bottom=-1;
    for(int y=bands[j];y<bands[j+1];y++)for(int x=cols[k];x<cols[k+1];x++){
     if((uint)pixels[y*sheet.Width+x]>>24<145)continue;
     left=Math.Min(x,left);right=Math.Max(x,right);top=Math.Min(y,top);bottom=Math.Max(y,bottom);
    }
    if(left<=cols[k]||right>=cols[k+1]-1||top<=bands[j]||bottom>=bands[j+1]-1||right-left<140)throw new InvalidDataException("Trip sheet bounds "+page+"/"+j+"/"+k);
    int animal=page==0?0:1+(page-1)*5+k;
    int index=page==0?j*4+k:j;
    var art=sheet.Clone(Rectangle.FromLTRB(left,top,right+1,bottom+1),PixelFormat.Format32bppArgb);
    drawings[animal,index]=art;
   }
  }
  if(page>0){
   if(wall)LoadExtraPoses(page,3,"grip",drawings);
   else{LoadExtraPoses(page,3,"impact",drawings);LoadExtraPoses(page,6,"rise",drawings);}
  }
 }
 static int TripIndex(int id,double tick){
  if(id!=0)return poseOrder[RecoveryStep(id,tick)];
  int i=0;
  while(i<11&&tick>=landmarks[i+1])i++;
  return i;
 }
 double TripScale(int id,int index){
  // Face diameter stays fixed through the tumble. No stretching to cell size.
  if(id==0)return new double[]{1,1,1,1.03,1.05,1.04,1.04,1.04,1.04,1.04,1.02,1.04}[index];
  double longest=0;
  for(int i=0;i<3;i++)longest=Math.Max(longest,tripDrawings[id,i].Width);
  double scale=widths[id]*6/longest;
  var src=tripDrawings[id,index];
  if(index>=6)scale*=tripDrawings[id,2].Height/(double)tripDrawings[id,7].Height;
  else if(index>=3)scale*=tripDrawings[id,1].Width/(double)tripDrawings[id,5].Width;
  return Math.Min(scale*poseSize[id,index],Math.Min(348.0/src.Width,340.0/src.Height));
 }
 static int Air(int id,double t){
  if(id==0)return Round(5*Pulse((t-1)/7));
  int contact=recoveryTimes[rhythms[id]][1];
  return Round((gait[id]==Gait.Leap?6:gait[id]==Gait.Float?5:4)*Pulse(t/contact));
 }
 static bool StandingAfterTrip(int id,int index){return index==(id==0?11:8);}
 Bitmap TripOriginal(int id,int index){
  LoadTrip(id);
  var src=tripDrawings[id,index];
  if(StandingAfterTrip(id,index))return Upright(src,id);
  double scale=TripScale(id,index);
  int w=Round(src.Width*scale),h=Round(src.Height*scale);
  var shot=new Bitmap(366,384);
  using(Graphics g=Graphics.FromImage(shot)){
   g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.Half;
   g.DrawImage(src,(366-w)/2,360-h,w,h);
  }
  return shot;
 }
 void ReviewOriginal(){
  try{
   using(var sheet=new Bitmap(4*305,3*320))
   using(var g=Graphics.FromImage(sheet)){
    g.Clear(Color.FromArgb(255,248,229));
    for(int i=0;i<12;i++){
     using(var frame=TripOriginal(0,i)){
      int x=i%4*305,y=i/4*320;
      g.DrawLine(Pens.Tan,x,y+300,x+305,y+300);
      g.DrawImage(frame,x,y-5*Air(0,landmarks[i]),305,320);
     }
    }
    sheet.Save("넘어지기/토끼-원화동작.png");
   }
   using(var sheet=new Bitmap(15*125,TripFrames*132))
   using(var g=Graphics.FromImage(sheet)){
    g.Clear(Color.FromArgb(255,248,229));
    for(int id=1;id<16;id++)for(int j=0;j<TripFrames;j++)using(var frame=TripOriginal(id,poseOrder[j])){
     g.DrawImage(frame,(id-1)*125,j*132,125,131);
    }
    sheet.Save("넘어지기/단짝들-원화동작.png");
   }
   ReviewRecovery();ReviewWalls();
   ProofReactions();ProofRoll();ProofActivities();BakeAtlas();
   File.WriteAllText("art-test.txt","PASS 147 trip and 102 wall drawings plus 57 roll, 45 signature and 45 activity and 57 reaction drawings.");
  }catch(Exception e){File.WriteAllText("art-test.txt",e.ToString());Environment.ExitCode=1;}
 }
}
