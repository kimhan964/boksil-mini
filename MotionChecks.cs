using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;
partial class Mini {
 static string WebFrame(Bitmap image){
  using(var stream=new MemoryStream()){
   image.Save(stream,ImageFormat.Png);
   return "\"data:image/png;base64,"+Convert.ToBase64String(stream.ToArray())+"\"";
  }
 }
 void ReviewTripFilm(){
  var items=new System.Collections.Generic.List<string>();
  fraction=0;
  for(int i=0;i<16;i++){
   species=i;facing=1;Care(Stumble);
   int count=i==0?12:TripFrames;
   using(var original=new Bitmap(366*4,384*(i==0?4:3)))
   using(var raw=Graphics.FromImage(original))
   using(var grid=new Bitmap(122*8,128*8))
   using(var dots=Graphics.FromImage(grid)){
    for(int j=0;j<count;j++)using(var pose=TripOriginal(i,j))raw.DrawImageUnscaled(pose,j%4*366,j/4*384);
    if(i==0){
     var state=raw.Save();raw.TranslateTransform(0,384*3);raw.ScaleTransform(2,2);
     DrawAction(raw,0,Idle,0,92,183,176,false);raw.Restore(state);
    }else using(var rest=StandingOriginal(i))raw.DrawImageUnscaled(rest,count%4*366,count/4*384);
    int transitions=0;
    int[] index=new int[61],lift=new int[61];
    for(int t=0;t<=60;t++){
     tick=started+t;
     using(var frame=Render(2)){
      frame.MakeTransparent(Color.Magenta);dots.DrawImageUnscaled(frame,t%8*122,t/8*128);
      int painted=0,baseY=0;
      int[] pixels=Pixels(frame);
      for(int n=0;n<pixels.Length;n++)if((uint)pixels[n]>>24!=0){
       painted++;baseY=n/frame.Width;
       if(i>0&&(n%frame.Width==0||n%frame.Width==frame.Width-1||n<frame.Width))
        throw new InvalidDataException("Clipped pose "+i+"/"+t);
      }
      Check(painted>900,"empty pose "+i+"/"+t);
      if(i>0&&t>=recoveryTimes[rhythms[i]][1]&&t<58)Check(Math.Abs(baseY-121)<=2,"foot contact "+i+"/"+t+" y="+baseY);
     }
     index[t]=t>=58?count:TripIndex(i,t);lift[t]=Air(i,t);
     if(t>0&&index[t]!=index[t-1])transitions++;
    }
    Check(transitions==count,"missing poses "+i);
    items.Add("[\""+names[i]+"\","+WebFrame(original)+","+WebFrame(grid)+",["+string.Join(",",index)+"],["+string.Join(",",lift)+"]]");
   }
  }
  File.WriteAllText("넘어지기/동작비교.html",File.ReadAllText("trip-template.html")
   .Replace("/*LABELS*/","'"+string.Join("','",poseNames)+"'").Replace("/*ORDER*/",string.Join(",",poseOrder))
   .Replace("/*FRAMES*/",string.Join(",\n",items)));
  for(int page=0;page<3;page++)using(var sheet=new Bitmap((TripFrames+1)*122,5*128))
  using(var g=Graphics.FromImage(sheet)){
   g.Clear(Color.FromArgb(202,224,219));
   for(int row=0;row<5;row++){
    species=page*5+row+1;facing=1;Care(Stumble);
    for(int k=0;k<=TripFrames;k++){
     tick=started+(k==TripFrames?58:recoveryTimes[rhythms[species]][k]);
     using(var b=Render(2)){
      b.MakeTransparent(Color.Magenta);g.DrawImageUnscaled(b,k*122,row*128);
     }
    }
   }
   sheet.Save("넘어지기/도트검수-0"+(page+1)+".png");
  }
 }
 void ReviewRoomTrip(){
  if(outside)Toggle();
  using(var board=new Bitmap(4*314,4*333))
  using(var g=Graphics.FromImage(board)){
   g.Clear(Color.FromArgb(202,224,219));
   for(int i=0;i<16;i++){
    Pick(i,false);Care(Stumble);
    int[] times=i==0?landmarks:recoveryTimes[rhythms[i]];
    // Draw without the room clip so a cropped tail at the apex fails the test.
    if(i!=0)using(var probe=new Bitmap(242,192))
    using(var paint=Graphics.FromImage(probe)){
     for(int t=0;t<58;t++){
      paint.Clear(Color.Transparent);
      DrawStumble(paint,i,t*.05,121,180,156,false);
      int[] rgba=Pixels(probe);
      for(int n=0;n<36*probe.Width;n++)
       if((uint)rgba[n]>>24!=0)throw new InvalidDataException("Room top "+i+"/"+t);
     }
    }
    for(int k=0;k<times.Length;k++){
     tick=started+times[k];
     using(var pose=Render(2)){
      if(k!=(i%4==0?1:i%4==1?2:i%4==2?5:7))continue;
      pose.MakeTransparent(Color.Magenta);
      g.DrawImageUnscaled(pose,314*(i%4),333*(i/4));
     }
    }
   }
   board.Save("넘어지기/기기검수.png");
   Pick(0,false);
  }
 }
 void CheckMotions(){
  try{
   ReviewRoomTrip();
   if(!outside)Toggle();
   using(var board=new Bitmap(976,1024))
   using(var g=Graphics.FromImage(board)){
    g.Clear(Color.FromArgb(202,224,219));
    for(int i=0;i<16;i++){
     species=i;
     for(int k=0;k<4;k++){
      int a=k==0?Stumble:k==1?Climb:k==2?Overhead:Slide;
      Care(a);tick+=k==0?22:1;
      if(k!=0)WallAt(approach+(k==1?2:up+hold+2));
      facing=1;
      using(var b=Render(2)){
       b.MakeTransparent(Color.Magenta);
       g.DrawImageUnscaled(b,122*((i%2)*4+k),128*(i/2));
      }
     }
    }
    board.Save("wall-friends.png");
   }
   ReviewTripFilm();
   species=0;
   using(var board=new Bitmap(8*122,4*128))
   using(var g=Graphics.FromImage(board)){
    g.Clear(Color.FromArgb(202,224,219));
    for(int i=0;i<32;i++){
     Care(Stumble);tick+=i*2;facing=1;
     using(var b=Render(2)){
      b.MakeTransparent(Color.Magenta);g.DrawImageUnscaled(b,122*(i%8),128*(i/8));
     }
    }
    board.Save("fall-frames.png");
   }
   var bounds=Area();
   foreach(int a in new[]{Slide,Climb,Overhead,KickOff}){
    foreach(int side in new[]{-1,1}){
     Place(new Point(side<0?bounds.Left+Width:bounds.Right-2*Width,Floor()));
     Care(a);
     int start=Left;
     Check(edgeSide==side,"wall direction");
     var prev=Location;
     bool climbed=false,touched=false;
     for(int i=0;i<until-started;i++){
      WallAt(i);
      Check(bounds.Contains(Bounds),"outside monitor "+a);
      Check(Math.Abs(prev.X-Left)<=Width&&Math.Abs(prev.Y-Top)<=Height,"jump in path");
      prev=Location;
      if(Top<Floor()-30)climbed=true;
      if(Left==bounds.Left||Right==bounds.Right)touched=true;
      if(segment==Part.Across)Check(Top==bounds.Top,"top contact");
     }
     tick=until;FinishExcursion();
     Check(touched&&climbed&&Left==landing&&Bottom==bounds.Bottom,"end of route");
     if(a==Overhead)Check((start-Left)*side>0,"cross monitor");
    }
   }
   File.WriteAllText("motion-test.txt","PASS 976 rendered frames, 147 tumble poses, 15 contact sequences, 16 pets x 4 poses, 4 routes from both sides, screen bounds and floor recovery.");
  }catch(Exception e){File.WriteAllText("motion-test.txt",e.ToString());Environment.ExitCode=1;}
 }
}
