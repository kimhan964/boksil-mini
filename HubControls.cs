using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Mini {
 partial class Hub {
  static Color Rose=Color.FromArgb(255,199,191),Sky=Color.FromArgb(215,234,248),Butter=Color.FromArgb(255,230,163);
  static Color Edge=Color.FromArgb(206,165,138),Soft=Color.FromArgb(142,95,80);
  static Font Caption=new Font("Malgun Gothic",12,FontStyle.Bold,GraphicsUnit.Pixel);
  static Point[] Corners(int w,int h){
   return new[]{new Point(6,0),new Point(w-6,0),new Point(w-6,3),new Point(w-3,3),new Point(w-3,6),new Point(w,6),
    new Point(w,h-6),new Point(w-3,h-6),new Point(w-3,h-3),new Point(w-6,h-3),new Point(w-6,h),new Point(6,h),
    new Point(6,h-3),new Point(3,h-3),new Point(3,h-6),new Point(0,h-6),new Point(0,6),new Point(3,6),new Point(3,3),new Point(6,3)};
  }
  void RoundBox(Control c){
   using(var path=new GraphicsPath()){
    path.AddPolygon(Corners(c.Width,c.Height));
    var old=c.Region;c.Region=new Region(path);if(old!=null)old.Dispose();
   }
  }
  Button Btn(Control parent,string text,int x,int y,int w,int h,Action action,Color? tint=null){
   var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,h),Font=Caption,ForeColor=Ink,BackColor=tint??Color.White,
    FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,UseVisualStyleBackColor=false,UseMnemonic=false,Padding=new Padding(0,0,0,2)};
   b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Butter;b.FlatAppearance.MouseDownBackColor=Rose;
   b.Click+=(s,e)=>action();
   b.Paint+=(s,e)=>{
    using(var pen=new Pen(b.Focused?Ink:Edge,b.Focused?2:1))e.Graphics.DrawPolygon(pen,Corners(w-1,h-1));
    using(var line=new Pen(Color.FromArgb(50,139,71,56),2))e.Graphics.DrawLine(line,6,h-3,w-7,h-3);
   };
   parent.Controls.Add(b);RoundBox(b);return b;
  }
  void SmallIcon(Button b,string key,int size){
   var img=new Bitmap(size+(b.Text.Length>0&&b.Height<90?6:0),size);
   using(var g=Graphics.FromImage(img)){
    g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
    if(key.StartsWith("pose-")){
     int act=int.Parse(key.Substring(5));
     m.DrawAction(g,m.species,act,act==Stumble?.96:act==11?.63:.56,size/2,size-2,size-4,true);
    }else if(key=="device"){
     g.DrawImage(m.species==0?m.device:m.skin,0,0,size,size);
    }else if(key=="gear"){
     Tile(g,1,1,2,"....0000..../.00.0110.00./.0100110010./..01122110../000120021000/01120..02110/01120..02110/000120021000/..01122110../.0100110010./.00.0110.00./....0000....",brown,Color.LightSteelBlue,Color.White);
    }else if(key=="screen"){
     Tile(g,0,3,2,".0000000000000./011111111111110/010000000000010/010223333332010/010233333323010/010333333223010/010333332233010/010000000000010/011111111111110/.0000000000000./.....0110....../...00000000....",brown,Color.PeachPuff,Color.White,Color.SkyBlue);
    }else if(key=="edit"){
     Tile(g,0,0,2,"........00./.......0110/......02110/.....03220./....03320../...03320.../..03320..../.03320...../.0420....../.040......./.00........",brown,Color.LightCoral,Color.White,Color.Gold,Color.Bisque);
    }else if(key=="cursor"){
     Tile(g,11,8,2,"0........../00........./020......../0220......./02120....../021120...../0211120..../02111120.../021110000../0210210..../020.0210.../00..0210.../.....00....",brown,Color.PeachPuff,Color.White);
    }else if(key=="flip"){
     Tile(g,0,3,2,"...0......./..00......./.0000000000/00000000000/.0000000000/..00...00../...0...000./00000000000/00000000000/0000000000./.......00../.......0...",brown);
    }else if(key=="play"){
     Tile(g,3,3,2,"00......./0100...../011100.../01111100./011111110/01111100./011100.../0100...../00.......",brown,Color.LightCoral);
    }else if(key=="lock"){
     Tile(g,6,4,2,"..00000../.0222220./.02...20./.02...20./000000000/011111110/011101110/011101110/011111110/000000000",brown,Color.Wheat,Color.LightSteelBlue);
    }else{
     var art=m.IconArt(key);
     var box=FitProp(art,size/2,size,size,size);box.Y=(size-box.Height)/2;
     Stamp(g,art,box);
    }
   }
   b.Image=img;b.TextImageRelation=TextImageRelation.ImageBeforeText;
   b.Disposed+=(s,e)=>img.Dispose();
  }
  Button IconBtn(Control parent,string text,string key,int x,int y,int w,int h,Action action,Color? tint=null,int size=30){
   var b=Btn(parent,text,x,y,w,h,action,tint);SmallIcon(b,key,size);return b;
  }
  sealed class Meter:Control {
   int filled,goal;
   public void Set(int value,int target){
    goal=target;filled=target==0?0:Math.Min(value,target);
    AccessibleName=goal==0?"해금 완료":filled+" / "+goal;
    Invalidate();
   }
   public Meter(){DoubleBuffered=true;AccessibleRole=AccessibleRole.ProgressBar;}
   protected override void OnPaint(PaintEventArgs e){
    int w=Width-4,h=Height-4;
    e.Graphics.FillRectangle(Brushes.Bisque,2,2,w,h);
    int amount=goal==0?w:w*filled/goal;
    if(amount>0)e.Graphics.FillRectangle(amount==w?Brushes.MediumAquamarine:Brushes.LightCoral,2,2,amount,h);
    for(int i=1;i<10;i++)e.Graphics.FillRectangle(Brushes.Linen,2+w*i/10,2,2,h);
    using(var p=new Pen(Edge))e.Graphics.DrawRectangle(p,0,0,Width-1,Height-1);
   }
  }
  sealed class Slider:Control {
   public int Value;
   public Action<int,bool> Change;
   public Slider(){
    DoubleBuffered=true;Cursor=Cursors.Hand;TabStop=true;AccessibleRole=AccessibleRole.Slider;
   }
   int Pixel(int percent){return 12+(Width-24)*(percent-MinZoom)/(MaxZoom-MinZoom);}
   protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;int y=Height/2,x=Pixel(Value);
    using(var pen=new Pen(Edge))g.DrawRectangle(pen,10,y-4,Width-20,8);
    g.FillRectangle(Brushes.White,11,y-3,Width-21,7);
    g.FillRectangle(Brushes.LightCoral,11,y-3,x-10,7);
    for(int n=50;n<=200;n+=25)g.FillRectangle(Brushes.RosyBrown,Pixel(n)-1,y+6,2,n==100?5:2);
    Tile(g,x-10,y-11,2,"...0000.../.00111100./.01222210./0122222210/0122222210/0122002210/0122222210/0122222210/.01111110./.00111100./...0000...",brown,Color.LightCoral,Color.MistyRose);
    if(Focused)ControlPaint.DrawFocusRectangle(g,ClientRectangle);
   }
   public void DragTo(int x){Change(MinZoom+Round(Clamp01((x-12.0)/(Width-24))*(MaxZoom-MinZoom)/ZoomStep)*ZoomStep,false);}
   protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
   protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
   protected override void OnMouseDown(MouseEventArgs e){
    if(e.Button==MouseButtons.Left){Focus();Capture=true;DragTo(e.X);}
   }
   protected override void OnMouseMove(MouseEventArgs e){if(Capture&&e.Button==MouseButtons.Left)DragTo(e.X);}
   protected override void OnMouseUp(MouseEventArgs e){Capture=false;}
   protected override void OnMouseCaptureChanged(EventArgs e){
    base.OnMouseCaptureChanged(e);if(!Capture&&Change!=null)Change(Value,true);
   }
   protected override bool IsInputKey(Keys k){return k==Keys.Left||k==Keys.Right||k==Keys.Home||k==Keys.End||base.IsInputKey(k);}
   protected override void OnKeyDown(KeyEventArgs e){
    if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right)Change(Value+(e.KeyCode==Keys.Left?-ZoomStep:ZoomStep),true);
    if(e.KeyCode==Keys.Home||e.KeyCode==Keys.End)Change(e.KeyCode==Keys.Home?MinZoom:MaxZoom,true);
   }
  }
  void ZoomRow(bool desktop,int y){
   string name=desktop?"동물 크기":"기기 크기";
   var label=Txt(body,name,7,y,89,40,Strong);
   var minus=Btn(body,"−",93,y+2,39,36,()=>ChangeSize(desktop,-ZoomStep),Pale);
   var plus=Btn(body,"+",398,y+2,39,36,()=>ChangeSize(desktop,ZoomStep),Pale);
   minus.Font=plus.Font=Strong;minus.AccessibleName=name+" 줄이기";plus.AccessibleName=name+" 키우기";
   var slider=new Slider{Bounds=new Rectangle(138,y,254,40),AccessibleName=name,Name=desktop?"petSize":"deviceSize",BackColor=Paper};
   body.Controls.Add(slider);
   var value=Txt(body,"",442,y,65,40,Strong);value.TextAlign=ContentAlignment.MiddleCenter;
   var reset=Btn(body,"기본값",513,y+2,67,36,()=>slider.Change(DefaultZoom(desktop),true),Butter);
   reset.AccessibleName=name+" 기본값";
   slider.Change=(percent,save)=>{
    m.SetZoom(desktop,percent,false);
    slider.Value=m.Zoom(desktop);slider.Invalidate();value.Text=slider.Value+"%";
    minus.Enabled=slider.Value>MinZoom;plus.Enabled=slider.Value<MaxZoom;
    label.AccessibleDescription=WindowSize(desktop,slider.Value).ToString();
    if(save)m.SaveBond();
   };
   slider.Change(m.Zoom(desktop),false);
  }
  void ChangeSize(bool desktop,int delta){
   var slider=(Slider)body.Controls[desktop?"petSize":"deviceSize"];
   slider.Change(m.Zoom(desktop)+delta,true);
  }
  public void SyncZoom(){
   if(body==null||body.IsDisposed)return;
   var slider=body.Controls[m.outside?"petSize":"deviceSize"] as Slider;
   if(slider!=null)slider.Change(m.Zoom(m.outside),false);
  }
  protected override bool ProcessCmdKey(ref Message msg,Keys key){
   if(m.HandleZoomKey(key))return true;
   return base.ProcessCmdKey(ref msg,key);
  }
  public void CheckZoomControls(){
   Page(0);
   var slider=(Slider)body.Controls["deviceSize"];
   body.Controls.OfType<Button>().Single(b=>b.Text=="+").PerformClick();
   m.Check(slider.Value==105&&m.ClientSize==new Size(148,158),"home +");
   body.Controls.OfType<Button>().Single(b=>b.Text=="기본값").PerformClick();
   m.Check(slider.Value==100&&m.ClientSize==new Size(141,150),"reset");
   Page(6);
   var house=(Slider)body.Controls["deviceSize"];var pet=(Slider)body.Controls["petSize"];
   m.Check(pet.Value==70&&house.Value==100,"separate default zoom");
   house.DragTo(0);m.Check(house.Value==MinZoom,"slider min");
   house.DragTo(house.Width);m.Check(house.Value==MaxZoom,"slider max");
   house.DragTo(house.Width/2);pet.Change(75,true);
   m.Check(m.ClientSize==WindowSize(false,125),"resize while in room");
   m.Toggle();m.Check(m.ClientSize==new Size(92,96),"desktop custom size");
   m.Care(Climb);pet.Change(200,true);
   m.Check(m.edgeSide==0&&m.Area().Contains(m.Bounds)&&m.Bottom==m.Area().Bottom,"resize on wall");
   m.HandleZoomKey(Keys.Control|Keys.D0);
   m.Check(m.petPercent==70&&m.ClientSize==new Size(85,89),"desktop reset shortcut");
   using(var sprite=m.DisplayFrame())m.Check(sprite.Size==m.ClientSize,"desktop default render");
   m.Toggle();m.Check(m.ClientSize==WindowSize(false,125),"saved room size");
   m.HandleZoomKey(Keys.Control|Keys.Oemplus);m.Check(m.devicePercent==130,"zoom shortcut");
   m.HandleZoomKey(Keys.Control|Keys.D0);m.Check(m.devicePercent==100,"reset shortcut");
   pet.Change(120,true);
   body.Controls.OfType<Button>().Single(b=>b.AccessibleName=="동물 크기 기본값").PerformClick();
   m.Check(pet.Value==70&&m.devicePercent==100,"desktop reset button");
  }
  void Options(){
   body=PageBody(138);
   Txt(body,"크기 설정",6,0,220,36,Big);
   Txt(body,"50%에서 200%까지 조절할 수 있어요.",263,1,316,34).TextAlign=ContentAlignment.MiddleRight;
   ZoomRow(false,48);ZoomRow(true,102);
   Txt(body,"게임 창 위에서 Ctrl + 마우스 휠로 조절하고 Ctrl + 0으로 기본 크기로 돌아가요.",7,148,572,32).ForeColor=Soft;
   Txt(body,"환경 설정",6,197,280,35,Big);
   IconBtn(body,m.pinned?"항상 위에  ·  켜짐":"항상 위에  ·  꺼짐","screen",4,243,283,53,()=>{m.SetPinned(!m.pinned);Go(6);},m.pinned?Mint:Pale);
   IconBtn(body,m.autoPlay?"무작위 행동  ·  켜짐":"무작위 행동  ·  꺼짐","alarm_clock",295,243,285,53,()=>{m.autoPlay=!m.autoPlay;m.SaveBond();Go(6);},m.autoPlay?Mint:Pale);
   Txt(body,"게임 창 단축키",6,313,280,35,Big);
   Txt(body,"Tab   기기 안팎 전환       B   행동 도감       Space   쓰다듬기       Esc   종료",7,352,573,36);
   IconBtn(body,"빠른 메뉴","toy-basket",4,409,283,48,()=>{Hide();m.quickMenu=true;try{m.ContextMenuStrip.Show(Cursor.Position);}finally{m.quickMenu=false;}},Pale);
   IconBtn(body,"게임 종료","daybed",295,409,285,48,()=>{Hide();m.Close();},Rose);
  }
 }
}
