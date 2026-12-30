global using Microsoft.UI.Xaml;
global using Microsoft.UI.Xaml.Controls;
global using Microsoft.UI.Xaml.Media;
global using Microsoft.UI.Xaml.Shapes;
global using Microsoft.UI;
global using Windows.UI;
global using System.Diagnostics;
global using F=System.Windows.Forms;
global using Path=System.IO.Path;
using Microsoft.UI.Dispatching;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32;
namespace Night;

sealed partial class App:Application,Microsoft.UI.Xaml.Markup.IXamlMetadataProvider {
 readonly Microsoft.UI.Xaml.XamlTypeInfo.XamlControlsXamlMetaDataProvider metadata=new();
 public Microsoft.UI.Xaml.Markup.IXamlType GetXamlType(Type type)=>metadata.GetXamlType(type);
 public Microsoft.UI.Xaml.Markup.IXamlType GetXamlType(string name)=>metadata.GetXamlType(name);
 public Microsoft.UI.Xaml.Markup.XmlnsDefinition[] GetXmlnsDefinitions()=>metadata.GetXmlnsDefinitions();
 static App? instance;
 static EventWaitHandle? reopen;
 static RegisteredWaitHandle? registration;
 [STAThread] static void Main(){
  Trace("DNA 1.0.0 Recovery starting");
  AppDomain.CurrentDomain.UnhandledException+=(_,e)=>Trace("Unhandled: "+e.ExceptionObject);
  using var single=new Mutex(true,@"Local\NightDNA.WinUI",out bool first);
  using var ev=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\NightDNA.Show");
  if(!first){
   Trace("Existing instance detected");
   using var ack=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\NightDNA.Visible");
   ack.Reset();ev.Set();
   if(!ack.WaitOne(3500)&&!Environment.GetCommandLineArgs().Contains("--tray"))
    F.MessageBox.Show("DNA уже запущена, но не подтвердила открытие окна. Проверь значок в трее или процесс DNA.exe в диспетчере задач.","DNA");
   return;
  }
  reopen=ev;
  try{
   WinRT.ComWrappersSupport.InitializeComWrappers();
   Start(_=>{
    var q=DispatcherQueue.GetForCurrentThread();
    SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(q));
    Trace("Creating App");
    try{instance=new App();instance.UnhandledException+=(_,e)=>Trace("WinUI: "+e.Exception);}
    catch(Exception ex){Trace(ex.ToString());F.MessageBox.Show(ex.ToString(),"DNA");Environment.Exit(1);}
   });
  }catch(Exception e){Trace(e.ToString());F.MessageBox.Show(e.ToString(),"DNA");}
  registration?.Unregister(null);
 }
 Window win=null!;
 Log l=null!;
 InputCounter input=null!;
 readonly Tracker tracker=new();
 readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromSeconds(1)};
 F.NotifyIcon tray=null!;
 nint hwnd;
 bool exiting,scanning,hidden,closing,failed;
 BackgroundNotice? notice;
 int ticks;
 [DllImport("user32")]static extern bool IsIconic(nint h);
 [DllImport("user32")]static extern bool ShowWindow(nint h,int cmd);
 [DllImport("user32")]static extern bool SetForegroundWindow(nint h);
 protected override void OnLaunched(LaunchActivatedEventArgs args){
  try{Launch();}catch(Exception e){Trace(e.ToString());F.MessageBox.Show(e.ToString(),"DNA");Environment.Exit(1);}
 }
 static void Trace(string message){
  try{
   var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NightDNA");
   Directory.CreateDirectory(dir);
   File.AppendAllText(Path.Combine(dir,"startup.log"),$"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{Environment.ProcessId}] {message}\r\n");
  }catch{}
 }
 void Launch(){
  Trace("Loading WinUI theme");
  Resources.MergedDictionaries.Add(new XamlControlsResources());
  Trace("Reading preferences");
  l=Log.Load(out string warning);l.Dpi=800;if(!l.RefreshMigrated){l.Fps=0;l.RefreshMigrated=true;}l.Surface=Math.Clamp(l.Surface,0,2);
  if(warning!="")F.MessageBox.Show(l.En?"Could not read the primary data file. Loaded the backup.":warning,"DNA");
  Trace("Creating window");
  win=new Window{Title="DNA"};
  hwnd=WinRT.Interop.WindowNative.GetWindowHandle(win);
  var q=win.DispatcherQueue;
  registration=ThreadPool.RegisterWaitForSingleObject(reopen!,(_,_)=>q.TryEnqueue(Show),null,-1,false);
  Trace("Input and tray");
  input=new InputCounter(l);
  if(!input.Available)F.MessageBox.Show(T("Не удалось подключить счётчики клавиатуры и мыши.","Keyboard and mouse counters could not start."),"DNA");
  tray=new F.NotifyIcon{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!),Text="DNA",Visible=true};
  tray.MouseClick+=(_,_)=>q.TryEnqueue(Show);
  tray.BalloonTipClicked+=(_,_)=>q.TryEnqueue(Show);
  Trace("Building UI");Build();Trace("Window ready");
  win.AppWindow.Closing+=(_,e)=>{
   if(exiting)return;
   e.Cancel=true;
   if(hidden||closing)return;
   if(!l.Motion||IsIconic(hwnd))Hide();else{closing=true;closedAt=clock.Elapsed.TotalSeconds;StartFrames();}
  };
  win.VisibilityChanged+=(_,_)=>Sync();
  win.AppWindow.Changed+=(_,_)=>Sync();
  win.Closed+=(_,_)=>{StopFrames();timer.Stop();notice?.Dispose();input.Dispose();tray.Dispose();};
  timer.Tick+=Tick;timer.Start();
  if(!l.Chosen){
   l.En=F.MessageBox.Show("English?\nДа — English     Нет — Русский","DNA",F.MessageBoxButtons.YesNo)==F.DialogResult.Yes;
   l.Chosen=true;Save();Navigate(0);
  }
  if(!Startup()&&StartupPath()!=""&&StartupPath().Contains("DNA",StringComparison.OrdinalIgnoreCase)&&F.MessageBox.Show(T("В автозапуске указана другая версия DNA. Заменить её новой?","Replace the old DNA startup entry with this version?"),"DNA",F.MessageBoxButtons.YesNo)==F.DialogResult.Yes){
    ToggleStartup();Navigate(0);
  }
  if(Environment.GetCommandLineArgs().Contains("--tray")){hidden=true;win.AppWindow.Hide();}
  else Show();
 }
 void Show(){
  notice?.Dispose();notice=null;hidden=closing=false;
  if(IsIconic(hwnd))ShowWindow(hwnd,9);
  win.AppWindow.Show();win.Activate();SetForegroundWindow(hwnd);
  OpenMotion();Sync();Trace("Window activated");
  if(EventWaitHandle.TryOpenExisting(@"Local\NightDNA.Visible",out var ack))using(ack)ack.Set();
 }
 void Hide(){
  hidden=true;closing=false;StopFrames();Save();
  notice?.Dispose();
  string heading=T("DNA работает в фоне","DNA is running in the background");
  string message=(l.Paused?T("Подсчёт на паузе.","Tracking is paused."):T("Подсчёт продолжается.","Tracking continues."))+" "+T("Нажми здесь или на значок DNA в трее.","Click here or the DNA tray icon to return.");
  try{
   notice=new BackgroundNotice(hwnd,tray.Icon!,heading,message,()=>win.DispatcherQueue.TryEnqueue(Show));
   notice.Show();
  }catch{tray.ShowBalloonTip(4200,heading,message,F.ToolTipIcon.Info);}
  win.AppWindow.Hide();
 }
 void Sync(){
  if(exiting||hidden||!win.AppWindow.IsVisible||IsIconic(hwnd)){closing=false;StopFrames();return;}
  StartFrames();
 }
 bool Save(){
  try{l.Save();failed=false;return true;}
  catch(Exception e){if(!failed){failed=true;F.MessageBox.Show(e.Message,"DNA • "+T("Ошибка записи","Save failed"));}return false;}
 }
 void Quit(){
  if(!Save()&&F.MessageBox.Show(T("Выйти без сохранения?","Quit without saving?"),"DNA",F.MessageBoxButtons.YesNo)!=F.DialogResult.Yes)return;
  exiting=true;win.Close();Exit();
 }
 async void Tick(object? sender,object e){
  if(exiting)return;
  if(++ticks%30==0&&!l.Paused)Save();
  if(input.Locked||l.Paused){tracker.Reset();return;}
  if(scanning)return;
  scanning=true;
  try{
   var snapshot=new Log{Cats=new(l.Cats),Vpn=l.Vpn};
   var sample=await Task.Run(()=>Tracker.Scan(snapshot));
   if(!exiting&&!l.Paused&&!input.Locked)tracker.Apply(l,sample);
   if(!hidden&&!IsIconic(hwnd)&&!exiting&&win.AppWindow.IsVisible)UpdateLive();
  }catch(Exception ex){Debug.WriteLine(ex);tracker.Reset();}
  finally{scanning=false;}
 }
 const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
 string StartupPath(){using var key=Registry.CurrentUser.OpenSubKey(RunKey);return key?.GetValue("NightDNA") as string??"";}
 bool Startup()=>StartupPath().Contains(Environment.ProcessPath!,StringComparison.OrdinalIgnoreCase);
 void ToggleStartup(){
  try{using var key=Registry.CurrentUser.CreateSubKey(RunKey);
   if(Startup())key.DeleteValue("NightDNA",false);
   else key.SetValue("NightDNA","\""+Environment.ProcessPath+"\" --tray");
  }catch(Exception ex){F.MessageBox.Show(ex.Message,"DNA");}
  Navigate(4);
 }
}
