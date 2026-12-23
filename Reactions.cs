using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

partial class Mini {
 // Pose numbers are shared across species. The rabbit has all twelve
 // drawings on its own sheet. Friends reuse their sit, rub and brace keys.
 readonly Bitmap[,] greetings=new Bitmap[16,12],reactionDots=new Bitmap[16,12];
 Bitmap ReactionOriginal(int id,int k){
  if(greetings[id,0]==null)LoadExtraPoses(PageOf(id),0,"greet",greetings);
  if(id==0)return k<4?Upright(greetings[0,k],id):Ground(greetings[0,k],1.1);
  double scale=StandingHeight(id)/(double)greetings[id,0].Height;
  switch(k){
   case 0:return StandingOriginal(id);
   case 1:return Upright(greetings[id,0],id);
   case 2:return TripOriginal(id,8);
   case 3:return Upright(greetings[id,1],id);
   case 4:return TripOriginal(id,2);
   case 5:return TripOriginal(id,7);
   case 6:return Ground(greetings[id,2],scale,-5);
   case 7:return Ground(greetings[id,2],scale);
   case 8:return Curl(id,0);
   case 9:return Ground(greetings[id,0],scale,-9);
   case 10:return Ground(Activity(id,2),285.0/Activity(id,2).Height);
   case 11:return TripOriginal(id,6);
   default:throw new ArgumentOutOfRangeException("k");
  }
 }
 void ProofReactions(){
  using(var sheet=new Bitmap(120*12,126*16))
  using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(255,244,219));
   for(int id=0;id<16;id++)for(int k=0;k<12;k++)
    using(var art=ReactionOriginal(id,k)){
     int x=k*120,y=id*126;
     g.DrawLine(Pens.Tan,x,y+118,x+120,y+118);
     g.DrawImage(art,x,y,120,126);
    }
   sheet.Save("동작원화/교감-흐름.png");
  }
 }
 static void SleepMarks(Graphics g,int cx,int foot,int size,int t){
  if(t<0)return;
  for(int i=0;i<2;i++){
   int f=t-i*13;if(f<0)continue;
   double u=(f%32)/32.0;
   if(u>=.79)continue;
   int x=cx+Round(size*(.371+.014*u)),y=foot-Round(size*(.696+.31*u));
   int unit=Math.Max(1,Round(size*(u<.36?.016:.021)));
   Tile(g,x,y,unit,"00000/...0./..0../.0.../00000",Color.FromArgb(60,94,161));
  }
 }
 static readonly int[] jumpHeights={24,19,24,13,19,26,27,14,26,17,21,12,12,22,26,15};
 static bool Reacts(int a){
  return a==3||a==7||a==9||a==10||a==11||a==Recover||a==Look||a==Doze||a==Butterfly;
 }
 // The faster animals reach out sooner and linger less before landing.
 static int ReactionKey(int id,int a,int t){
  int delay=rhythms[id];
  if(a==3){
   if(t<2||t>=66)return 0;
   if(t<6+delay)return 1;
   if(t<10+delay)return 2;
   if(t<26+delay)return 3;
   if(t<32+delay)return 2;
   if(t<39+delay)return 1;
   if(t<45+delay)return 2;
   return t<59+delay?3:2;
  }
  if(a==7){
   int beat=t%(periods[id]+5);
   return t<3||t>=64?0:beat<5?1:beat<11?2:beat<17?3:2;
  }
  if(a==Look)return t<5||t>=53?0:t<14?1:t<20?2:t<32?4:t<43?1:2;
  if(a==Doze){
   if(t<4||t>=88)return 0;
   if(t<11||t>=82)return 4;
   if(t<22+delay||t>=76)return 5;
   return t>=46&&t<52+delay?5:t<29+delay||t>=43&&t<56+delay||t>=70?6:7;
  }
  if(a==9)return t<4?11:t<8?8:t<19?7:t<24?6:5;
  if(a==10)return t<3?11:t<6?4:0;
  if(a==Recover)return t<3?5:t<8?4:t<11?2:0;
  if(a==Butterfly){
   if(t<8||t>=94)return 0;
   if(t>=35&&t<56)return t<43?2:4;
   if(t>=86)return 3;
   int beat=t-(t<35?10:60);
   return beat<4?1:beat<9?8:beat<17?9:beat<21?11:1;
  }
  return t<3?0:t<8?8:t<15?9:t<20?10:t<24?11:t<28?4:0;
 }
 static double JumpLift(int a,double t){
  double u=a==11?(t-8)/12:a==Butterfly?((t<45?t-19:t-69)/8):-1;
  return u<=0||u>=1?0:4*u*(1-u);
 }
 void DrawReaction(Graphics g,int id,int a,double seconds,int cx,int foot,int size,bool preview){
  double time=seconds*20+.00001;
  if(preview)time%=Duration(a);
  int t=(int)time;
  int k=ReactionKey(id,a,t);
  int width=ActionWidth(id,size,preview);
  if(k==0)DrawAction(g,id,Idle,seconds,cx,foot,size,preview);
  else{
   if(reactionDots[id,k]==null)using(var art=ReactionOriginal(id,k))reactionDots[id,k]=PetDots(art,id);
   var pose=reactionDots[id,k];
   int lift=Round(jumpHeights[id]*JumpLift(a,time)*width/183.0);
   if(lift>0){
    // Reserve headroom for the upright rabbit ear, even in the 0.3x room.
    int[] px=Pixels(pose);
    int top=Array.FindIndex(px,p=>p<0)/61;
    int last=Array.FindLastIndex(px,p=>p<0)/61;
    int room=preview?size-3:outside?180:id==0?170:143;
    int maxLift=Math.Max(0,room-Round(width*(last+1-top)/61.0));
    lift=Math.Min(lift,maxLift);
    if(outside&&!preview)lift=3*Math.Min(Round(lift/3.0),maxLift/3);
   }
   BlitGround(g,pose,cx,foot-lift,width);
  }
  var state=g.Save();
  g.TranslateTransform(cx,foot);
  g.ScaleTransform(width/183f,width/183f);
  g.InterpolationMode=InterpolationMode.NearestNeighbor;
  g.PixelOffsetMode=PixelOffsetMode.Half;
  if(a==3){
   int f=t<36?t-6:t-39;
   if(f>=0&&f<26){
    int unit=f<3||f>21?3:4;
    int side=!preview&&!outside?90:74;
    Tile(g,side-3*unit,-145-Round(f*.84),unit,".00.00./0210110/0111110/.01110./..010../...0...",brown,Color.LightCoral,Color.White);
   }
  }else if(a==Doze){
   if(t>=24&&t<76)SleepMarks(g,0,0,180,t-24);
  }else if(a==Look){
   if(k==1)Star(g,65,-146+(t/3)%4);
  }else if(a==Butterfly){
   // Two approaches, both on the side the pet faces.
   double beat=(time-23)*Math.PI/25;
   int x=Round(59+12*Math.Cos(beat));
   int y=Round(-150-12*Math.Cos(beat)+6*Math.Sin(2*beat));
   Tile(g,x-15,y,4,t%6<3?"00.....00/010.0.010/011020110/011222110/.0022200./.0102010./..00.00..":"..00.00../..01010../..01010../...020.../..01010../..00.00..",brown,Color.LightPink,Color.Gold);
  }else if(a==7&&t>=3&&t<64){
   int beat=t-3;
   if(beat%28<23)Note(g,61,-111-2*(beat%28),Color.LightPink);
   if(beat>=12&&(beat-12)%28<22)Note(g,-84,-118-2*((beat-12)%28),Color.SkyBlue);
  }else if(a==9){
   for(int j=0;j<3;j++){
    double theta=t*.23+j*Math.PI*2/3;
    int x=Round(63*Math.Sin(theta))-10;
    int y=-163+Round(7*Math.Cos(theta));
    Tile(g,x,y,3,"...0.../..010../..010../0111110/..010../..010../...0...",Color.DarkOrange,Color.LemonChiffon);
   }
  }
  g.Restore(state);
 }
}
