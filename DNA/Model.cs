global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Threading.Tasks;
using System.Globalization;
using System.Text.Json;
namespace Night;

class Day {
 public long Active,Idle,Keys,Switches,Best,Sessions,Measured;
 public double Mm;
 public long[] Clicks=new long[5], Hours=new long[24], Games=new long[24], Music=new long[24];
 public Dictionary<int,long> Heat=new();
 public Dictionary<string,long> Apps=new();
 public void Add(Day x){
  Active+=x.Active;Idle+=x.Idle;Keys+=x.Keys;Switches+=x.Switches;Best=Math.Max(Best,x.Best);Sessions+=x.Sessions;Measured+=x.Measured;Mm+=x.Mm;
  for(int i=0;i<5;i++) Clicks[i]+=x.Clicks[i];
  for(int i=0;i<24;i++){Hours[i]+=x.Hours[i];Games[i]+=x.Games[i];Music[i]+=x.Music[i];}
  foreach(var(k,v) in x.Heat) Heat[k]=Heat.GetValueOrDefault(k)+v;
  foreach(var(k,v) in x.Apps) Apps[k]=Apps.GetValueOrDefault(k)+v;
 }
}
partial class Log {
 public int Fps=0,Dpi=800,Theme=3,Sort,Frame,Color;
 public string Nick="Пользователь",Title="",Vpn="",Avatar="ДНК";
 public bool RefreshMigrated,Paused,HeatEnabled,En,Chosen,Glass=true,Motion=true;
 public Dictionary<int,Day> Days=new();
 public Dictionary<string,int> Cats=new();
 public List<string> Pins=new(),Hidden=new(),Added=new();
 // 0.9.4 uses a March-based calendar with Monday at index zero.
 public static int Date(DateTime date)=>DateOnly.FromDateTime(date).DayNumber+301;
 public static int Today=>Date(DateTime.Today);
 public Day Current(){int k=Today; if(!Days.TryGetValue(k,out var d)) Days[k]=d=new();return d;}
 public Day Sum(int start=0,int end=int.MaxValue){
  var d=new Day();foreach(var(k,v) in Days) if(k>=start&&k<=end)d.Add(v);return d;
 }
 public static string Key(string n){
  string id=new string(Path.GetFileNameWithoutExtension(n.ToLowerInvariant()).Where(char.IsLetterOrDigit).ToArray());
  return id switch{"яндексмузыка" or "yandexdesktopmusic" or "ruyandexdesktopmusic" or "yandexmusicdesktop" or "яндексmusic"=>"yandexmusic","вкмузыка"=>"vkmusic",_=>id};
 }
 public int Cat(string app){
  var n=Path.GetFileNameWithoutExtension(app.ToLowerInvariant());
  if(Vpn==""?n is "happ" or "hub" or "happdesktop" or "happ desktop" or "хаб":n==Path.GetFileNameWithoutExtension(Vpn))return 12;
  if(Cats.TryGetValue(app,out int c))return c;
  return Auto.TryGetValue(n,out c)?c:Players.Contains(Key(app))?5:4;
 }
 public long[] Totals(Day d){long[] t=new long[13];foreach(var(k,v) in d.Apps)t[Cat(k)]+=v;return t;}
 public string Role(Day d){
  var t=Totals(d);var a=Enumerable.Range(0,12).Where(i=>i!=4&&t[i]>0).OrderByDescending(i=>t[i]).ToArray();
  int x=a.FirstOrDefault(4);string r=Roles[x];
  if(a.Length>1&&t[a[1]]*2>=t[x]){
   int y=a[1];r=Pairs[Math.Min(x,y)*13+Math.Max(x,y)][10*t[y]>=9*t[x]?2:x<y?0:1];
  }else if(d.Active>=18000&&x!=4)for(int j=0;j<2;j++)if(d.Hours.Skip(j*6).Take(6).Sum()*5>=d.Active*4)r=Clock[x*2+j];
  return En?English.GetValueOrDefault(r,r):r;
 }
 public long[] Values(Day d){
  long days=Days.Values.Count(x=>x.Active>0);
  return [d.Active,days,d.Keys,d.Clicks.Sum(),(long)d.Mm,d.Clicks[1],d.Switches,d.Hours.Take(12).Sum(),d.Hours.Skip(12).Sum(),Math.Min(d.Clicks.Sum(),d.Keys),days];
 }
 public static int Level(long[] v)=>Math.Min(100,Awards.Select((a,i)=>a.Goals.Count(g=>v[i]>=g*a.Unit)).Sum());
 public static Log Import(string text){
  var l=new Log();Day? day=null;var rows=text.TrimStart('\uFEFF').Replace("\r","").TrimEnd().Split('\n');
  if(!rows[0].StartsWith("DNA1 ")||rows[^1]!="END")throw new InvalidDataException();
  foreach(string line in rows){
   var p=line.Split(' ');int I(int i=1)=>int.Parse(p[i]);long N(int i=1)=>long.Parse(p[i]);
   string rest=line[(line.IndexOf(' ')+1)..];
   long[] A(int i,int n)=>Enumerable.Range(i,n).Select(N).ToArray();
   switch(p[0]){
    case "DNA1":l.Dpi=I();l.Paused=I(2)==1;break;
    case "N":l.Nick=rest;break;case "T":l.Title=rest;break;case "V":l.Vpn=rest;break;case "I":l.Avatar=rest;break;
    case "P":l.Color=I();break;case "M":l.HeatEnabled=I()==1;break;
    case "U":l.Theme=I();l.En=I(2)==1;l.Chosen=I(3)==1;break;
    case "S":l.Sort=I();l.Frame=I(2);break;
    case "K":l.Pins.Add(rest);break;case "H":l.Hidden.Add(rest);break;case "E":l.Added.Add(rest);break;
    case "C":l.Cats[string.Join(" ",p.Skip(2))]=I();break;
    case "D":l.Days.Add(I(),day=new Day{Active=N(2),Idle=N(3),Keys=N(4),Mm=double.Parse(p[5],CultureInfo.InvariantCulture),Switches=N(6),Clicks=A(7,5),Hours=A(12,24)});break;
    case "B":day!.Best=N();break;
    case "A":day!.Apps[string.Join(" ",p.Skip(2))]=N();break;
    case "Q":day!.Heat[I()]=N(2);break;
    case "R":day!.Sessions=N();day.Measured=N(2);day.Games=A(3,24);day.Music=A(27,24);break;
    case "END":break;default:throw new InvalidDataException(line.Split(' ')[0]);
   }
  }
  return l.Validate();
 }
 Log Validate(){
  if(Dpi is <100 or >64000||Fps is not(0 or 60 or 120 or 144)||Cats.Values.Any(c=>c<0||c>12)||Days.Values.Any(d=>!double.IsFinite(d.Mm)||d.Mm<0||d.Hours.Length!=24||d.Music.Length!=24||d.Games.Length!=24||d.Clicks.Length!=5))throw new InvalidDataException();
  return this;
 }
 public static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NightDNA");
 static readonly string FileName=Path.Combine(Folder,"winui.json");
 static readonly JsonSerializerOptions Options=new(){IncludeFields=true};
 public static Log Load(out string warning){
  Directory.CreateDirectory(Folder);warning="";
  foreach(var file in new[]{FileName,FileName+".bak",Path.Combine(Folder,"activity.txt"),Path.Combine(Folder,"activity.bak")}){
   if(!File.Exists(file))continue;
   try{
    string s=File.ReadAllText(file);
    return file.StartsWith(FileName)?JsonSerializer.Deserialize<Log>(s,Options)!.Validate():Import(s);
   }catch(Exception){
    warning+="Не удалось загрузить "+Path.GetFileName(file)+". Использована резервная копия.\n";
    if(file==FileName)File.Copy(file,file+"."+DateTime.UtcNow.Ticks+".damaged");
    if(file==FileName+".bak")throw;
   }
  }
  if(warning!="")throw new InvalidDataException("Нет читаемой копии. Старые данные не изменены.");
  return new();
 }
 public void Save(){
  string tmp=FileName+".tmp";
  using(var f=File.Create(tmp)){JsonSerializer.Serialize(f,this,Options);f.Flush(true);}
  if(File.Exists(FileName))File.Replace(tmp,FileName,FileName+".bak");else File.Move(tmp,FileName);
 }
}
