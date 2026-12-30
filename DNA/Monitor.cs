using System.Runtime.InteropServices;
using System.Diagnostics;
using Windows.Media.Control;
using NAudio.CoreAudioApi;
namespace Night;

sealed class InputCounter:F.NativeWindow,IDisposable {
 [StructLayout(LayoutKind.Sequential)] struct Device {public ushort Page,Usage; public uint Flags; public nint Window;}
 [DllImport("user32")]static extern bool RegisterRawInputDevices(Device[] d,uint n,int size);
 [DllImport("user32")]static extern unsafe uint GetRawInputData(nint h,uint cmd,byte* buffer,ref uint length,uint header);
 [DllImport("wtsapi32")]static extern bool WTSRegisterSessionNotification(nint h,int flags);
 [DllImport("wtsapi32")]static extern bool WTSUnRegisterSessionNotification(nint h);
 readonly Log data;
 readonly HashSet<int> down=new();
 public bool Locked,Available;
 public InputCounter(Log l){
  data=l;CreateHandle(new F.CreateParams{Caption="DNA input sink",Parent=-3});
  WTSRegisterSessionNotification(Handle,0);
  Available=RegisterRawInputDevices([new(){Page=1,Usage=2,Flags=256,Window=Handle},new(){Page=1,Usage=6,Flags=256,Window=Handle}],2,Marshal.SizeOf<Device>());
 }
 protected override unsafe void WndProc(ref F.Message m){
  if(m.Msg==0x2b1){if(m.WParam==7) Locked=true;if(m.WParam==8)Locked=false;down.Clear();}
  if(m.Msg==255&&!Locked&&!data.Paused){
   byte* b=stackalloc byte[64];uint size=64;
   uint n=GetRawInputData(m.LParam,0x10000003,b,ref size,24);
   if(n>=40&&n<=64){
    var d=data.Current();byte* p=b+24;
    if(*(uint*)b==1){
     int flags=*(ushort*)(p+2),code=*(ushort*)p;
     if(code==0)code=512+*(ushort*)(p+6);else if((flags&2)!=0)code+=256;
     if((flags&1)!=0)down.Remove(code);
     else if(down.Add(code)){
      d.Keys++;
      if(data.HeatEnabled){
       code=(*(ushort*)(p+6)) switch{19=>325,44=>311,144=>69,_=>code};
       if(code<512)d.Heat[code]=d.Heat.GetValueOrDefault(code)+1;
      }
     }
    }else if(*(uint*)b==0&&n>=48){
     int buttons=*(ushort*)(p+4);
     for(int i=0;i<5;i++)d.Clicks[i]+=(buttons>>(2*i))&1;
     if((*p&1)==0){double x=*(int*)(p+12),y=*(int*)(p+16);d.Mm+=Math.Sqrt(x*x+y*y)*25.4/data.Dpi;}
    }
   }
  }
  base.WndProc(ref m);
 }
 public void Reset()=>down.Clear();
 public void Dispose(){WTSUnRegisterSessionNotification(Handle);DestroyHandle();}
}

