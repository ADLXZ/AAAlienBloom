using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Automation;
using System.Runtime.InteropServices;
using System.Text;
using System.Net;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Threading;

class Bubble:Form {
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetClipboardSequenceNumber();
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {get{var p=base.CreateParams;p.ExStyle|=0x08000000;return p;}}
 protected override void WndProc(ref Message m){if(m.Msg==0x21){m.Result=(IntPtr)3;return;}base.WndProc(ref m);}
 string[] names={"英语","日语","韩语","法语","西班牙语","德语"};
 string[] codes={"en","ja","ko","fr","es","de"};
 int lang=0; bool busy,manual,consent,drag,held;
 Point down,origin;
 string note="",source="",result="";
 IntPtr target;
 AutomationElement editor;
 DateTime until;
 System.Windows.Forms.Timer poll=new System.Windows.Forms.Timer();
 const int W=206,H=48;
 Bubble(){
  Text="Orbit Translate";FormBorderStyle=FormBorderStyle.None;TopMost=true;ShowInTaskbar=false;
  StartPosition=FormStartPosition.Manual;Location=new Point(80,100);
  DoubleBuffered=true;BackColor=Color.FromArgb(22,26,52);
  Font=new Font("Microsoft YaHei UI",10);Cursor=Cursors.Hand;
  LayoutBubble();poll.Interval=450;poll.Tick+=(s,e)=>Follow();poll.Start();
 }
 void LayoutBubble(){
  Size=result!=""?new Size(355,216):new Size(W,H);
  using(var p=new GraphicsPath()){
   int d=32; p.AddArc(0,0,d,d,180,90);p.AddArc(Width-d,0,d,d,270,90);
   p.AddArc(Width-d,Height-d,d,d,0,90);p.AddArc(0,Height-d,d,d,90,90);p.CloseFigure();
   var old=Region;Region=new Region(p);if(old!=null)old.Dispose();
  }
  Place(Location);Invalidate();
 }
 void Place(Point a){
  var r=Screen.FromPoint(a).WorkingArea;
  Location=new Point(Math.Max(r.Left,Math.Min(a.X,r.Right-Width)),Math.Max(r.Top,Math.Min(a.Y,r.Bottom-Height)));
 }
 void Follow(){
  if(busy||held)return;
  if(note!=""&&DateTime.Now>until){note="";Invalidate();}
  if(result!=""){if(GetForegroundWindow()!=target)Reset("窗口已切换");return;}
  if(manual||Bounds.Contains(MousePosition))return;
  try{
   var el=AutomationElement.FocusedElement;
   if(!Editable(el))return;
   var b=el.Current.BoundingRectangle;
   if(b.Width<30||b.Height<10||b.Height>320||b.IsEmpty)return;
   var a=new Point((int)b.Right-W,(int)b.Top-H-7);
   if(a.Y<Screen.FromPoint(new Point((int)b.Left,(int)b.Top)).WorkingArea.Top)a.Y=(int)b.Bottom+7;
   Place(a);
  }catch{}
 }
 static bool Editable(AutomationElement x){
  if(x==null||x.Current.IsPassword||!x.Current.IsEnabled)return false;
  var t=x.Current.ControlType;
  if(t!=ControlType.Edit&&t!=ControlType.Document)return false;
  string proc=Process.GetProcessById(x.Current.ProcessId).ProcessName.ToLowerInvariant();
  if(proc.Contains("terminal")||proc=="powershell"||proc=="cmd"||proc=="conhost"||proc=="pwsh")return false;
  object v;if(x.TryGetCurrentPattern(ValuePattern.Pattern,out v))return !((ValuePattern)v).Current.IsReadOnly;
  return t==ControlType.Edit;
 }
 void LabelAt(string t,int x,int y,int w,int h,Color c){
  TextRenderer.DrawText(Graphics,t,Font,new Rectangle(x,y,w,h),c,TextFormatFlags.NoPrefix|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|(h>48?TextFormatFlags.WordBreak:TextFormatFlags.HorizontalCenter));
 }
 Graphics Graphics;
 protected override void OnPaint(PaintEventArgs e){
  Graphics=e.Graphics;var mint=Color.FromArgb(139,249,213);
  if(result!=""){
   LabelAt("中文",12,5,48,25,mint);LabelAt(source,20,30,315,53,Color.LightSteelBlue);
   LabelAt(names[lang],12,84,70,24,mint);LabelAt(result,20,108,315,58,Color.White);
   Graphics.FillRectangle(Brushes.MediumAquamarine,125,171,230,45);
   LabelAt("取消",0,171,125,45,Color.White);LabelAt("确认替换",125,171,230,45,BackColor);
  }else{
   LabelAt("⠿",4,0,26,H,Color.LightSteelBlue);
   if(note!="")LabelAt(note,28,0,W-34,H,Color.White);
   else {LabelAt(names[lang]+" ▾",30,0,86,H,Color.White);LabelAt("翻译 →",117,0,83,H,mint);}
  }
 }
 void MenuAt(){
  var m=new ContextMenuStrip();
  for(int i=0;i<names.Length;i++){int k=i;m.Items.Add(names[i],null,(s,e)=>{lang=k;Invalidate();});}
  m.Items.Add(new ToolStripSeparator());
  m.Items.Add(manual?"跟随输入框":"固定当前位置",null,(s,e)=>manual=!manual);
  m.Items.Add("退出",null,(s,e)=>Close());m.Closed+=(s,e)=>BeginInvoke(new Action(m.Dispose));m.Show(MousePosition);
 }
 protected override void OnMouseDown(MouseEventArgs e){
  if(busy)return;
  if(e.Button==MouseButtons.Right){if(result!="")Reset("");else MenuAt();return;}
  if(e.Button!=MouseButtons.Left)return;
  held=true;drag=false;down=MousePosition;origin=Location;Capture=true;
 }
 protected override void OnMouseMove(MouseEventArgs e){
  if(!held)return;int x=MousePosition.X-down.X,y=MousePosition.Y-down.Y;
  if(Math.Abs(x)+Math.Abs(y)>5)drag=true;
  if(drag){manual=true;Place(new Point(origin.X+x,origin.Y+y));}
 }
 protected override async void OnMouseUp(MouseEventArgs e){
  if(!held)return;held=false;Capture=false;if(drag||busy)return;
  if(result!=""){if(e.Y<171)return;if(e.X<125){Reset("");return;}}
  else if(e.X<117){MenuAt();return;}
  busy=true;
  try{
   if(!consent){
    consent=MessageBox.Show(this,"点击翻译会全选当前输入框并通过剪贴板复制，将文字发送到 MyMemory 在线翻译。请勿用于敏感内容。仅用于纯文本聊天框。剪贴板只恢复纯文字，不保留格式。\n\n同意后请重新点回聊天框，再点翻译。","Orbit Translate",MessageBoxButtons.OKCancel)==DialogResult.OK;
    return;
   }
   bool apply=result!="";
   if(!apply){target=GetForegroundWindow();editor=AutomationElement.FocusedElement;}
   Check();
   note=apply?"检查原文…":"翻译中…";Invalidate();
   await Transfer(apply);
   if(apply){Reset("已粘贴 · 请核对");return;}
   string code=codes[lang];
   string translated=await Task.Run(()=>Translate(source,code));
   Check();result=translated;LayoutBubble();
  }catch(Exception ex){Reset(ex is UserError?ex.Message:"翻译失败，请检查网络");}
  finally{busy=false;}
 }
 class UserError:Exception{public UserError(string s):base(s){}}
 void Check(){
  var x=AutomationElement.FocusedElement;
  if(target!=GetForegroundWindow()||!Editable(x)||!Automation.Compare(editor,x))throw new UserError("请点回可编辑聊天框");
  if(Control.ModifierKeys!=Keys.None)throw new UserError("请松开快捷键");
 }
 async Task Transfer(bool apply){
  var old=Clipboard.GetDataObject();
  if(old!=null&&old.GetFormats().Length>0&&!Clipboard.ContainsText())throw new UserError("请先复制一段普通文字");
  string prior=Clipboard.ContainsText()?Clipboard.GetText():null;
  uint initial=GetClipboardSequenceNumber(),mine=initial;
  try{
   Check();SendKeys.SendWait("^a");await Task.Delay(75);Check();
   if(GetClipboardSequenceNumber()!=initial)throw new UserError("剪贴板已变化");
   SendKeys.SendWait("^c");
   for(int i=0;i<24&&initial==GetClipboardSequenceNumber();i++)await Task.Delay(25);
   Check();mine=GetClipboardSequenceNumber();
   if(mine==initial||!Clipboard.ContainsText())throw new UserError("未读取到文字");
   string text=Clipboard.GetText();
   if(string.IsNullOrWhiteSpace(text)||Encoding.UTF8.GetByteCount(text)>500)throw new UserError("请输入 1–500 字节");
   object value; if(editor.TryGetCurrentPattern(ValuePattern.Pattern,out value)){var full=((ValuePattern)value).Current.Value; if(!String.IsNullOrEmpty(full) && full.Replace("\r","")!=text.Replace("\r",""))throw new UserError("内容不匹配，已取消");}
   if(!apply){source=text;return;}
   if(text!=source)throw new UserError("原文已改，已取消");
   Check();Clipboard.SetText(result);mine=GetClipboardSequenceNumber();
   Check();SendKeys.SendWait("^v");await Task.Delay(450);
  }finally{
   if(mine!=initial&&mine==GetClipboardSequenceNumber()){
    if(string.IsNullOrEmpty(prior))Clipboard.Clear();else Clipboard.SetDataObject(prior,true,5,40);
   }
  }
 }
 static string Translate(string text,string lang){
  var r=(HttpWebRequest)WebRequest.Create("https://api.mymemory.translated.net/get?langpair=zh-CN%7C"+lang+"&q="+Uri.EscapeDataString(text));
  r.Timeout=10000;r.ReadWriteTimeout=10000;r.AllowAutoRedirect=false;
  using(var h=r.GetResponse())using(var sr=new System.IO.StreamReader(h.GetResponseStream(),Encoding.UTF8)){
   var j=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(sr.ReadToEnd());
   if(Convert.ToInt32(j["responseStatus"])!=200)throw new UserError("翻译服务暂不可用");
   string s=WebUtility.HtmlDecode((string)((Dictionary<string,object>)j["responseData"])["translatedText"]);
   if(string.IsNullOrWhiteSpace(s))throw new UserError("没有译文");return s;
  }
 }
 void Reset(string t){source=result="";note=t;until=DateTime.Now.AddSeconds(2);LayoutBubble();}
 [STAThread] static void Main(string[] args){
  SetProcessDPIAware();ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  Application.EnableVisualStyles();using(var b=new Bubble()){
   if(args.Length>0&&args[0]=="--test"){b.source="测试";b.result="Test";b.LayoutBubble();using(var bmp=new Bitmap(355,216))b.DrawToBitmap(bmp,b.ClientRectangle);b.Reset("");return;}
   Application.Run(b);
  }
 }
}

