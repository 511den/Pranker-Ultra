using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;

class Classic : Form {
    static readonly Color green=Color.FromArgb(77,235,164), field=Color.FromArgb(25,28,33),tile=Color.FromArgb(52,57,65);
    static readonly string[] types={"Система","YouTube","Закрытие окна","Сообщение","Озвучка","Таймер","Матрица"};
    static readonly string[] actions={"Выключить","Перезагрузить","Сон"};
    static readonly string[] apps={"Блокнот","Paint"};
    const string video="https://www.youtube.com/watch?v=dQw4w9WgXcQ";
    int kind=1;
    ComboBox option;
    TextBox value,file,folder;
    NumericUpDown delay;
    Label prompt,status;
    CheckBox beep;
    string[] values={"",video,"","Это был пранк!","Привет, я твой компьютер.","Время вышло!",""};
    static T Put<T>(Control parent,T c,string text,int x,int y,int w,int h) where T:Control {
        c.Text=text; c.SetBounds(x,y,w,h);parent.Controls.Add(c);
        c.ForeColor=Color.WhiteSmoke;
        if(c is TextBox || c is ComboBox || c is NumericUpDown)c.BackColor=field;
        Button b=c as Button;
        if(c is TextBox)((TextBox)(Control)c).BorderStyle=BorderStyle.FixedSingle;
        if(b!=null){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=tile;b.Cursor=Cursors.Hand;}
        return c;
    }
    Panel Section(string text,int y,int height){
        Panel p=Put(this,new Panel(),"",22,y,790,height);
        p.BackColor=Color.FromArgb(36,40,46);
        var title=Put(p,new Label(),text,16,10,380,24);
        title.ForeColor=green;title.Font=new Font(Font,FontStyle.Bold);return p;
    }
    public Classic(){
        Text="Pranker Ultra • BAT";Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(21,23,27);
        ClientSize=new Size(834,581);StartPosition=FormStartPosition.CenterScreen;
        AutoScroll=true;AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);
        FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        Put(this,new Label(),"Pranker",17,13,120,42).Font=new Font("Segoe UI",21,FontStyle.Bold);
        var ultra=Put(this,new Label(),"Ultra",135,13,120,42);
        ultra.Font=new Font("Segoe UI",21,FontStyle.Bold);ultra.ForeColor=green;
        Put(this,new Button(),"Визуальный редактор",618,17,194,34).Click+=(s,e)=>Ultra.Main();
        Panel p=Section("Тип пранка",69,83);
        int x=16;
        int[] widths={96,97,145,116,94,86,100};
        for(int i=0;i<types.Length;i++){
            int n=i;var r=Put(p,new RadioButton(),types[i],x,36,widths[i],34);
            r.Appearance=Appearance.Button;r.TextAlign=ContentAlignment.MiddleCenter;
            r.FlatStyle=FlatStyle.Flat;r.FlatAppearance.BorderSize=0;r.Cursor=Cursors.Hand;
            r.BackColor=tile;r.FlatAppearance.CheckedBackColor=Color.FromArgb(23,82,62);
            r.Checked=i==kind;x+=widths[i]+4;
            r.ForeColor=r.Checked?green:Color.WhiteSmoke;
            r.CheckedChanged+=(s,e)=>{r.ForeColor=r.Checked?green:Color.WhiteSmoke;if(r.Checked){values[kind]=value.Text;kind=n;RefreshFields();}};
        }
        p=Section("Параметры",165,151);
        prompt=Put(p,new Label(),"",15,47,135,27);
        value=Put(p,new TextBox(),"",152,44,615,28);
        option=Put(p,new ComboBox(),"",152,44,333,28);option.DropDownStyle=ComboBoxStyle.DropDownList;
        Put(p,new Label(),"Задержка, сек",15,92,135,26);
        delay=Put(p,new NumericUpDown(),"",152,89,90,28);delay.Maximum=3600;delay.Value=5;
        foreach(int n in new[]{0,5,15,30,60}){
            var quick=Put(p,new Button(),n==0?"Сразу":n+" с",252+Array.IndexOf(new[]{0,5,15,30,60},n)*65,87,60,30);
            quick.Click+=(s,e)=>delay.Value=n;
            Action highlight=()=>{quick.ForeColor=delay.Value==n?green:Color.WhiteSmoke;quick.BackColor=delay.Value==n?Color.FromArgb(23,82,62):tile;};
            delay.ValueChanged+=(s,e)=>highlight();highlight();
        }
        beep=Put(p,new CheckBox(),"Звуковой сигнал",591,89,180,28);
        Put(p,new Label(),"Q отменяет отсчёт. Системные действия требуют подтверждения.",152,122,615,23).ForeColor=Color.Silver;
        p=Section("Сохранение",329,133);
        Put(p,new Label(),"Имя файла",15,45,130,25);
        file=Put(p,new TextBox(),"surprise.bat",152,42,615,28);
        Put(p,new Label(),"Папка",15,89,130,26);
        folder=Put(p,new TextBox(),Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),152,86,498,28);
        Put(p,new Button(),"Обзор…",662,83,105,31).Click+=(s,e)=>{
            using(var d=new FolderBrowserDialog()){d.SelectedPath=folder.Text;if(d.ShowDialog()==DialogResult.OK)folder.Text=d.SelectedPath;}
        };
        Put(this,new Button(),"Посмотреть BAT",22,480,172,49).Click+=(s,e)=>Generate(true);
        var make=Put(this,new Button(),"Создать пранк",206,480,606,49);
        make.BackColor=green;make.ForeColor=Color.Black;make.Font=new Font(Font,FontStyle.Bold);
        make.Click+=(s,e)=>Generate(false);
        status=Put(this,new Label(),"",22,541,790,34);status.AutoEllipsis=true;
        RefreshFields();
    }
    void RefreshFields(){
        prompt.Text=new[]{"Действие","Ссылка","Приложение","Текст","Фраза","В конце","Эффект"}[kind];
        status.Text="";value.Text=values[kind];value.Visible=kind!=0&&kind!=2&&kind!=6;
        option.Visible=!value.Visible;option.Items.Clear();
        option.Items.AddRange(kind==0?actions:kind==2?apps:new[]{"Зелёный дождь • 8 секунд"});option.SelectedIndex=0;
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
        }else if(k==6){
            ps+="$end=(Get-Date).AddSeconds(8); while((Get-Date) -lt $end){Write-Host (-join (1..68 | ForEach-Object {Get-Random -Maximum 2})) -ForegroundColor Green; Start-Sleep -Milliseconds 45}";
        }else{
            if(String.IsNullOrWhiteSpace(text)||!Regex.IsMatch(text,@"\A[\p{L}\p{N} .,!?…:;_+—–-]{1,180}\z"))throw new Exception("Введи до 180 букв, цифр и простых знаков препинания.");
            ps+=k==4?"Add-Type -AssemblyName System.Speech; (New-Object System.Speech.Synthesis.SpeechSynthesizer).Speak('"+text+"')":"[Windows.Forms.MessageBox]::Show('"+text+"','Pranker Ultra','OK','"+(k==5?"Information":"Warning")+"')";
        }
        var b=new StringBuilder("@echo off\r\nsetlocal\r\nchcp 65001 >nul\r\ntitle Pranker Ultra\r\n");
        b.AppendLine("echo Pranker Ultra - "+types[k]);
        if(seconds>0)b.AppendLine("for /L %%i in ("+seconds+",-1,1) do (\r\n  echo %%i ... [Q] отменить\r\n  choice /c QN /n /t 1 /d N >nul\r\n  if not errorlevel 2 exit /b\r\n  if errorlevel 3 exit /b\r\n)");
        b.AppendLine("powershell.exe -NoProfile -Command \""+(sound?"[System.Media.SystemSounds]::Asterisk.Play(); ":"")+ps+"\"");
        return b.ToString();
    }
    void Generate(bool preview){
        try{
            string content=Bat(kind,option.SelectedIndex,value.Text,(int)delay.Value,beep.Checked);
            if(preview){
                using(var f=new Form{Text="Просмотр BAT • без запуска",Size=new Size(740,480),StartPosition=FormStartPosition.CenterParent}){
                    f.Controls.Add(new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,Text=content,Font=new Font("Consolas",11),BackColor=field,ForeColor=Color.White});f.ShowDialog(this);
                }return;
            }
            string name=file.Text.Trim();
            if(!Regex.IsMatch(name,@"\A[\p{L}\p{N}_ -]+(?:\.[bB][aA][tT])?\z"))throw new Exception("Укажи имя файла без пути и спецсимволов.");
            if(!name.EndsWith(".bat",StringComparison.OrdinalIgnoreCase))name+=".bat";
            if(!Directory.Exists(folder.Text))throw new Exception("Выбери папку для сохранения.");
            string path=Path.Combine(folder.Text,name);
            if(File.Exists(path)&&MessageBox.Show("Заменить "+path+"?","Pranker Ultra",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            File.WriteAllText(path,content,new UTF8Encoding(false));status.ForeColor=green;status.Text="Готово   "+path;
        }catch(Exception e){status.ForeColor=Color.Salmon;status.Text=e.Message;}
    }
    [STAThread] static void Main(){
        Application.EnableVisualStyles();Application.Run(new Classic());
    }
}
