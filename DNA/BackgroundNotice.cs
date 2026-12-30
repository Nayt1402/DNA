using D=System.Drawing;
namespace Night;

// Independent non-activating popup. Works even if the shell suppresses tray balloons.
sealed class BackgroundNotice:F.Form {
 readonly F.Timer timeout=new(){Interval=4200};
 readonly Action restore;
 readonly string headline,body;
 readonly D.Icon logo;
 protected override bool ShowWithoutActivation=>true;
 protected override F.CreateParams CreateParams{
  get{var p=base.CreateParams;p.ExStyle|=0x08000080;return p;}
 }
 public BackgroundNotice(nint owner,D.Icon icon,string heading,string message,Action onOpen){
  logo=icon;headline=heading;body=message;restore=onOpen;
  FormBorderStyle=F.FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;
  AutoScaleMode=F.AutoScaleMode.None;StartPosition=F.FormStartPosition.Manual;
  DoubleBuffered=true;BackColor=D.Color.FromArgb(25,25,29);Cursor=F.Cursors.Hand;
  AccessibleName=heading+". "+message;
  var area=F.Screen.FromHandle(owner).WorkingArea;
  Location=new(area.Left+10,area.Top+10);
  CreateControl();
  _=Handle;
  float scale=DeviceDpi/96f;
  int Pixel(int x)=>(int)Math.Round(x*scale);
  int margin=Pixel(16);
  Size=new(Math.Min(area.Width-margin*2,Pixel(406)),Pixel(102));
  Location=new(area.Right-Width-margin,area.Bottom-Height-margin);
  using var path=new D.Drawing2D.GraphicsPath();
  int r=Pixel(32);
  path.AddArc(0,0,r,r,180,90);path.AddArc(Width-r,0,r,r,270,90);
  path.AddArc(Width-r,Height-r,r,r,0,90);path.AddArc(0,Height-r,r,r,90,90);
  path.CloseFigure();Region=new D.Region(path);
  timeout.Tick+=(_,_)=>Close();Shown+=(_,_)=>timeout.Start();
 }
 protected override void OnPaint(F.PaintEventArgs e){
  base.OnPaint(e);
  float scale=DeviceDpi/96f;int P(int x)=>(int)Math.Round(x*scale);
  using var heading=new D.Font("Segoe UI",15*scale,D.FontStyle.Bold,D.GraphicsUnit.Pixel);
  using var text=new D.Font("Segoe UI",14*scale,D.FontStyle.Regular,D.GraphicsUnit.Pixel);
  e.Graphics.DrawIcon(logo,new D.Rectangle(P(15),P(30),P(42),P(42)));
  void Draw(string value,D.Font font,int x,int y,int w,int h,D.Color c)=>
   F.TextRenderer.DrawText(e.Graphics,value,font,new D.Rectangle(P(x),P(y),P(w),P(h)),c,F.TextFormatFlags.WordBreak|F.TextFormatFlags.NoPadding|F.TextFormatFlags.NoPrefix);
  Draw(headline,heading,72,16,302,24,D.Color.White);
  Draw(body,text,72,43,312,51,D.Color.FromArgb(202,202,214));
  Draw("×",heading,381,9,20,20,D.Color.Silver);
 }
 protected override void OnMouseUp(F.MouseEventArgs e){
  bool open=e.Button==F.MouseButtons.Left&&!(e.X>Width-36*DeviceDpi/96&&e.Y<36*DeviceDpi/96);
  Close();if(open)restore();
 }
 protected override void Dispose(bool disposing){if(disposing)timeout.Dispose();base.Dispose(disposing);}
}
