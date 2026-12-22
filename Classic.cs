using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;

class Classic : Form {
    static readonly Color green=Color.FromArgb(77,235,164), field=Color.FromArgb(25,28,33),tile=Color.FromArgb(52,57,65);
    static readonly string[] types={"Система","YouTube","Закрытие окна","Сообщение","Озвучка","Таймер","Матрица","Сигнал"};
    static readonly string[] actions={"Выключить","Перезагрузить","Сон"};
    static readonly string[] apps={"Блокнот","Paint"};
    const string video="https://www.youtube.com/watch?v=dQw4w9WgXcQ";
    static readonly string[] labels={"Сообщение","Озвучка","Сигнал","Матрица","Таймер","YouTube","Закрыть окно","Система"};
    static readonly int[] ids={3,4,7,6,5,1,2,0};
    static readonly string[] defaults={"Привет!","Привет!","","","Время вышло!",video,"",""};
    static readonly string[] palette={"59E3AB","AD98FF","FFBD67","59D790","77B9FF","FF898F","FCAD72","FF8888"};
    FlowLayoutPanel stack;
    Label status;
    TextBox input;
    class Block:Panel {
        public ComboBox action,option;
        public TextBox value;
        public NumericUpDown delay,count;
        public Label number;
        public int K {get{return ids[action.SelectedIndex];}}
    }
    static T Add<T>(Control parent,T c,string text,int x,int y,int w,int h) where T:Control{
        c.Text=text;c.SetBounds(x,y,w,h);parent.Controls.Add(c);
        c.ForeColor=Color.WhiteSmoke;
        if(c is TextBox||c is ComboBox||c is NumericUpDown)c.BackColor=field;
        if(c is TextBox)((TextBox)(Control)c).BorderStyle=BorderStyle.FixedSingle;
        Button b=c as Button;
        if(b!=null){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=tile;b.Cursor=Cursors.Hand;}
        return c;
    }
    public Classic(){
        Text="Pranker Ultra • Блоки";Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(21,23,27);
        AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(880,612);
        FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
        Add(this,new Label(),"Pranker Ultra",19,12,300,42).Font=new Font(Font.FontFamily,21,FontStyle.Bold);
        Add(this,new Button(),"+  Новый блок",694,17,163,34).Click+=(s,e)=>Insert(0,"Привет!",0,1);
        Add(this,new Label(),"Быстрый ввод   ·   например, «скажи привет через 5 секунд 3 раза»",22,66,820,23).ForeColor=green;
        input=Add(this,new TextBox(),"",23,95,658,30);
        input.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Parse();}};
        Add(this,new Button(),"Добавить   ↵",694,91,163,33).Click+=(s,e)=>Parse();
        Add(this,new Label(),"Сценарий",21,146,170,28).Font=new Font(Font,FontStyle.Bold);
        Add(this,new Label(),"Тяни за номер блока, чтобы менять порядок. Пауза перед каждым повтором.",211,146,650,24).ForeColor=Color.Silver;
        stack=Add(this,new FlowLayoutPanel(),"",20,177,842,317);
        stack.AutoScroll=true;stack.WrapContents=false;stack.FlowDirection=FlowDirection.TopDown;
        status=Add(this,new Label(),"",21,506,840,31);status.AutoEllipsis=true;
        Add(this,new Button(),"Посмотреть BAT",23,545,192,45).Click+=(s,e)=>Generate(true);
        var save=Add(this,new Button(),"Сохранить сценарий в BAT",226,545,631,45);
        save.BackColor=green;save.ForeColor=Color.Black;save.Font=new Font(Font,FontStyle.Bold);
        save.Click+=(s,e)=>Generate(false);
        UpdateList();
    }
    void Error(string msg){status.ForeColor=Color.Salmon;status.Text=msg;}
    public void Parse(){
        try{
            string s=input.Text.Trim();
            int d=0,n=1;
            var repeat=Regex.Match(s,@"\s+(\d+)\s*(раза?|разов|[xх])$",RegexOptions.IgnoreCase);
            if(repeat.Success){n=int.Parse(repeat.Groups[1].Value);s=s.Substring(0,repeat.Index);}
            var wait=Regex.Match(s,@"\s+через\s+(\d+)\s*(?:с|сек|секунд[уы]?|мин|минут[уы]?)?$",RegexOptions.IgnoreCase);
            if(wait.Success){d=checked(int.Parse(wait.Groups[1].Value)*(wait.Value.ToLower().Contains("мин")?60:1));s=s.Substring(0,wait.Index);}
            var m=Regex.Match(s,@"^(скажи|сказать|озвучь|озвучка|сообщение|покажи|таймер|сигнал|матрица|youtube)(?:\s+|$)",RegexOptions.IgnoreCase);
            int i=0;
            if(m.Success){
                string word=m.Groups[1].Value.ToLowerInvariant();
                i=Array.IndexOf(new[]{"сообщение","озвучка","сигнал","матрица","таймер","youtube"},word);
                if(i<0)i=word=="покажи"?0:1;
                s=s.Substring(m.Length).Trim();
            }
            if(s.Length==0&&(i==0||i==1))throw new Exception("Напиши текст сообщения или фразу для озвучки.");
            if((i==2||i==3)&&s.Length>0)throw new Exception("Пример: сигнал через 2 секунды 3 раза");
            if(s.Length==0)s=defaults[i];
            Bat(ids[i],0,s,0,false);
            int before=stack.Controls.Count;Insert(i,s,d,n);if(stack.Controls.Count>before)input.Clear();
        }catch(Exception e){Error(e.Message);}
    }
    void UpdateList(){
        int n=0,total=0;
        foreach(Block b in stack.Controls){b.number.Text="⠿  "+(++n).ToString("00");total+=(int)b.count.Value;}
        status.ForeColor=Color.Silver;status.Text="Блоков: "+n+"     •     Выполнений: "+total+"     •     Q во время отсчёта остановит весь сценарий";
    }
    void MoveBlock(Block b,int to){
        if(to<0||to>=stack.Controls.Count)return;
        stack.Controls.SetChildIndex(b,to);UpdateList();stack.ScrollControlIntoView(b);
    }
    public void Insert(int i,string text,int d,int n){
        if(stack.Controls.Count>=30||d<0||d>3600||n<1||n>20||(i>=5&&n!=1)){
            Error("До 30 блоков, пауза 0–3600 с, повторы 1–20. YouTube и управление окнами и системой — однократно.");return;
        }
        var b=new Block{Size=new Size(810,94),Margin=new Padding(3,3,3,7),BackColor=Color.FromArgb(36,40,46)};
        var bar=Add(b,new Panel(),"",0,0,5,94);
        b.number=Add(b,new Label(),"",11,15,54,30);b.number.Cursor=Cursors.SizeAll;
        b.number.MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left)b.DoDragDrop(b,DragDropEffects.Move);};
        b.AllowDrop=true;
        b.DragEnter+=(s,e)=>{if(e.Data.GetDataPresent(typeof(Block)))e.Effect=DragDropEffects.Move;};
        b.DragDrop+=(s,e)=>{var from=e.Data.GetData(typeof(Block)) as Block;if(from!=null&&from.Parent==stack)MoveBlock(from,stack.Controls.GetChildIndex(b));};
        b.action=Add(b,new ComboBox(),"",67,12,154,29);b.action.DropDownStyle=ComboBoxStyle.DropDownList;b.action.Items.AddRange(labels);
        b.value=Add(b,new TextBox(),"",233,12,438,29);
        b.option=Add(b,new ComboBox(),"",233,12,438,29);b.option.DropDownStyle=ComboBoxStyle.DropDownList;
        Add(b,new Label(),"Через",67,57,58,25);
        b.delay=Add(b,new NumericUpDown(),"",126,54,78,27);b.delay.Maximum=3600;b.delay.Value=d;
        Add(b,new Label(),"сек.     Повторить",212,57,133,25);
        b.count=Add(b,new NumericUpDown(),"",347,54,65,27);b.count.Minimum=1;b.count.Maximum=20;
        Add(b,new Label(),"раз",420,57,50,24);
        Add(b,new Button(),"↑",686,11,34,29).Click+=(s,e)=>MoveBlock(b,stack.Controls.GetChildIndex(b)-1);
        Add(b,new Button(),"↓",725,11,34,29).Click+=(s,e)=>MoveBlock(b,stack.Controls.GetChildIndex(b)+1);
        Add(b,new Button(),"×",764,11,34,29).Click+=(s,e)=>{b.Dispose();UpdateList();};
        Add(b,new Button(),"Дублировать",686,52,112,30).Click+=(s,e)=>{
            if(stack.Controls.Count>=30){Error("Максимум 30 блоков");return;}
            Insert(b.action.SelectedIndex,b.value.Text,(int)b.delay.Value,(int)b.count.Value);
            var copy=(Block)stack.Controls[stack.Controls.Count-1];copy.option.SelectedIndex=b.option.SelectedIndex;MoveBlock(copy,stack.Controls.GetChildIndex(b)+1);
        };
        b.action.SelectedIndexChanged+=(s,e)=>{
            int j=b.action.SelectedIndex;
            bar.BackColor=b.number.ForeColor=ColorTranslator.FromHtml("#"+palette[j]);
            b.option.Visible=j>=6;b.value.Visible=j<6;b.value.ReadOnly=j==2||j==3;
            b.value.Text=j==2?"Системный звук":j==3?"Зелёный дождь на 8 секунд":defaults[j];
            b.option.Items.Clear();b.option.Items.AddRange(j==6?apps:actions);b.option.SelectedIndex=0;
            b.count.Enabled=j<5;if(j>=5)b.count.Value=1;UpdateList();
        };
        b.action.SelectedIndex=i;if(!b.value.ReadOnly)b.value.Text=text;
        b.count.Value=n;b.count.ValueChanged+=(s,e)=>UpdateList();
        stack.Controls.Add(b);stack.ScrollControlIntoView(b);UpdateList();
    }
    public static string Bat(int k,int opt,string text,int seconds,bool sound){
        string ps="Add-Type -AssemblyName System.Windows.Forms; ";
        if(k==0||k==2){
            string title=k==0?actions[opt]+" — компьютер":"Закрыть первое окно: "+apps[opt];
            ps+="if([Windows.Forms.MessageBox]::Show('"+title+"? Сохрани свою работу перед продолжением.','Pranker Ultra','YesNo','Question','Button2') -ne 'Yes'){exit}; ";
            if(k==0)ps+=new[]{"shutdown.exe /s /t 0","shutdown.exe /r /t 0","[Windows.Forms.Application]::SetSuspendState('Suspend',$false,$false)"}[opt];
            else ps+="$p=Get-Process -Name "+(opt==0?"notepad":"mspaint")+" -ErrorAction SilentlyContinue | Where-Object MainWindowHandle | Select-Object -First 1; if($p){$p.CloseMainWindow()}else{[Windows.Forms.MessageBox]::Show('Окно не найдено')}";
        }else if(k==1){
            var m=Regex.Match(text.Trim(),@"\Ahttps://(?:(?:www\.|m\.)?youtube\.com/(?:watch\?v=|shorts/)|youtu\.be/)([a-zA-Z0-9_-]{11})(?:[?&#][^\r\n]*)?\z");
            if(!m.Success)throw new Exception("Вставь ссылку на видео YouTube.");
            ps+="Start-Process 'https://www.youtube.com/watch?v="+m.Groups[1].Value+"'";
         }else if(k==7){
            ps+="[System.Media.SystemSounds]::Asterisk.Play(); Start-Sleep -Milliseconds 600";
        }else if(k==6){
            ps+="$end=(Get-Date).AddSeconds(8); while((Get-Date) -lt $end){Write-Host (-join (1..68 | ForEach-Object {Get-Random -Maximum 2})) -ForegroundColor Green; Start-Sleep -Milliseconds 45}";
        }else{
            if(String.IsNullOrWhiteSpace(text)||!Regex.IsMatch(text,@"\A[\p{L}\p{N} .,!?…:;_+—–-]{1,180}\z"))throw new Exception("Введи до 180 букв, цифр и простых знаков препинания.");
            ps+=k==4?"Add-Type -AssemblyName System.Speech; (New-Object System.Speech.Synthesis.SpeechSynthesizer).Speak('"+text+"')":"[Windows.Forms.MessageBox]::Show('"+text+"','Pranker Ultra','OK','"+(k==5?"Information":"Warning")+"')";
        }
        var b=new StringBuilder();
        if(seconds>0)b.AppendLine("for /L %%i in ("+seconds+",-1,1) do (\r\n  echo %%i ... [Q] отменить\r\n  choice /c QN /n /t 1 /d N >nul\r\n  if not errorlevel 2 exit /b\r\n  if errorlevel 3 exit /b\r\n)");
        b.AppendLine("powershell.exe -NoProfile -Command \""+(sound?"[System.Media.SystemSounds]::Asterisk.Play(); ":"")+ps+"\"");
        return b.ToString();
    }
    public string Compile(){
        if(stack.Controls.Count==0)throw new Exception("Сначала добавь блок.");
        var result=new StringBuilder("@echo off\r\nsetlocal\r\nchcp 65001 >nul\r\ntitle Pranker Ultra\r\n");
        int index=0,links=0;
        foreach(Block b in stack.Controls){
            index++;
            if(b.K==1&&++links>1)throw new Exception("Оставь одну ссылку YouTube на сценарий.");
            if(b.K==0&&index!=stack.Controls.Count)throw new Exception("Системное действие должно быть последним.");
            string step;
            try{step=Bat(b.K,b.option.SelectedIndex,b.value.Text,(int)b.delay.Value,false);}
            catch(Exception e){throw new Exception("Блок "+index+": "+e.Message);}
            result.AppendLine("echo ["+index+"/"+stack.Controls.Count+"] "+types[b.K]);
            result.AppendLine("for /L %%r in (1,1,"+b.count.Value+") do (");
            result.Append(step);
            result.AppendLine("if errorlevel 1 exit /b 1\r\n)");
        }
        return result.ToString();
    }
    void Generate(bool preview){
        try{
            string content=Compile();
            if(preview){
                using(var f=new Form{Text="Просмотр BAT • без запуска",Size=new Size(780,480),StartPosition=FormStartPosition.CenterParent}){
                    f.Controls.Add(new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,Text=content,Font=new Font("Consolas",11),BackColor=field,ForeColor=Color.White});f.ShowDialog(this);
                }return;
            }
            using(var dlg=new SaveFileDialog{Filter="Сценарий Windows (*.bat)|*.bat",FileName="surprise.bat",DefaultExt="bat",OverwritePrompt=true}){
                if(dlg.ShowDialog(this)!=DialogResult.OK)return;
                if(!dlg.FileName.EndsWith(".bat",StringComparison.OrdinalIgnoreCase))throw new Exception("Нужно расширение .bat");
                File.WriteAllText(dlg.FileName,content,new UTF8Encoding(false));status.ForeColor=green;status.Text="Готово   "+dlg.FileName;
            }
        }catch(Exception e){Error(e.Message);}
    }
    [STAThread] static void Main(){
        Application.EnableVisualStyles();Application.Run(new Classic());
    }
}
