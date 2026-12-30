namespace Night;
partial class Log {
 public int Surface;
 public record Entry(string Id,string Name,string Meaning,int Lead,int Other,int Mode);
 public static readonly string[] CatEn=["Games","Study & research","Social","Creative","Other","Music","Utilities","Browsers","Video","Development","Work","Launchers","VPN"];
 static readonly Dictionary<int,(string Ru,string En)> Examples=new(){
  [1]=("разобрать тактику и проверить её в следующем матче","study a tactic and try it in the next match"),
  [2]=("собрать команду в чате и сыграть вместе","gather a team in chat and play together"),
  [3]=("придумать карту в редакторе и пройти её в игре","design a map in an editor and play through it"),
  [5]=("подобрать плейлист для длинной серии матчей","put together a playlist for a long gaming session"),
  [6]=("настроить мышь под любимую игру","tune a mouse for a favorite game"),
  [7]=("сверять сборку персонажа с гайдом в браузере","check a character build against an online guide"),
  [8]=("пересмотреть запись удачного матча","watch a replay of a great match"),
  [9]=("написать мод и испытать его в игре","write a mod and test it in a game"),
  [10]=("закончить отчёт и перейти к вечерней катке","finish a report and queue up for an evening game"),
  [11]=("выбрать игру в библиотеке и запустить её","pick a game from the library and launch it"),
  [15]=("обсудить сложную задачу с одногруппниками","discuss a difficult assignment with classmates"),
  [16]=("изучить перспективу и сделать набросок","study perspective and draw a sketch"),
  [18]=("разобрать музыкальный стиль на примерах треков","explore a music genre by listening to a few tracks"),
  [19]=("разобраться в инструкции и настроить программу","study a manual and set up an app"),
  [20]=("сравнить источники в нескольких вкладках","compare sources across several browser tabs"),
  [21]=("закрепить новую тему видеолекцией","follow a new topic with a video lecture"),
  [22]=("разобрать алгоритм и написать свою реализацию","study an algorithm and implement it"),
  [23]=("собрать материалы и оформить доклад","research a topic and prepare a report"),
  [24]=("изучить изменения перед запуском новой версии","read up on changes before launching a new release"),
  [29]=("нарисовать стикер и отправить его друзьям","draw a sticker and send it to friends"),
  [31]=("поделиться новой песней в общем чате","share a new song in a group chat"),
  [32]=("помочь другу настроить микрофон по звонку","help a friend set up a microphone over a call"),
  [33]=("прочитать обсуждение в браузере и продолжить разговор в чате","read a discussion in a browser and continue it in chat"),
  [34]=("обсудить финал серии с друзьями","talk over a season finale with friends"),
  [35]=("написать бота для общего чата","build a bot for a group chat"),
  [36]=("обсудить правки и внести их в документ","discuss edits and update a document"),
  [37]=("договориться в чате, во что сыграть сегодня","pick a game with friends in chat"),
  [44]=("рисовать под любимый альбом","draw while listening to a favorite album"),
  [45]=("настроить планшет перед работой в редакторе","configure a drawing tablet before opening an editor"),
  [46]=("подобрать референсы в браузере и собрать макет","find visual references online and build a mockup"),
  [47]=("посмотреть отснятый материал и смонтировать ролик","review footage and cut a video"),
  [48]=("создать графику с помощью кода","make graphics with code"),
  [49]=("подготовить иллюстрации для презентации","make illustrations for a presentation"),
  [50]=("нарисовать обложку для игры из библиотеки","design artwork for a game in the library"),
  [71]=("подобрать настройки звука для наушников","tune the sound for a pair of headphones"),
  [72]=("найти исполнителя в браузере и послушать альбом","look up an artist online and listen to an album"),
  [73]=("найти песню из понравившейся сцены","find a song from a favorite scene"),
  [74]=("писать код под инструментальную музыку","write code with instrumental music playing"),
  [75]=("составить таблицу под спокойный плейлист","work on a spreadsheet with a quiet playlist"),
  [76]=("слушать музыку, пока обновляется игра","listen to music while a game updates"),
  [85]=("настроить браузер и проверить результат на сайте","tune a browser and test it on a site"),
  [86]=("подобрать параметры воспроизведения фильма","adjust playback settings for a movie"),
  [87]=("написать скрипт для повседневной задачи","write a script for a routine task"),
  [88]=("подготовить файлы и упаковать их в архив","prepare documents and pack them into an archive"),
  [89]=("освободить место для установки игры","free up space for a game installation"),
  [99]=("найти трейлер в сети и посмотреть фильм","look up a trailer and watch the movie"),
  [100]=("читать документацию в браузере и писать код","read documentation in a browser while coding"),
  [101]=("собрать данные с сайтов в таблицу","organize online research in a spreadsheet"),
  [102]=("сравнить цены в сети с предложениями в лаунчере","compare online prices with launcher deals"),
  [113]=("повторить пример из видео в редакторе кода","recreate a video tutorial example in a code editor"),
  [114]=("подобрать видеофрагмент для выступления","choose a video clip for a presentation"),
  [115]=("посмотреть трейлер перед установкой игры","watch a trailer before installing a game"),
  [127]=("автоматизировать создание отчёта","automate a report with code"),
  [128]=("проверить сборку через лаунчер","test a build through a launcher"),
  [141]=("внести даты выхода игр в календарь","put upcoming game releases on a calendar"),
 };
 public IEnumerable<Entry> Guide(){
  string L(string ru,string en)=>En?en:ru;
  string[] names=En?CatEn:Categories;
  string[] habits=En?
   ["Games take the largest share of your app time.","Study and research tools lead your activity.","You spend the most time in chats and calls.","Creative tools for design, sound or editing come first.","There is no leading category yet. Other and VPN time do not count toward a status.","Music players lead your stats, including background playback.","System tools and utilities top your list.","Browsers account for more time than any other category.","Video players are your most used apps.","Development tools and terminals lead your activity.","Office and productivity apps come first.","Game launchers lead your app time. Time in games counts separately."]:
   ["Больше всего времени у тебя занимают игры.","На первом месте приложения для учёбы и поиска информации.","Больше всего времени уходит на мессенджеры и звонки.","Чаще всего у тебя открыты редакторы графики, звука или видео.","Пока нет ведущей категории. «Другое» и VPN при выборе статуса не учитываются.","Лидируют музыкальные плееры. Сюда входит и музыка в фоне.","На первом месте системные инструменты и утилиты.","В браузерах ты проводишь больше времени, чем в любой другой категории.","По времени у тебя лидируют видеоплееры.","Чаще всего у тебя открыты редакторы кода и терминалы.","Впереди офисные приложения и инструменты для работы.","Больше всего времени у тебя открыты лаунчеры. Время в самих играх считается отдельно."];
  string Name(string id)=>En?English[id]:id;
  for(int i=0;i<Roles.Length;i++){
   yield return new(Roles[i],Name(Roles[i]),habits[i]+(i==4?"":L(" Ближайшая категория набрала меньше половины этого времени."," The runner-up has less than half that time.")),i,-1,0);
   if(i==4)continue;
   for(int j=0;j<2;j++){
    string slot=j==0?"00:00–06:00":"06:00–12:00",id=Clock[i*2+j];
    yield return new(id,Name(id),habits[i]+L($" Твой пик активности приходится на {slot}. В эти часы набралось не менее 80% активного времени за компьютером.",$" Your peak hours are {slot}. At least 80% of your active computer time falls in that window."),i,-1,1+j);
   }
  }
  foreach(var (key,variants) in Pairs){
   int a=key/13,b=key%13;
   for(int j=0;j<3;j++){
    int x=j==1?b:a,y=j==1?a:b;
    string meaning=j==2?
     L($"«{names[x]}» и «{names[y]}» делят первые два места. На каждый час в ведущей категории приходится хотя бы 54 минуты во второй.",$"{names[x]} and {names[y]} are your top two categories. For every hour in the leading category you spend at least 54 minutes in the other."):
     habits[x]+L($" На втором месте «{names[y]}». Её время составляет не меньше 50%, но меньше 90% от времени лидера.",$" {names[y]} comes second, with at least half but less than 90% of the leading category’s time.");
    var example=Examples[key];
    meaning+=L($" Например, можно {example.Ru}.",$" For example, you might {example.En}.");
    yield return new(variants[j],Name(variants[j]),meaning,x,y,3+j);
   }
  }
 }
 public static int HeatBand(long value,long[] ranked){
  if(value<=0||ranked.Length==0)return 0;
  if(value==ranked[^1])return 4;
  int i=Array.BinarySearch(ranked,value);
  return 1+Math.Min(2,Math.Max(0,i)*3/Math.Max(1,ranked.Length-1));
 }
}
