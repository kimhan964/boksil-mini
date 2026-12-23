using System;
using System.Drawing;
using System.Windows.Forms;

partial class Mini {
 const int MinZoom=50,MaxZoom=200,ZoomStep=5;
 const int DeviceDefault=100,PetDefault=70;
 int devicePercent=DeviceDefault,petPercent=PetDefault;
 static int DefaultZoom(bool desktop){return desktop?PetDefault:DeviceDefault;}
 bool pinned=true;
 // Movement uses the original scale units, where 2 corresponds to 100%.
 double scale {get{return petPercent/50.0;}}
 int Zoom(bool desktop){return desktop?petPercent:devicePercent;}
 static Size WindowSize(bool desktop,int percent){
  if(desktop)return new Size(184*percent/150,192*percent/150);
  return new Size((141*percent+50)/100,(150*percent+50)/100);
 }
 Size DisplaySize(){return WindowSize(outside,Zoom(outside));}
 static int ReadZoom(string text,bool desktop){
  int value;
  return int.TryParse(text,out value)&&value>=MinZoom&&value<=MaxZoom&&value%ZoomStep==0?value:DefaultZoom(desktop);
 }
 void ReadDisplay(string[] values){
  devicePercent=ReadZoom(values[1],false);petPercent=ReadZoom(values[2],true);pinned=values[3]!="off";
 }
 void SetPinned(bool value){
  TopMost=pinned=value;
  if(toy!=null)toy.TopMost=value;
  if(hub!=null&&!hub.IsDisposed)hub.TopMost=value;
  SaveBond();
 }
 void SetZoom(bool desktop,int percent,bool save=true){
  percent=Math.Max(MinZoom,Math.Min(MaxZoom,Round(percent/(double)ZoomStep)*ZoomStep));
  if(percent==Zoom(desktop))return;
  var old=WindowSize(desktop,Zoom(desktop));
  var size=WindowSize(desktop,percent);
  if(desktop)petPercent=percent;else devicePercent=percent;
  if(desktop==outside){
   // Finish movement planned against the previous window bounds before resizing.
   if(outside){
    if(edgeSide!=0||Tracking&&tick<until)Care(Idle);
    hop=-1;
   }
   int center=Left+Width/2,bottom=Bottom;
   ResizePet(new Point(center-size.Width/2,bottom-size.Height));
  }else if(!desktop){
   home.Offset(old.Width/2-size.Width/2,old.Height-size.Height);
  }
  if(save)SaveBond();
 }
 void AdjustZoom(int delta){
  SetZoom(outside,delta==0?DefaultZoom(outside):Zoom(outside)+delta);
  if(hub!=null&&hub.Visible)hub.SyncZoom();
  if(!testing)hint.Show((outside?"동물":"기기")+" 크기  "+Zoom(outside)+"%",this,Width/2,4,900);
 }
 bool HandleZoomKey(Keys key){
  switch(key){
   case Keys.Control|Keys.Add:case Keys.Control|Keys.Oemplus:case Keys.Control|Keys.Shift|Keys.Oemplus:AdjustZoom(ZoomStep);return true;
   case Keys.Control|Keys.Subtract:case Keys.Control|Keys.OemMinus:AdjustZoom(-ZoomStep);return true;
   case Keys.Control|Keys.D0:case Keys.Control|Keys.NumPad0:AdjustZoom(0);return true;
   default:return false;
  }
 }
}
