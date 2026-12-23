using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Mini {
 readonly Bitmap[,] tricksHD=new Bitmap[16,3],activityHD=new Bitmap[16,3];
 readonly Bitmap[,] trickDots=new Bitmap[16,3],stretchDots=new Bitmap[16,4],jumpDots=new Bitmap[16,11];
 Bitmap Activity(int id,int index){
  if(activityHD[id,0]==null)LoadExtraPoses(PageOf(id),0,"careMove",activityHD);
  return activityHD[id,index];
 }
 Bitmap TrickOriginal(int id,int pose){
  if(tricksHD[id,0]==null)LoadExtraPoses(PageOf(id),0,"trick",tricksHD);
  double scale=1.02;
  if(id==5||id==15)scale=1.10;
  if(id==7)scale=1.07;
  return Ground(tricksHD[id,pose],scale);
 }
 // Timings in 50 ms ticks. Keep the order of the action (especially
 // tossing, catching and falling asleep) even on the second beat.
 static readonly int[][] trickTimes={
  null,
  new[]{12,22,36,43,51,58}, // show the shell, then cuddle
  new[]{8,13,20,26,34,41},  // two quick taps
  new[]{13,24,37,51},       // dip, lick, repeat
  new[]{7,12,18,23,29,34,40,45,50,56},
  new[]{12,22,42,49},       // pounce and catch
  new[]{14,25,45,54},
  new[]{13,30},             // settle on the cushion
  new[]{15,26},
  new[]{11,21,32,42,51,58},
  new[]{12,20,41,49},
  new[]{12,20,29,36,47,55},
  new[]{12,32},
  new[]{16,36},
  new[]{16,22,34,40,53,59},
  new[]{12,42}
 };
 static readonly string[] trickPoses={"","0121012","0101012","01212","01212121212",
  "01212","01212","012","012","0121012","01212","0121212","012","012","0121012","012"};
 static int TrickKey(int id,int t){
  int i=0;
  while(i<trickTimes[id].Length&&t>=trickTimes[id][i])i++;
  return trickPoses[id][i]-'0';
 }
 void DrawTrick(Graphics g,int id,double time,int cx,int foot,int size,bool preview){
  int t=(int)(time*20+.00001)%70;
  int pose=TrickKey(id,t);
  if(id==15)cx+=Round((Ease((t-9)/42.0)-.5)*(preview?0:outside?16:60));
  if(trickDots[id,pose]==null)using(var shot=TrickOriginal(id,pose))trickDots[id,pose]=PetDots(shot,id);
  int width=ActionWidth(id,size,preview);
  BlitGround(g,trickDots[id,pose],cx,foot,width);
  if(pose==2&&(id==7||id==12))SleepMarks(g,cx,foot,width,t-30);
  if(pose==2&&(id==1||id==6||id==8||id==9)&&t%27<8&&size>85)
   Star(g,cx-width*2/5,foot-width*2/3-(t%27));
 }
 Bitmap StretchOriginal(int id,int k){
  if(k==0)return id==0?Curl(0,0):StandingOriginal(id);
  if(k==1)return id==0?Curl(0,1):TripOriginal(id,2);
  if(k==2)return id==0?Curl(0,2):Curl(id,0);
  return id==0?TripOriginal(0,8):TripOriginal(id,6);
 }
 void DrawStretch(Graphics g,int id,double seconds,int cx,int foot,int size,bool preview){
  int t=(int)(seconds*20+.00001)%46;
  int k=t<4||t>=42?0:t<10||t>=35?1:t<19?2:3;
  if(k==0){DrawAction(g,id,Idle,0,cx,foot,size,preview);return;}
  if(stretchDots[id,k]==null)using(var art=StretchOriginal(id,k))stretchDots[id,k]=PetDots(art,id);
  BlitGround(g,stretchDots[id,k],cx,foot,ActionWidth(id,size,preview));
  if(!preview&&t>=18&&t<29)Star(g,cx+size/3,foot-size*2/3-(t-18));
 }
 // Keep the paws extended over the apex. Turn toward the ground, brace,
 // absorb the impact with a low pose, then return to standing.
 Bitmap JumpOriginal(int id,int k){
  if(k==0||k==8)return Curl(id,id==0?1:0);
  if(k==9)return id==0?Curl(0,9):TripOriginal(id,2);
  if(k==10)return id==0?Curl(0,11):StandingOriginal(id);
  if(k==7)return id==0?TripOriginal(0,2):TripOriginal(id,3);
  LoadTrip(id,id==0);
  var src=id==0?wallDrawings[0,7]:tripDrawings[id,0];
  double angle=new[]{0,-22,-14,-6,2,10,17}[k];
  return Ground(src,id==0?1:TripScale(id,0),angle);
 }
 void Launch(Graphics g,int id,bool land,double p,int cx,int foot,int size,bool preview){
  int k=land?(p<.36?8:p<.72?9:10):
   p<.09?0:p<.17?1:p<.26?2:p<.39?3:p<.55?4:p<.70?5:p<.87?6:7;
  if(k==10){DrawAction(g,id,Idle,0,cx,foot,size,preview);return;}
  if(jumpDots[id,k]==null)using(var art=JumpOriginal(id,k))jumpDots[id,k]=PetDots(art,id);
  BlitGround(g,jumpDots[id,k],cx,foot,ActionWidth(id,size,preview));
 }
 void ProofActivities(){
  using(var sheet=new Bitmap(14*98,16*103))
  using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(255,248,229));
   for(int id=0;id<16;id++)for(int k=id==0?6:0;k<14;k++){
    using(var shot=k<3?TrickOriginal(id,k):k<6?Ground(Activity(id,k-3),1.04):
      k<10?StretchOriginal(id,k-6):JumpOriginal(id,new[]{1,4,6,7}[k-10]))
     g.DrawImage(shot,k*98,id*103,98,103);
   }
   sheet.Save("동작원화/특기와생활-흐름.png");
  }
 }
}
