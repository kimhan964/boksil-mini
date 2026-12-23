using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

partial class Mini {
 const string proofDir="동작원화/검수/";
 void CheckRollFrame(Bitmap frame,int id,int t){
  int[] p=Pixels(frame);
  int last=0;
  for(int i=0;i<p.Length;i++)if(p[i]<0){
   int x=i%122;
   if(x==0||x==121||i<122)throw new InvalidDataException("Roll edge "+id+" / "+t);
   last=i;
  }
  Check(last/122==121,"Roll floor "+id+" / "+t+" y="+last/122);
 }
 static readonly int[] outsideFilms={Roll,5,KickOff,Overhead,0,1,Stretch,Stumble,3,Doze,11,Butterfly,Look,7,9,Recover,10};
 static readonly int[] roomFilms={5,0,1,Stretch,3,Doze,11,Butterfly,Look,7};
 // A fixed 9 x 7 patch inside the head in the 122 x 128 desktop render.
 // Check the reference color throughout the motion, including both handoffs.
 static readonly int[,] headSamples={
  {68,53,0xffefd8},
  {54,42,0xd9b39e},
  {56,46,0xd4d7e0},
  {56,46,0xf6d49f},
  {47,49,0xffefd8},
  {62,41,0xffefd8},
  {76,50,0xf6d49f},
  {38,52,0xa5674b},
  {66,52,0xffc56f},
  {65,46,0xe9dad0},
  {77,54,0xed8776},
  {55,49,0xfff8ed},
  {60,49,0xd2c1bb},
  {60,36,0xffefd8},
  {60,38,0xd9b39e},
  {56,34,0x9485bc}
 };
 void CheckStandingTransition(int id,int action){
  Care(Idle);facing=1;
  int[] standing;
  using(var frame=DisplayFrame())standing=Pixels(frame);
  Care(action);facing=1;
  foreach(int age in new[]{0,Duration(action)-1}){
   tick=started+age;
   using(var frame=DisplayFrame()){
    var pixels=Pixels(frame);
    for(int i=0;i<pixels.Length;i++)if(standing[i]!=pixels[i])
     throw new InvalidDataException("standing transition "+id+"/"+action+"/"+age+" outside="+outside+" pixel="+i);
   }
  }
 }
 void CheckReactionFrame(Bitmap b,int id,int a,int t){
  int[] px=Pixels(b);
  if(a==3){
   int x=headSamples[id,0],y=headSamples[id,1],ink=headSamples[id,2],matches=0;
   for(int row=y-3;row<=y+3;row++)for(int col=x-4;col<=x+4;col++)
    if((px[row*b.Width+col]&0xffffff)==ink)matches++;
   Check(matches>31,"coat color "+id+"/"+t+" matches="+matches);
  }
  int top=Array.FindIndex(px,p=>p<0)/122;
  int bottom=Array.FindLastIndex(px,p=>p<0)/122;
  if(top<1||bottom<92||bottom>122)throw new InvalidDataException("reaction bounds "+id+"/"+a+"/"+t+" "+top+".."+bottom);
  if(a==11&&t>=11&&t<=17)Check(bottom<119,"jump height "+id+"/"+t);
  if(t>=8&&t<=26&&a==3)Check(bottom==121,"petting contact "+id+"/"+t);
 }
 void ActionFilm(){
  try{
   Directory.CreateDirectory(proofDir);
   var frames=new List<string>();
   var lookup=new Dictionary<string,int>();
   var movies=new List<string>();
   int total=0;
   var area=Area();
   using(var meadow=Meadow())
   using(var rollProof=new Bitmap(122*12,128*16))
   using(var careProof=new Bitmap(122*12,128*16))
   using(var reactionProof=new Bitmap(122*12,128*16))
   using(var reactions=Graphics.FromImage(reactionProof))
   using(var roll=Graphics.FromImage(rollProof))
   using(var care=Graphics.FromImage(careProof)){
    reactions.Clear(Color.FromArgb(205,229,223));
    roll.Clear(Color.FromArgb(204,224,220));
    care.Clear(Color.FromArgb(255,244,219));
    for(int id=0;id<16;id++){
     Pick(id,false);
     var clips=new List<string>();
     for(int clip=0;clip<outsideFilms.Length+roomFilms.Length;clip++){
      bool room=clip>=outsideFilms.Length;
      int a=room?roomFilms[clip-outsideFilms.Length]:outsideFilms[clip];
      if(outside==room)Toggle();
      bool wall=OnWall(a);
      int startX=area.Left+30;
      Place(new Point(startX,area.Bottom-Height));facing=1;
      if(a==Stretch||a==Roll)CheckStandingTransition(id,a);
      Care(a);
      if(wall){
       var stage=new Rectangle(area.Left,area.Top,520,356);
       edgeSide=1;edgeBase=stage.Right-Width-24;
       PlanWall(stage);
      }
      int length=until-started;
      bool reactionGif=!room&&(id==0&&a==Doze||id==2&&a==3||id==6&&a==11);
      var path=new Point[length];
      var seq=new List<string>();
      var poses=new HashSet<int>();
      int previousX=startX;
      using(var atlas=new Bitmap(122*10,128*((length+9)/10)))
      using(var g=Graphics.FromImage(atlas)){
       for(int t=0;t<length;t++){
        tick=started+t;
        if(wall)WallAt(t);
        if(a==Roll){
         Track(1);
         Check(Left>=previousX&&area.Contains(Bounds),"roll path");
         if(t<=5||t>31)Check(Left==previousX,"sliding at rest");
         previousX=Left;
        }
        using(var b=DisplayFrame()){
         total++;
         if(!room)b.MakeTransparent(Color.Magenta);
         string url=WebFrame(b);int key;
         if(!lookup.TryGetValue(url,out key)){key=frames.Count;frames.Add(url);lookup.Add(url,key);}
         if(!wall||segment==(a==KickOff?Part.Jump:Part.Across))poses.Add(key);
         int x=wall?Left-route.Left:a==Roll?Left-startX+29:room?(432-b.Width)/2:155;
         int y=wall?Top-route.Top:room?(176-b.Height)/2:22;
         if(room)Check(x>=0&&y>=0,"device preview bounds");
         seq.Add("["+key+","+x+","+y+"]");
         if(a==Roll){
          CheckRollFrame(b,id,t);
          int col=Array.IndexOf(new[]{0,5,9,11,14,17,20,23,26,29,33,38},t);
          if(col>=0)roll.DrawImageUnscaled(b,col*122,id*128);
          path[t]=new Point(x,y);
          g.DrawImageUnscaled(b,t%10*122,t/10*128);
         }
         if(!room&&Reacts(a)){
          CheckReactionFrame(b,id,a,t);
          int col=a==3?(t==5?0:t==9?1:t==17?2:-1):a==Doze?(t==15?3:t==26?4:t==35?5:-1):
           a==11?(t==5?6:t==12?7:t==17?8:t==22?9:-1):a==Butterfly&&t==23?10:a==9&&t==13?11:-1;
          if(col>=0)reactions.DrawImageUnscaled(b,col*122,id*128);
          if(reactionGif){
           path[t]=new Point(x,y);g.DrawImageUnscaled(b,t%10*122,t/10*128);
          }
         }
         if(!room){
          int col=a==5?(t==3?0:t==17?1:t==(id==15?46:38)?2:-1):
           a==0?(t==3?3:t==15?4:-1):a==1?(t==7?5:t==32?6:-1):
           a==Stretch?(t==13?7:t==22?8:-1):
           a==KickOff&&segment==Part.Jump?(t==length-29?9:t==length-14?10:-1):
           a==KickOff&&t==length-9?11:-1;
          if(col>=0)care.DrawImageUnscaled(b,col*122,id*128);
         }
        }
       }
       if(reactionGif){
        string outGif=proofDir+names[id]+"-"+(id==0?"꾸벅꾸벅":id==2?"쓰다듬기":"폴짝")+".gif";
        WritePathGif(meadow,atlas,path,outGif,false);
        using(var film=Image.FromFile(outGif))Check(film.GetFrameCount(FrameDimension.Time)==length,"reaction GIF length");
       }
       if(a==Roll){
        Check(Left-startX==252,"roll distance");
        if(id==0||id==2||id==6){
         string gif=proofDir+names[id]+"-구르기.gif";
         WritePathGif(meadow,atlas,path,gif,false);
         using(var movie=Image.FromFile(gif))Check(movie.GetFrameCount(FrameDimension.Time)==48,"gif duration");
        }
        facing=1;Place(new Point(area.Right-Width,Floor()));Care(Roll);
        Check(facing==-1,"turn at edge");
        for(int k=0;k<48;k++){
         tick=started+k;Track(1);
         using(var b=DisplayFrame()){b.MakeTransparent(Color.Magenta);CheckRollFrame(b,id,k);total++;}
         Check(area.Contains(Bounds),"reverse roll bounds");
        }
       }
      }
      Check(poses.Count>=(a==Roll?15:a==KickOff?7:a==5&&id!=0?3:2),"static pose "+id+"/"+a+" count="+poses.Count);
      clips.Add("["+string.Join(",",seq)+"]");
      tick=until;FinishExcursion();
     }
     movies.Add("[\""+names[id]+"\",\""+tricks[id]+"\",["+string.Join(",",clips)+"]]");
    }
    reactionProof.Save(proofDir+"교감.png");
    rollProof.Save(proofDir+"구르기.png");
    careProof.Save(proofDir+"생활.png");
    File.WriteAllText(proofDir+"동작보기.html",File.ReadAllText("action-template.html")
     .Replace("/*ROOM*/",outsideFilms.Length.ToString())
     .Replace("/*SPRITES*/",string.Join(",\n",frames)).Replace("/*MOVIES*/",string.Join(",\n",movies))
     .Replace("/*BG*/",WebFrame(meadow)));
   }
   File.WriteAllText("action-test.txt","PASS "+total+" frames, 16 animals, 1536 roll frames grounded both ways, "+(outsideFilms.Length+roomFilms.Length)+" clips each, 6 GIF timelines.");
  }catch(Exception e){File.WriteAllText("action-test.txt",e.ToString());Environment.ExitCode=1;}
 }
}
