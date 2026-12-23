using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

partial class Mini {
 // First three frame numbers are also used by the wall leap and roll.
 const int TripFrames=9;
 static readonly int[] poseOrder={0,3,4,1,5,6,2,7,8};
 static readonly string[] poseNames={"헛디딤","앞발 짚기","착지","엎드리기","눈 뜨기","고개 들기","앉기","볼 슥슥","다시 인사"};
 // Uniform scales from comparing the ears and cheeks against standing art.
 // Columns: leap, prone, seated, brace, impact, blink, push up, rub, wave.
 static readonly double[,] poseSize={
  {1,1,1,1,1,1,1,1,1},
  {1.05,1.04,1.06,1.04,1.04,1.04,1.05,1.06,1.08},
  {1.05,1.04,1.04,1.08,1.06,1.04,1.04,1.04,1.03},
  {1.04,1.04,1.02,1.09,1.04,1.04,1.03,1.02,1.01},
  {1.04,1.05,1.05,1.12,1.07,1.06,1.07,1.07,1.07},
  {1.10,1.10,1.13,1.10,1.10,1.10,1.11,1.13,1.11},
  {1.12,1.12,1.14,1.11,1.12,1.12,1.14,1.14,1.16},
  {1.07,1.10,1.09,1.07,1.10,1.10,1.12,1.09,1.15},
  {1.12,1.12,1.14,1.12,1.12,1.12,1.13,1.14,1.17},
  {1.11,1.12,1.14,1.11,1.12,1.12,1.14,1.14,1.18},
  {1.13,1.14,1.13,1.13,1.14,1.14,1.16,1.13,1.17},
  {1.08,1.11,1.11,1.10,1.11,1.11,1.11,1.11,1.12},
  {1.07,1.09,1.09,1.07,1.09,1.09,1.10,1.09,1.06},
  {1.12,1.14,1.15,1.13,1.14,1.14,1.20,1.20,1.26},
  {1.07,1.10,1.04,1.12,1.11,1.10,1.12,1.13,1.14},
  {1.12,1.14,1.16,1.14,1.14,1.14,1.23,1.22,1.26}
 };
 // One tick is 50 ms. Quicker animals spring up sooner, heavier pets pause.
 static readonly int[][] recoveryTimes={
  new[]{0,7,11,16,27,34,40,46,53},
  new[]{0,6,10,15,24,30,36,43,51},
  new[]{0,8,12,17,30,37,42,48,54},
  new[]{0,9,12,16,26,33,39,45,52}
 };
 static readonly int[] rhythms={0,0,1,2,1,0,1,2,1,0,0,2,2,0,3,3};
 static int RecoveryStep(int id,double tick){
  int[] times=recoveryTimes[rhythms[id]];
  int i=0;
  while(i+1<times.Length&&tick>=times[i+1])i++;
  return i;
 }
 // Find transparent gutters, avoiding a cut through a paw, ear or tail.
 static int[] Gutters(bool[] filled,int count){
  var result=new int[count+1];result[count]=filled.Length;
  for(int i=1;i<count;i++){
   int target=filled.Length*i/count,at=-1;
   for(int d=0;d<filled.Length/(count*3);d++){
    if(!filled[target-d]){at=target-d;break;}
    if(!filled[target+d]){at=target+d;break;}
   }
   if(at<0)throw new InvalidDataException("No clear gutter at "+target);
   int a=at,b=at;
   while(a>0&&!filled[a-1])a--;
   while(b+1<filled.Length&&!filled[b+1])b++;
   result[i]=(a+b+1)/2;
  }
  return result;
 }
 void LoadExtraPoses(int page,int offset,string resource,Bitmap[,] drawings){
  using(var stream=typeof(Mini).Assembly.GetManifestResourceStream(resource+page+".png"))
  using(var sheet=new Bitmap(stream)){
   int w=sheet.Width,h=sheet.Height;
   var pixels=Pixels(sheet);
   var lines=new bool[h];
   for(int i=0;i<pixels.Length;i++)if((uint)pixels[i]>>24>=145)lines[i/w]=true;
   int[] bands=Gutters(lines,3);
   for(int j=0;j<3;j++){
    var occupied=new bool[w];
    for(int y=bands[j];y<bands[j+1];y++)for(int x=0;x<w;x++)
     if((uint)pixels[y*w+x]>>24>=145)occupied[x]=true;
    int count=page==0?4:5;
    int[] cols=Gutters(occupied,count);
    for(int k=0;k<count;k++){
     int left=w,top=h,right=-1,bottom=-1;
     for(int y=bands[j];y<bands[j+1];y++)for(int x=cols[k];x<cols[k+1];x++){
      if((uint)pixels[y*w+x]>>24<145)continue;
      left=Math.Min(x,left);right=Math.Max(x,right);top=Math.Min(y,top);bottom=Math.Max(y,bottom);
     }
     if(left<=cols[k]||right>=cols[k+1]-1||top<=bands[j]||bottom>=bands[j+1]-1||right-left<110||bottom-top<100)
      throw new InvalidDataException("Check full-body art "+resource+page+"/"+offset+"/"+j+"/"+k);
     int id=page==0?0:1+(page-1)*5+k;
     drawings[id,offset+(page==0?4*j+k:j)]=sheet.Clone(Rectangle.FromLTRB(left,top,right+1,bottom+1),PixelFormat.Format32bppArgb);
    }
   }
  }
 }
 Bitmap StandingOriginal(int id){
  var src=Design(id).stand;
  int h=Math.Min(147,164*src.Height/src.Width)*2;
  int w=Round(h*src.Width/(double)src.Height);
  var b=new Bitmap(366,384);
  using(var g=Graphics.FromImage(b))g.DrawImage(src,(366-w)/2,360-h,w,h);
  return b;
 }
 void ReviewRecovery(){
  for(int page=0;page<3;page++)using(var sheet=new Bitmap(10*155,5*165))
  using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(255,248,229));
   for(int row=0;row<5;row++){
    int id=page*5+row+1;
    for(int k=0;k<=poseOrder.Length;k++){
     using(var shot=k==TripFrames?StandingOriginal(id):TripOriginal(id,poseOrder[k])){
      int x=k*155,y=row*165;
      g.DrawLine(Pens.Tan,x,y+152,x+155,y+152);
      g.DrawImage(shot,x,y,155,162);
     }
    }
   }
   sheet.Save("넘어지기/원화검수-0"+(page+1)+".png");
  }
 }
}
