using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Windows.Automation;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;
using System.Text;
using System.Net;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using Forms=System.Windows.Forms;
using Shape=System.Windows.Shapes;

class Bloom {
 [StructLayout(LayoutKind.Sequential)] struct Box {public int L,T,R,B;}
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Box r);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetClipboardSequenceNumber();
 [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int index);
 [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h,int index,int value);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 static readonly string[] Names={"英语","日语","韩语","法语","西班牙语","德语"};
 static readonly string[] Codes={"en","ja","ko","fr","es","de"};
 int language;
 IntPtr head,target;
 int parent;
 EventWaitHandle stop;
 bool active;
 Window flower,card;
 DispatcherTimer timer=new DispatcherTimer();
 double scale=1;
 bool oneTap,verified;
 bool busy,auto=true,selection,manual;
 AutomationElement editor;
 string source="",translation="",mode="";
 int generation,ticks;
 Rect anchor;
 static Color C(string s){return (Color)ColorConverter.ConvertFromString(s);}
 static Brush Ink(string s){return new SolidColorBrush(C(s));}
 static Window Overlay(){
  var w=new Window{WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,
   ShowInTaskbar=false,Topmost=true,ShowActivated=false,ResizeMode=ResizeMode.NoResize,Focusable=false,
   SizeToContent=SizeToContent.WidthAndHeight,FontFamily=new FontFamily("Microsoft YaHei UI"),UseLayoutRounding=true};
  w.SourceInitialized+=(s,e)=>{
   var h=new WindowInteropHelper(w).Handle;
   SetWindowLong(h,-20,GetWindowLong(h,-20)|0x08000080);
  };
  return w;
 }
 static Shape.Ellipse Oval(double w,double h,Brush b,double x,double y,Canvas panel){
  var o=new Shape.Ellipse{Width=w,Height=h,Fill=b};Canvas.SetLeft(o,x);Canvas.SetTop(o,y);panel.Children.Add(o);return o;
 }

 static FrameworkElement Blossom(double size,bool pink=false){
  var p=new Canvas{Width=80,Height=80,Background=Brushes.Transparent,Cursor=Cursors.Hand};
  var form=Geometry.Parse("M40,15 C48,-2 75,7 66,30 C86,35 75,63 56,59 C54,81 22,77 23,58 C2,63 -2,31 17,29 C6,9 31,-3 40,15Z");
  var jam=new RadialGradientBrush{Center=new Point(.48,.46),GradientOrigin=new Point(.32,.2),RadiusX=.57,RadiusY=.58};
  jam.GradientStops.Add(new GradientStop(C(pink?"#fffde9f9":"#edc4fffb"),0));
  jam.GradientStops.Add(new GradientStop(C(pink?"#e1ffc7e5":"#ce34ffef"),.43));
  jam.GradientStops.Add(new GradientStop(C(pink?"#efff98c9":"#d711e8f9"),.71));
  jam.GradientStops.Add(new GradientStop(C(pink?"#fce461a4":"#f40083d9"),.9));
  jam.GradientStops.Add(new GradientStop(C(pink?"#ffffc1f3":"#ca8cffff"),1));
  var rim=new LinearGradientBrush(C("#fcffff"),C(pink?"#e95b9e":"#00bacc"),42);
  rim.GradientStops.Add(new GradientStop(C(pink?"#ff9bd4":"#08f9ff"),.32));
  rim.GradientStops.Add(new GradientStop(C(pink?"#ffe3fa":"#dcffff"),.83));
  var outer=new Shape.Path{Data=form,Fill=jam,Stroke=rim,StrokeThickness=2.3};
  outer.Effect=new DropShadowEffect{BlurRadius=6,ShadowDepth=1,Color=C(pink?"#ff87c2":"#04e3ff"),Opacity=.55};
  p.Children.Add(outer);
  for(int i=0;i<5;i++){
   double a=(i*72-125)*Math.PI/180;
   double x=39+19*Math.Cos(a),y=39+19*Math.Sin(a);
   var gloss=new RadialGradientBrush(C(pink?"#92ffccf4":"#8224ffdf"),C("#006adfff"));
   gloss.GradientStops.Add(new GradientStop(C(pink?"#54cf568d":"#4a007bcc"),.87));
   Oval(31,31,gloss,x-15.5,y-15.5,p);
   var glint=Oval(15,4.4,new LinearGradientBrush(C("#ffffffff"),C("#60ffffff"),20),x-12,y-10,p);
   glint.RenderTransform=new RotateTransform(-36,7,2);
   Oval(3,3,Ink("#caffffff"),x+4,y-11,p);
  }
  if(!pink){
  var eye=new RadialGradientBrush(C("#2939ff"),C("#000699")){GradientOrigin=new Point(.28,.17)};
  var core=Oval(24,18,eye,27,30,p);core.RenderTransform=new RotateTransform(-12,12,9);
  core.Stroke=Ink("#80fffb");core.StrokeThickness=1.8;
  Oval(8,3,Ink("#eeffffff"),31,35,p).RenderTransform=new RotateTransform(-30);
  }
  var icon=new Viewbox{Child=p,Width=size,Height=size,Cursor=Cursors.Hand,RenderTransformOrigin=new Point(.5,.5)};
  var hit=new Grid{Width=32,Height=32,Background=Brushes.Transparent,Cursor=Cursors.Hand};
  hit.Children.Add(icon);
  hit.PreviewMouseDown+=(a,e)=>Bounce(icon);
  return hit;
 }
 static void Bounce(FrameworkElement el){
  var tr=new ScaleTransform();el.RenderTransform=tr;
  var pulse=new DoubleAnimationUsingKeyFrames();
  double[] values={1,.74,1.16,.95,1.025,1};
  int[] times={0,72,180,268,345,424};
  for(int i=0;i<values.Length;i++)pulse.KeyFrames.Add(new SplineDoubleKeyFrame(values[i],KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(times[i])),new KeySpline(.2,.05,.3,1)));
  tr.BeginAnimation(ScaleTransform.ScaleXProperty,pulse);
  tr.BeginAnimation(ScaleTransform.ScaleYProperty,pulse);
 }
 void Breathing(bool bounce=false){
  var tiny=Column(32);var petals=Blossom(26,true);
  var icon=(FrameworkElement)((Grid)petals).Children[0];
  var tr=new ScaleTransform();icon.RenderTransformOrigin=new Point(.5,.5);icon.RenderTransform=tr;
  var pulse=new DoubleAnimation(.82,1.08,TimeSpan.FromMilliseconds(780)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut}};
  tr.BeginAnimation(ScaleTransform.ScaleXProperty,pulse);
  tr.BeginAnimation(ScaleTransform.ScaleYProperty,pulse);
  icon.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(.58,1,TimeSpan.FromMilliseconds(780)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut}});
  tiny.Children.Add(petals);Show("wait",tiny);if(bounce){petals.RenderTransformOrigin=new Point(.5,.5);Bounce(petals);}
 }
 static Border Glass(UIElement content,bool accent=false){
  var bg=new LinearGradientBrush{StartPoint=new Point(0,0),EndPoint=new Point(1,.85)};
  bg.GradientStops.Add(new GradientStop(C(accent?"#b09ab9dd":"#9f8995c3"),0));
  bg.GradientStops.Add(new GradientStop(C("#96526391"),.45));
  bg.GradientStops.Add(new GradientStop(C("#976e5790"),1));
  bg.GradientStops.Add(new GradientStop(C("#85a6b6db"),.12));
  var b=new Border{Child=content,Background=bg,BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(17),
   BorderBrush=new LinearGradientBrush(C(accent?"#99ffdf":"#bce5faff"),C("#609b8cc2"),64),
   Margin=new Thickness(3,2,3,3),Padding=new Thickness(13,8,13,9)};
  return b;
 }
 static TextBlock Text(string s,string color="#fffaff",double size=13){
  return new TextBlock{Effect=new DropShadowEffect{BlurRadius=3,ShadowDepth=.7,Color=C("#181338"),Opacity=.85},Text=s,TextWrapping=TextWrapping.Wrap,Foreground=Ink(color),FontSize=size,VerticalAlignment=VerticalAlignment.Center};
 }
 static Border ActionRow(string s,Action fn,bool accent=false){
  var t=Text(s,"#ffffff"); t.FontWeight=FontWeights.SemiBold;t.HorizontalAlignment=HorizontalAlignment.Center;
  var b=Glass(t,accent);b.Cursor=Cursors.Hand;
  b.MouseEnter+=(a,e)=>b.BorderBrush=Ink("#92ffe6");
  var normal=b.BorderBrush;b.MouseLeave+=(a,e)=>b.BorderBrush=normal;
  b.MouseLeftButtonUp+=(a,e)=>{e.Handled=true;fn();};
  return b;
 }
 static StackPanel Column(double width){return new StackPanel{Width=width};}
 void Pin(Window w,double x,double y){
  var area=Forms.Screen.FromPoint(new System.Drawing.Point((int)(x*scale),(int)(y*scale))).WorkingArea;
  w.Left=Math.Max(area.Left/scale,Math.Min(x,area.Right/scale-w.ActualWidth));
  w.Top=Math.Max(area.Top/scale,Math.Min(y,area.Bottom/scale-w.ActualHeight));
 }
 void Show(string state,StackPanel content,bool nearHead=false){
  mode=state;card.Content=content;
  if(!card.IsVisible){card.Left=flower.Left;card.Top=flower.Top;card.Show();}
  card.UpdateLayout();
  if(nearHead||anchor.IsEmpty||anchor.Width<1||anchor.Height>450*scale){
   var area=Forms.Screen.FromPoint(new System.Drawing.Point((int)(flower.Left*scale),(int)(flower.Top*scale))).WorkingArea;
   Pin(card,flower.Left+38+card.ActualWidth<area.Right/scale?flower.Left+34:flower.Left-card.ActualWidth-2,flower.Top+15-card.ActualHeight/2);
  }else{
   double y=anchor.Top/scale-card.ActualHeight-5;
   var area=Forms.Screen.FromPoint(new System.Drawing.Point((int)anchor.Left,(int)anchor.Top)).WorkingArea;
   if(y<area.Top/scale)y=anchor.Bottom/scale+5;
   Pin(card,anchor.Right/scale-card.ActualWidth,y);
  }
 }
 void Clear(){
  StopWheel();
  generation++;manual=false;source=translation="";editor=null;mode="";card.Hide();
 }

 int offset;


 IntPtr panel;
 void PositionWheel(){
  Box b,pl;
  if(!GetWindowRect(head,out b))return;
  var area=Forms.Screen.FromPoint(new System.Drawing.Point((b.L+b.R)/2,(b.T+b.B)/2)).WorkingArea;
  double w=card.ActualWidth,h=card.ActualHeight,y=(b.T+b.B)/2.0/scale-h/2;
  bool right=b.R/scale+w<area.Right/scale;
  if(panel!=IntPtr.Zero&&IsWindowVisible(panel)&&GetWindowRect(panel,out pl)){
   right=(pl.L+pl.R)<(b.L+b.R);
   if((right&&b.R/scale+w>area.Right/scale)||(!right&&b.L/scale-w<area.Left/scale)){
    y=b.B/scale+4;
    if(y+h>area.Bottom/scale)y=b.T/scale-h-4;
    Pin(card,(b.L+b.R)/2.0/scale-w/2,y);return;
   }
  }
  Pin(card,right?b.R/scale:b.L/scale-w,y);
 }
 static LinearGradientBrush Gradient(string a,string b,string c,double mid,Point start,Point end){
  var brush=new LinearGradientBrush(C(a),C(c),0){StartPoint=start,EndPoint=end};
  brush.GradientStops.Add(new GradientStop(C(b),mid));return brush;
 }

 // Keep the six rows alive. The wrap happens only beyond the visible arc.
 Canvas belt;
 readonly Border[] rows=new Border[Names.Length];
 readonly ScaleTransform[] zoom=new ScaleTransform[Names.Length];
 readonly TranslateTransform[] slide=new TranslateTransform[Names.Length];
 double position,goal;
 readonly Stopwatch clock=Stopwatch.StartNew();
 double previous;
 bool animating;
 void StopWheel(){
  if(animating)CompositionTarget.Rendering-=Frame;
  animating=false;offset=0;
 }
 void Animate(){
  if(animating||mode!="wheel")return;
  previous=clock.Elapsed.TotalSeconds;animating=true;CompositionTarget.Rendering+=Frame;
 }
 void Frame(object sender,EventArgs args){
  if(mode!="wheel"){StopWheel();return;}
  double now=clock.Elapsed.TotalSeconds;
  double dt=Math.Min(.06,now-previous);previous=now;
  if(dt<=0)return;
  if(!LayoutWheel(dt))StopWheel();
 }
 bool LayoutWheel(double dt){
  double distance=goal-position;
  // Exponential damping retains in-flight positions on rapid reversals.
  position+=Math.Sign(distance)*Math.Min(Math.Abs(distance)*(1-Math.Exp(-17*dt)),17*dt);
  if(Math.Abs(goal-position)<.002)position=goal;
  bool changing=position!=goal;
  double n=Names.Length;
  for(int k=0;k<rows.Length;k++){
   double d=k-position;d-=n*Math.Floor((d+n/2)/n);
   double a=Math.Abs(d);
   var row=rows[k];
   slide[k].Y=31*d;
   double opacity=Math.Max(0,Math.Min(1,(2.5-a)*2));
   row.Opacity=opacity*opacity*(3-2*opacity);
   row.IsHitTestVisible=opacity>.25;
   double size=.70+.30*Math.Pow(.46,a*a);
   if(row.IsMouseOver&&Math.Abs(goal-position)<.08)size=1.05;
   var z=zoom[k];
   double value=dt==0?size:z.ScaleX+(size-z.ScaleX)*(1-Math.Exp(-23*dt));
   if(Math.Abs(value-size)<.002)value=size;else changing=true;
   z.ScaleX=z.ScaleY=value;
  }
  return changing;
 }
 void MakeWheel(){
  belt=new Canvas{Width=134,Height=155,ClipToBounds=true,Background=Brushes.Transparent};
  for(int i=0;i<Names.Length;i++){
   int k=i;
   var group=new TransformGroup();
   group.Children.Add(zoom[k]=new ScaleTransform());
   group.Children.Add(slide[k]=new TranslateTransform());
   var row=rows[k]=new Border{Width=116,Height=28,CornerRadius=new CornerRadius(10),RenderTransform=group,RenderTransformOrigin=new Point(.5,.5),Cursor=Cursors.Hand};
   row.Background=Gradient("#C848477B","#C3171E47","#B034225B",.55,new Point(.15,0),new Point(.9,1));
   var content=new Grid();
   content.Children.Add(new Border{CornerRadius=new CornerRadius(10),Background=Gradient("#30FFFFFF","#01FFFFFF","#12A2CFFF",.46,new Point(),new Point(0,1))});
   var t=Text(Names[k],"#ffffff",13);t.FontWeight=FontWeights.SemiBold;t.HorizontalAlignment=HorizontalAlignment.Center;
   content.Children.Add(t);row.Child=content;
   row.MouseEnter+=(a,e)=>Animate();
   row.MouseLeave+=(a,e)=>Animate();
   row.MouseLeftButtonUp+=(a,e)=>{e.Handled=true;language=k;Clear();};
   Canvas.SetTop(row,63.5);Canvas.SetLeft(row,9);belt.Children.Add(row);
  }
 }
 void Wheel(int movement){
  if(busy)return;
  if(mode!="wheel"){
   StopWheel();position=goal=language;
   MakeWheel();LayoutWheel(0);
   var stack=Column(134);stack.Children.Add(belt);
   Show("wheel",stack,true);PositionWheel();
  }
  goal+=movement;
  language=((int)goal%Names.Length+Names.Length)%Names.Length;
  if(movement!=0)Animate();
 }
 void Roll(object sender,MouseWheelEventArgs e){
  if(busy||sender==card&&mode!="wheel")return;
  e.Handled=true;
  if(mode!="wheel"){Clear();Wheel(0);}
  offset+=e.Delta;
  int steps=offset/120;offset%=120;
  if(steps!=0)Wheel(-steps);
 }
 void Error(string msg){
  Clear();var p=Column(245);p.Children.Add(ActionRow(msg+"  ×",Clear));Show("error",p,true);
 }
 static bool Supported(AutomationElement el,bool selected){
  if(el==null||el.Current.IsPassword||!el.Current.IsEnabled||!el.Current.HasKeyboardFocus)return false;
  var type=el.Current.ControlType;
  string proc=Process.GetProcessById(el.Current.ProcessId).ProcessName.ToLowerInvariant();
  if(proc.Contains("terminal")||proc=="cmd"||proc=="powershell"||proc=="pwsh"||proc=="conhost"||proc=="bloom"||proc=="windowsterminal")return false;
  object v;
  if(el.TryGetCurrentPattern(ValuePattern.Pattern,out v)&&((ValuePattern)v).Current.IsReadOnly)return false;
  if(type==ControlType.Edit)return true;
  var prop=AutomationProperty.LookupById(30101); string aria=prop==null?"":(el.GetCurrentPropertyValue(prop,true) as string)??"";
  if(aria=="textbox"||aria=="searchbox"||aria=="combobox")return true;
  if(type==ControlType.Document||type==ControlType.Custom||type==ControlType.Pane||type==ControlType.ComboBox){
   if(selected)return true;
   if(el.TryGetCurrentPattern(TextPattern.Pattern,out v)){
    var ranges=((TextPattern)v).GetSelection();
    if(ranges.Length>0&&object.Equals(ranges[0].GetAttributeValue(TextPattern.IsReadOnlyAttribute),false))return true;
   }
  }
  return false;
 }
 void Check(){
  var x=AutomationElement.FocusedElement;
  if(target!=GetForegroundWindow()||!Supported(x,selection)||!Automation.Compare(editor,x))throw new UserError("输入框已变，已取消");
  if(Forms.Control.ModifierKeys!=Forms.Keys.None)throw new UserError("请松开快捷键");
 }
 void Follow(){
  if(!auto||busy||card.IsMouseOver||flower.IsMouseOver||(mode!=""&&mode!="quick"))return;
  try{
   var el=AutomationElement.FocusedElement;
   if(Supported(el,false)){
    var b=el.Current.BoundingRectangle;
    if(!b.IsEmpty&&b.Width>35&&b.Height>8&&b.Height<450*scale){
     if(mode=="quick" && anchor==b)return;anchor=b;

     var p=Column(32);
     var button=Blossom(26,true);
     button.MouseLeftButtonUp+=(a,e)=>{e.Handled=true;Begin(false);};
     p.Children.Add(button);
     Show("quick",p);return;
    }
   }
  }catch{}
  if(mode=="quick")Clear();
 }
 static ScrollViewer Line(string text,bool translated,Action clicked,string hint){
  var label=Text(text,"#ffffff",translated?15:13);
  label.FontWeight=translated?FontWeights.SemiBold:FontWeights.Normal;
  var area=new Border{Child=label,Background=Brushes.Transparent,CornerRadius=new CornerRadius(9),Padding=new Thickness(6,7,6,7),Cursor=Cursors.Hand,ToolTip=hint};
  area.MouseEnter+=(a,e)=>area.Background=Ink("#22ffffff");
  area.MouseLeave+=(a,e)=>area.Background=Brushes.Transparent;
  bool pressed=false;
  area.MouseLeftButtonDown+=(a,e)=>{pressed=true;e.Handled=true;};
  area.MouseLeave+=(a,e)=>pressed=false;
  area.MouseLeftButtonUp+=(a,e)=>{if(pressed){pressed=false;e.Handled=true;clicked();}};
  return new ScrollViewer{MaxHeight=translated?157:110,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=area};
 }
 void Preview(){
  var p=Column(314);var body=Column(276);
  if(translation!=""){
   body.Children.Add(Line(source,false,Clear,"取消"));
   body.Children.Add(new Border{Height=1,Background=new LinearGradientBrush(C("#86ffffff"),C("#28ffffff"),0),Margin=new Thickness(5,1,5,1)});
   body.Children.Add(Line(translation,true,Continue,manual?"复制译文":"替换原文"));
   var pane=Glass(body,true);
   pane.Padding=new Thickness(10,4,10,5);
   pane.MouseRightButtonUp+=(a,e)=>Clear();
   p.Children.Add(pane);Show("preview",p);return;
  }
  body.Children.Add(new ScrollViewer{MaxHeight=105,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=Text(source,"#ffffff",14),Margin=new Thickness(0,5,0,6)});
  body.Children.Add(Text("将上方文字提交给 MyMemory，请勿输入敏感信息。","#ffffff",11));
  p.Children.Add(Glass(body,true));
  var actions=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};
  actions.Children.Add(ActionRow("取消",Clear));
  actions.Children.Add(ActionRow("在线翻译",Continue,true));
  p.Children.Add(actions);
  if(!oneTap&&!manual&&!selection&&verified&&translation=="")
   p.Children.Add(ActionRow("翻译并开启本次一键翻译",()=>{oneTap=true;Continue();},true));
  Show("preview",p);
 }
 void Wait(string text){
  var p=Column(208);p.Children.Add(Glass(Text(text,"#96ffe1")));Show("wait",p);
 }
 async void Begin(bool selected){
  if(busy)return;Clear();busy=true;
  try{
   selection=selected;target=GetForegroundWindow();editor=AutomationElement.FocusedElement;
   if(!Supported(editor,selected))throw new UserError("请先点入可编辑的文字框");
   anchor=editor.Current.BoundingRectangle;
   Breathing(true);source=await Read();
   if(String.IsNullOrWhiteSpace(source)||Encoding.UTF8.GetByteCount(source)>500)throw new UserError("请选取 1–500 字节的文字");
   Check();
   if(oneTap&&!selected&&verified){busy=false;Continue();return;}
   Preview();
  }catch(Exception ex){Error(ex is UserError?ex.Message:"无法读取，请选中文字后重试");}
  finally{busy=false;}
 }
 async void Continue(){
  if(busy)return;busy=true;int g=generation;
  try{
   if(!manual)Check();
   if(translation==""){
    if(mode!="wait")Breathing();
    string original=source,code=Codes[language];
    string res=await Task.Run(()=>Translate(original,code));
    if(g!=generation)return;if(!manual)Check();translation=res;Preview();
   }else{
    if(manual){Forms.Clipboard.SetText(translation);Error("已复制译文，可手动粘贴");return;}Breathing();string now=await Read();
    if(g!=generation)return;
    if(source!=now)throw new UserError("原文已变化，未替换");
    Check();await Paste();Clear();
   }
  }catch(Exception ex){if(g==generation)Error(ex is UserError?ex.Message:"请检查网络或输入框后重试");}
  finally{busy=false;}
 }
 static string Previous(){
  if(Forms.Clipboard.ContainsText())return Forms.Clipboard.GetText();
  var data=Forms.Clipboard.GetDataObject();
  if(data!=null&&data.GetFormats().Length>0)throw new UserError("剪贴板含非文本，请先复制文字");
  return null;
 }
 static void Restore(uint seq,string old){
  if(GetClipboardSequenceNumber()!=seq)return;
  if(string.IsNullOrEmpty(old))Forms.Clipboard.Clear();else Forms.Clipboard.SetDataObject(old,true,5,35);
 }
 async Task<string> Read(){
  string old=Previous();uint start=GetClipboardSequenceNumber();int g=generation;
  Check();
  if(!selection){Forms.SendKeys.SendWait("^a");await Task.Delay(85);Check();}
  if(start!=GetClipboardSequenceNumber()||g!=generation)throw new UserError("请重新选择");
  Forms.SendKeys.SendWait("^c");
  for(int i=0;i<25&&GetClipboardSequenceNumber()==start;i++)await Task.Delay(20);
  uint seq=GetClipboardSequenceNumber();
  if(seq==start)throw new UserError("未复制到文字，请手动选中");
  try{
   Check();string s=Forms.Clipboard.GetText();object pattern;
   verified=false;
   if(!selection&&editor.TryGetCurrentPattern(ValuePattern.Pattern,out pattern)){
    var full=((ValuePattern)pattern).Current.Value;
    verified=!string.IsNullOrEmpty(full)&&full.Replace("\r","")==s.Replace("\r","");
    if(!string.IsNullOrEmpty(full)&&full.Replace("\r","")!=s.Replace("\r",""))throw new UserError("内容不匹配，请手动选中");
   }
   if(!verified&&!selection&&editor.TryGetCurrentPattern(TextPattern.Pattern,out pattern)){
    var content=((TextPattern)pattern).DocumentRange.GetText(505);
    verified=!string.IsNullOrEmpty(content)&&content.Replace("\r","").TrimEnd('\n')==s.Replace("\r","").TrimEnd('\n');
   }
   return s;
  }finally{Restore(seq,old);}
 }
 async Task Paste(){
  string old=Previous();Check();Forms.Clipboard.SetText(translation);uint seq=GetClipboardSequenceNumber();
  try{Check();Forms.SendKeys.SendWait("^v");await Task.Delay(500);}
  finally{Restore(seq,old);}
 }
 class UserError:Exception{public UserError(string s):base(s){}}
 static string Translate(string text,string lang,bool reverse=false){
  var r=(HttpWebRequest)WebRequest.Create("https://api.mymemory.translated.net/get?langpair="+(reverse?lang+"%7Czh-CN":"zh-CN%7C"+lang)+"&q="+Uri.EscapeDataString(text));
  r.Timeout=10000;r.ReadWriteTimeout=10000;r.AllowAutoRedirect=false;
  using(var h=r.GetResponse())using(var sr=new System.IO.StreamReader(h.GetResponseStream(),Encoding.UTF8)){
   var j=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(sr.ReadToEnd());
   if(Convert.ToInt32(j["responseStatus"])!=200)throw new UserError("翻译服务暂不可用");
   string s=WebUtility.HtmlDecode((string)((Dictionary<string,object>)j["responseData"])["translatedText"]);
   if(string.IsNullOrWhiteSpace(s))throw new UserError("没有译文");return s;
  }
 }


 bool held,moving,pinned,watching;
 System.Drawing.Point down,start;
 IntPtr origin,allowed;
 static bool Dock(int x,int y,Box b,bool was){
  if(x<b.L+(b.R-b.L)*.32||x>b.R+10||y<b.T-10||y>b.B+10)return was;
  return y<(b.T+b.B)/2;
 }
 void WatchSelection(){
  var pos=Forms.Cursor.Position;
  bool pressed=(Forms.Control.MouseButtons&Forms.MouseButtons.Left)!=0;
  if(pressed&&!watching){
   if(held||flower.IsMouseOver||card.IsMouseOver||busy)return;
   Clear();
   watching=true;start=pos;origin=GetForegroundWindow();
  }else if(!pressed&&watching){
   watching=false;
   if(held||card.IsMouseOver||flower.IsMouseOver||busy||origin!=GetForegroundWindow())return;
   if(Math.Abs(pos.X-start.X)+Math.Abs(pos.Y-start.Y)>5*scale)Inspect(pos,origin);
  }
 }
 static string Selected(System.Drawing.Point pos,IntPtr window){
  uint pid;GetWindowThreadProcessId(window,out pid);
  var focus=AutomationElement.FocusedElement;
  if(focus!=null&&focus.Current.IsPassword)return null;
  var el=AutomationElement.FromPoint(new Point(pos.X,pos.Y));
  for(int attempt=0;attempt<2;attempt++){if(attempt==1)el=focus;
  for(int n=0;n<12&&el!=null;n++){
   if(el.Current.IsPassword)return null;if(el.Current.ProcessId!=pid)break;
   object raw;
   if(el.TryGetCurrentPattern(TextPattern.Pattern,out raw)){
    var ranges=((TextPattern)raw).GetSelection();
    if(ranges.Length>0){
     var range=ranges[0];
     var rects=range.GetBoundingRectangles();if(attempt==1&&rects.Length>0&&!Array.Exists(rects,r=>pos.X>=r.Left-36&&pos.X<=r.Right+36&&pos.Y>=r.Top-30&&pos.Y<=r.Bottom+30))return null;
     string text=range.GetText(2001);
     if(!String.IsNullOrWhiteSpace(text)){
      if(text.Length>2000)return "";
      return text.Trim();
     }
    }
   }
   el=TreeWalker.RawViewWalker.GetParent(el);
   }
  }
  return null;
 }
 async void Inspect(System.Drawing.Point pos,IntPtr window){
  int g=++generation;
  await Task.Delay(105);
  if(g!=generation||!pinned||window!=GetForegroundWindow())return;
  string t;
  try{t=await Task.Run(()=>Selected(pos,window));}catch{return;}
  if(t==null||g!=generation||!pinned||window!=GetForegroundWindow())return;
  target=window;anchor=new Rect(pos.X-48,pos.Y,96,20);
  if(t==""){Error("请选取 2000 字以内的段落");return;}
  if(allowed==window){ReadChinese(t);return;}
  var ask=Column(282);ask.Children.Add(Glass(new ScrollViewer{MaxHeight=85,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=Text(t)}));
  ask.Children.Add(Glass(Text("划词翻译 · "+Names[language]+" → 中文"+"\n选中的文字将发送到 MyMemory。请勿选择敏感内容。","#ffffff",12)));
  ask.Children.Add(ActionRow("只翻译这一次",()=>ReadChinese(t),true));
  ask.Children.Add(ActionRow("在当前窗口自动翻译划词",()=>{allowed=window;ReadChinese(t);}));
  ask.Children.Add(ActionRow("取消",Clear));
  Show("ask",ask);
 }
 static IEnumerable<string> Chunks(string s){
  var buf=new StringBuilder();int len=0;
  foreach(var word in System.Text.RegularExpressions.Regex.Split(s,@"(?<=[。！？.!?\s])")){
   int bytes=Encoding.UTF8.GetByteCount(word);
   if(len+bytes>500&&len>0){yield return buf.ToString();buf.Clear();len=0;}
   for(int i=0;i<word.Length;i++){
    int size=char.IsSurrogatePair(word,i)?2:1;
    int count=Encoding.UTF8.GetByteCount(word.Substring(i,size));
    if(len+count>500){yield return buf.ToString();buf.Clear();len=0;}
    buf.Append(word,i,size);len+=count;i+=size-1;
   }
  }
  if(len>0)yield return buf.ToString();
 }
 async void ReadChinese(string t){
  if(busy||!pinned||target!=GetForegroundWindow()){Clear();return;}
  int g=++generation;busy=true;Breathing();
  string lang=Codes[language];
  try{
   var result=new StringBuilder();
   foreach(var chunk in Chunks(t)){
    if(g!=generation||!pinned||target!=GetForegroundWindow())return;
    if(String.IsNullOrWhiteSpace(chunk)){result.Append(chunk);continue;}
    result.Append(await Task.Run(()=>Translate(chunk,lang,true)));
   }
   if(g!=generation||!pinned||target!=GetForegroundWindow())return;
   var box=Column(310);
   box.Children.Add(Glass(Line(result.ToString(),true,Clear,"关闭译文"),true));
   box.MouseRightButtonUp+=(a,e)=>Clear();Show("chinese",box);
  }catch{if(g==generation)Error("暂时无法翻译，请重试");}
  finally{busy=false;if(g==generation&&mode=="wait")Clear();}
 }

 [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h,uint cmd);
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
 void KeepFlowerVisible(){
  // Only repair ordering when Orbit actually overtakes its accessory. Never activate it.
  IntPtr h=new WindowInteropHelper(flower).Handle;
  IntPtr above=GetWindow(h,3);
  for(int i=0;i<80&&above!=IntPtr.Zero;i++,above=GetWindow(above,3)){
   if(above==head||above==panel){
    SetWindowPos(h,new IntPtr(-1),0,0,0,0,0x0013);
    return;
   }
  }
 }
 void Tick(){
  uint pid;Box b;
  if(GetWindowThreadProcessId(head,out pid)==0||pid!=parent||!GetWindowRect(head,out b)){
   Application.Current.Shutdown();return;
  }
  if(!stop.WaitOne(0)){
   pinned=watching=false;allowed=IntPtr.Zero;oneTap=false;
   active=false;
   if(flower.IsVisible){Clear();flower.Hide();}
   return;
  }
  if(!IsWindowVisible(head)){allowed=IntPtr.Zero;watching=false;
   if(flower.IsVisible){Clear();flower.Hide();}return;
  }
  if(!flower.IsVisible)flower.Show();
  if(!moving)Pin(flower,(b.L+(b.R-b.L)*(pinned?.647:.70))/scale-16,(b.T+(b.B-b.T)*(pinned?.275:.79))/scale-16);
  if(mode=="wheel")PositionWheel();
  if(ticks%3==0)KeepFlowerVisible();
  if(pinned&&!moving)WatchSelection();
  if(!active){active=true;Fall();}
  if(allowed!=IntPtr.Zero&&allowed!=GetForegroundWindow())allowed=IntPtr.Zero;
  if((mode=="ask"||mode=="chinese")&&target!=GetForegroundWindow())Clear();
  if(++ticks%8!=0)return;
  if(!manual&&(mode=="preview"||mode=="wait")&&target!=GetForegroundWindow())Clear();
  if(!pinned&&!moving)Follow();
 }
 void Init(){
  flower=Overlay();card=Overlay();
  var p=Blossom(24);flower.Content=p;
  flower.MouseRightButtonUp+=(s,e)=>{if(!busy)Clear();};
  flower.MouseLeftButtonDown+=(s,e)=>{
   if(busy&&!pinned)return;
   down=Forms.Cursor.Position;held=true;moving=false;flower.CaptureMouse();
  };
  flower.MouseMove+=(s,e)=>{
   if(!held)return;
   var pos=Forms.Cursor.Position;
   if(!moving&&Math.Abs(pos.X-down.X)+Math.Abs(pos.Y-down.Y)<5*scale)return;
   if(!moving){Clear();flower.BeginAnimation(Window.TopProperty,null);}
   moving=true;Pin(flower,pos.X/scale-16,pos.Y/scale-16);
  };
  flower.MouseLeftButtonUp+=(s,e)=>{
   if(!held)return;
   bool dragged=moving;held=moving=false;flower.ReleaseMouseCapture();
   if(dragged){
    Box b;var pos=Forms.Cursor.Position;
    if(GetWindowRect(head,out b)){
     bool next=Dock(pos.X,pos.Y,b,pinned);
     if(next!=pinned){allowed=IntPtr.Zero;pinned=next;watching=false;Clear();}
    }
    Bounce((FrameworkElement)flower.Content);return;
   }
   if(busy)return;bool close=mode=="wheel";Clear();offset=0;if(!close)Wheel(0);
  };
  flower.LostMouseCapture+=(s,e)=>{held=moving=false;};
  flower.MouseWheel+=Roll;card.MouseWheel+=Roll;
  flower.Left=-500;flower.Top=-500;flower.Show();
  scale=PresentationSource.FromVisual(flower).CompositionTarget.TransformToDevice.M11;
  if(head!=IntPtr.Zero){
   flower.Hide();
   timer.Interval=TimeSpan.FromMilliseconds(32);timer.Tick+=(s,e)=>Tick();timer.Start();
  }
 }
 void Fall(){
  var fall=new DoubleAnimationUsingKeyFrames();
  double[] ys={-49,5,-5,1,0};int[] ms={0,285,418,520,615};
  for(int i=0;i<ms.Length;i++)fall.KeyFrames.Add(new SplineDoubleKeyFrame(ys[i],KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(ms[i])),new KeySpline(.32,.04,.5,1)));
  // Animate the window so the petals are not clipped by its bounds.
  if(head!=IntPtr.Zero){
   flower.BeginAnimation(Window.TopProperty,null);double final=flower.Top;
   foreach(DoubleKeyFrame f in fall.KeyFrames)f.Value+=final;
   fall.FillBehavior=FillBehavior.Stop;flower.BeginAnimation(Window.TopProperty,fall);

  }
 }
 static void Render(FrameworkElement el,string path){
  el.UpdateLayout();var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap((int)Math.Ceiling(el.ActualWidth),(int)Math.Ceiling(el.ActualHeight),96,96,PixelFormats.Pbgra32);
  bmp.Render(el);var enc=new System.Windows.Media.Imaging.PngBitmapEncoder();enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));
  using(var file=System.IO.File.Create(path))enc.Save(file);
 }
 [STAThread] static void Main(string[] args){
  var a=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
  var b=new Bloom();
  if(args.Length==1&&args[0]=="--test"){
   var test=new Box{L=0,T=0,R=130,B=130};
   if(!Dock(86,33,test,false)||Dock(85,100,test,true))throw new Exception();
   string sample=new string('a',498)+"🌸"+new string('界',600);
   var joined=new StringBuilder();foreach(string part in Chunks(sample)){if(Encoding.UTF8.GetByteCount(part)>500)throw new Exception();joined.Append(part);}
   if(joined.ToString()!=sample)throw new Exception();
   b.Init();b.anchor=Rect.Empty;b.Wheel(1);if(b.language!=1)throw new Exception();b.Wheel(-1);if(b.language!=0)throw new Exception();b.Wheel(-1);if(b.language!=5)throw new Exception();b.Wheel(1);
   var first=b.rows[0];b.Wheel(1);b.LayoutWheel(.016);
   if(b.position<=0||b.position>=1||first!=b.rows[0])throw new Exception();
   b.Wheel(-2);b.Wheel(1);for(int i=0;i<80;i++)b.LayoutWheel(.016);
   if(b.position!=0||b.language!=0||b.rows[0].BorderThickness.Left!=0)throw new Exception();
   Render((FrameworkElement)b.card.Content,"languages.png");
   b.Clear();b.source="今晚要不要一起玩游戏？";b.translation="Want to play something together tonight?";
   b.source="大家好呀";b.translation="Hello, everyone.";b.Preview();Render((FrameworkElement)b.card.Content,"preview.png");Render((FrameworkElement)b.flower.Content,"bloom.png");var pink=Column(32);pink.Children.Add(Blossom(26,true));b.Show("quick",pink,true);Render(pink,"pink.png");b.Breathing();a.Shutdown();return;
  }
  if(args.Length<3){MessageBox.Show("请使用 StartBloom.cmd 启动 Orbit，按住外星人左右摇三次。");return;}
  b.head=new IntPtr(long.Parse(args[0]));b.parent=int.Parse(args[1]);
  if(args.Length>3)b.panel=new IntPtr(long.Parse(args[3]));
  b.stop=EventWaitHandle.OpenExisting(args[2]);
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  b.Init();a.Run();
 }
}




