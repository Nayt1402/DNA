using Night;
int passed=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name); Console.WriteLine("OK "+name);passed++;}
var mon=new DateTime(2026,12,28);
int code=Log.Date(mon);
Check(code%7==0&&code==365*2026+2026/4-2026/100+2026/400+(153*9+2)/5+28-1-5,"day numbers");
Check(Log.Date(new(2024,3,1))-Log.Date(new(2024,2,28))==2,"leap year");
string hours=string.Join(" ",Enumerable.Range(0,24));
var text=$"""
DNA1 800 0
N Night
T test profile
V 
I ДНК
P 0
U 3 0 1
M 0
S 1 0
K dota2.exe
H test.exe
E my app.exe
C 5 custom player.exe
D {code} 3660 999 827 455.2 9 2 3 4 5 6 {hours}
B 3321
R 6 3001 {hours} {hours}
Q 44 5
A 500 dota2.exe
A 304 custom player.exe
END
""";
var l=Log.Import(text);var d=l.Sum();
Check(l.Nick=="Night"&&l.Title=="test profile"&&l.Added.Single()=="my app.exe"&&l.Pins.Single()=="dota2.exe"&&l.Hidden.Single()=="test.exe","profile and lists");
Check(d.Clicks.Sum()==20&&d.Keys==827&&d.Hours[20]==20&&d.Heat[44]==5&&!l.HeatEnabled,"input counts");
Check(d.Active==3660&&d.Idle==999&&d.Sessions==6&&d.Music[23]==23&&d.Games[1]==1&&d.Best==3321,"sessions and streams");
Check(l.Totals(d)[0]==500&&l.Totals(d)[5]==304&&l.Role(d)=="Игрок в ритме","role and manual category");
Check(l.Cat("Spotify.exe")==5&&l.Cat("Яндекс Музыка.exe")==5&&l.Cat("Happ.exe")==12&&l.Cat("cs2.exe")==0,"automatic categories");
Check(Log.Awards.Sum(a=>a.Goals.Length)==101&&Log.Level(new long[11])==0&&Log.Level(Enumerable.Repeat(1000000000L,11).ToArray())==100,"award limits");
Check(l.Sum(code+1).Active==0&&l.Sum(code,code).Active==3660,"date range");
Check(l.Fps==0,"default rate");
try{Log.Import(text[..^4]);throw new Exception("incomplete file accepted");}catch(InvalidDataException){Check(true,"incomplete file rejected");}
l.En=true;
Check(l.Role(d)=="Rhythm gamer","English role");
Check(Log.Awards.All(a=>a.En.Length>0&&a.Label.Length>0&&!a.En.Any(c=>c>='А'&&c<='я')),"English award labels");
var types=typeof(Log).GetField("English",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!;
var en=(Dictionary<string,string>)types.GetValue(null)!;
Check(en.Count==199&&en.Values.All(s=>!string.IsNullOrWhiteSpace(s)&&!s.Any(c=>c>='А'&&c<='я')),"199 translated profile names");
foreach(bool english in new[]{false,true}){
 var data=new Log{En=english};var guide=data.Guide().ToArray();
 Check(guide.Length==199&&guide.Select(x=>x.Name).Distinct().Count()==199&&guide.All(x=>x.Meaning.Length>35),"complete guide "+english);
 foreach(var e in guide){
  if(english&&e.Meaning.Any(c=>c>='А'&&c<='я'))throw new Exception(e.Meaning);
  if(e.Other>=0&&!e.Meaning.Contains(english?"For example":"Например"))throw new Exception(e.Name);
  var sample=new Day{Active=18000};data.Cats["one.exe"]=e.Lead;sample.Apps["one.exe"]=1000;
  if(e.Other>=0){data.Cats["two.exe"]=e.Other;sample.Apps["two.exe"]=e.Mode==5?900:500;}
  if(e.Mode is 1 or 2)sample.Hours[(e.Mode-1)*6]=14400;
  if(data.Role(sample)!=e.Name)throw new Exception(e.Name+" vs "+data.Role(sample));
 }
 Check(true,"199 actual role matches "+english);
}
var check=new Log();check.Cats["a.exe"]=7;check.Cats["b.exe"]=2;
string Match(int seconds)=>check.Role(new Day{Apps=new(){{"a.exe",100},{"b.exe",seconds}}});
Check(Match(49)=="Веб-сёрфер"&&Match(50)=="Читатель форумов"&&Match(89)=="Читатель форумов"&&Match(90)=="Почтальон интернета","status thresholds");
long[] counts=[1,4,9,15,28,30,12000];
Check(new long[]{0,1,9,28,12000}.Select(v=>Log.HeatBand(v,counts)).SequenceEqual(new[]{0,1,2,3,4}),"skewed heat counts");
Check(Log.HeatBand(42,[42])==4&&Log.HeatBand(0,[])==0,"single key and empty keyboard");
Check(new Log().Dpi==800,"800 DPI");
l.Surface=2;l.RefreshMigrated=true;
if(args.Contains("--isolated")&&Environment.GetEnvironmentVariable("DNA_TEST_ROOT")==Log.Folder){
 Directory.CreateDirectory(Log.Folder);l.Save();l.Fps=144;l.Save();
 Check(Log.Load(out _).Surface==2&&Log.Load(out _).RefreshMigrated,"appearance persistence");
 Check(Log.Load(out _).En,"language persistence");
 Check(Log.Load(out _).Fps==144,"save and reload");
 File.WriteAllText(Path.Combine(Log.Folder,"winui.json"),"!");
 Check(Log.Load(out var w).Fps==0&&w!="","backup recovery");
}
Console.WriteLine($"{passed} checks");