class Tracker {
 [StructLayout(LayoutKind.Sequential)]struct Last{public uint Size,Time;}
 [StructLayout(LayoutKind.Sequential)]struct Rect{public int L,T,R,B;}
 [DllImport("user32")] static extern bool GetLastInputInfo(ref Last last);
 [DllImport("user32")] static extern nint GetForegroundWindow();
 [DllImport("user32")] static extern uint GetWindowThreadProcessId(nint h,out int pid);
 [DllImport("user32")] static extern bool IsIconic(nint h);
 [DllImport("user32")] static extern bool IsWindowVisible(nint h);
 [DllImport("user32")] static extern int GetWindowLongW(nint h,int index);
 [DllImport("user32")] static extern bool GetWindowRect(nint h,out Rect r);
 [DllImport("dwmapi")] static extern int DwmGetWindowAttribute(nint h,int key,out int v,int len);
 delegate bool EnumCallback(nint h,nint param);
 [DllImport("user32")]static extern bool EnumWindows(EnumCallback callback,nint param);
 [DllImport("user32")]static extern uint MapVirtualKeyW(uint code,uint mode);
 [DllImport("user32",CharSet=CharSet.Unicode)]static extern int GetKeyNameTextW(int param,System.Text.StringBuilder text,int n);
 public static string KeyName(int k){
  var s=new System.Text.StringBuilder(80);
  return GetKeyNameTextW(k<<16,s,80)>0?s.ToString():"#"+k;
 }
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
 struct ProcessEntry{
  public uint Size,Usage,Pid;public nuint Heap;public uint Module,Threads,Parent;public int Priority;public uint Flags;
  [MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)]public string Exe;
 }
 [DllImport("kernel32")]static extern nint CreateToolhelp32Snapshot(uint flags,uint pid);
 [DllImport("kernel32",CharSet=CharSet.Unicode)]static extern bool Process32FirstW(nint h,ref ProcessEntry e);
 [DllImport("kernel32",CharSet=CharSet.Unicode)]static extern bool Process32NextW(nint h,ref ProcessEntry e);
 [DllImport("kernel32")]static extern bool CloseHandle(nint h);
 static GlobalSystemMediaTransportControlsSessionManager? media;
 static async Task<List<(string Id,bool Playing,bool Music)>> Sessions(){
  List<(string,bool,bool)> result=[];
  try{
   media??=await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
   foreach(var s in media.GetSessions()){
    var info=s.GetPlaybackInfo();
    var id=Log.Key(s.SourceAppUserModelId.ToLowerInvariant().Replace(".exe","")+" .exe");
    if(id.Contains("yandex")&&id.Contains("music"))id="yandexmusic";
    result.Add((id,info.PlaybackStatus==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing,info.PlaybackType==Windows.Media.MediaPlaybackType.Music));
   }
  }catch{media=null;}
  return result;
 }
 static HashSet<int> Audible(){
  HashSet<int> heard=[];
  try{
   using var en=new MMDeviceEnumerator();
   foreach(var dev in en.EnumerateAudioEndPoints(DataFlow.Render,DeviceState.Active))using(dev){
    var sessions=dev.AudioSessionManager.Sessions;
    for(int i=0;i<sessions.Count;i++){
     try{using var s=sessions[i];if(s.AudioMeterInformation.MasterPeakValue>0.00001f)heard.Add((int)s.GetProcessID);}catch(COMException){}
    }
   }
  }catch(COMException){}
  return heard;
 }
 public record Sample(HashSet<string> Apps,HashSet<string> Music,bool Idle,nint Focus);
 public static async Task<Sample> Scan(Log config){
  Last last=new(){Size=8};bool idle=GetLastInputInfo(ref last)&&unchecked((uint)Environment.TickCount-last.Time)>=60000;
  var focus=GetForegroundWindow();
  Dictionary<int,string> names=new();
  Dictionary<int,int> parents=new();
  var snap=CreateToolhelp32Snapshot(2,0);
  if(snap!=-1)try{
   ProcessEntry e=new(){Size=(uint)Marshal.SizeOf<ProcessEntry>()};
   for(bool ok=Process32FirstW(snap,ref e);ok;ok=Process32NextW(snap,ref e)){
    names[(int)e.Pid]=e.Exe.ToLowerInvariant();parents[(int)e.Pid]=(int)e.Parent;
   }
  }finally{CloseHandle(snap);}
  HashSet<string> visible=[],music=[];
  using var region=new System.Drawing.Region();region.MakeEmpty();
  foreach(var display in F.Screen.AllScreens) region.Union(display.Bounds);
  EnumWindows((h,_)=>{
   if(!IsWindowVisible(h)||IsIconic(h)||(GetWindowLongW(h,-20)&0xa0)!=0||!GetWindowRect(h,out var r)||r.R-r.L<40||r.B-r.T<40)return true;
   if(DwmGetWindowAttribute(h,14,out int cloak,4)==0&&cloak!=0)return true;
   var rect=System.Drawing.Rectangle.FromLTRB(r.L,r.T,r.R,r.B);
   if(!region.IsVisible(rect))return true;
   GetWindowThreadProcessId(h,out int pid);
   if(names.TryGetValue(pid,out var name)){
    if(name.StartsWith("nvidia overlay")||name is "nvidia share.exe" or "gameoverlayui.exe")return true;
    if(!Log.Ignore.Contains(name[..^4]))visible.Add(name);
   }
   region.Exclude(rect);return true;
  },0);
  var signals=await Sessions();
  var peaks=names.Values.Any(n=>config.Cat(n)==5)?Audible():new HashSet<int>();
  foreach(int pid in peaks.ToArray()){
   int cur=pid;
   for(int i=0;i<5&&names.TryGetValue(cur,out var process);i++){
    if(config.Cat(process)==5){peaks.Add(cur);break;}
    if(Log.Key(process) is not ("msedgewebview2" or "webviewhost" or "qtwebengineprocess" or "cefsubprocess" or "electron" or "renderer" or "audiohelper" or "helper"))break;
    cur=parents.GetValueOrDefault(cur);
   }
  }
  foreach(var group in names.GroupBy(p=>p.Value)){
   var name=group.Key;if(Log.Ignore.Contains(name[..^4]))continue;
   int c=config.Cat(name);if(c is 0 or 12){visible.Add(name);continue;}
   if(c!=5&&(c!=4||config.Cats.ContainsKey(name)))continue;
   string key=Log.Key(name);
   var matches=signals.Where(x=>x.Id==key||(c==5&&key.Length>=4&&x.Id.Contains(key))).ToArray();
   if(c!=5){
    if(key.Length<4||!matches.Any(x=>x.Playing&&x.Music))continue;
    music.Add(name);
   }
   if(matches.Any(x=>x.Playing)||(matches.Length==0&&group.Any(g=>peaks.Contains(g.Key))))visible.Add(name);
   else visible.Remove(name);
  }
  return new(visible,music,idle,focus);
 }
 int date;long streak; nint prev;
 public void Reset(){prev=0;streak=0;}
 public void Apply(Log l,Sample sample){
  if(date!=Log.Today){date=Log.Today;Reset();}
  var d=l.Current();int h=DateTime.Now.Hour;
  if(sample.Idle){d.Idle++;Reset();}
  else{
   if(prev!=0&&sample.Focus!=0&&sample.Focus!=prev)d.Switches++;
   prev=sample.Focus;d.Active++;d.Measured++;d.Hours[h]++;
   if(++streak==1)d.Sessions++;
   d.Best=Math.Max(d.Best,streak);
  }
  foreach(var n in sample.Music)l.Cats.TryAdd(n,5);
  foreach(var n in sample.Apps){
   d.Apps[n]=d.Apps.GetValueOrDefault(n)+1;
   if(l.Cat(n)==0)d.Games[h]++;if(l.Cat(n)==5)d.Music[h]++;
  }
 }
}
