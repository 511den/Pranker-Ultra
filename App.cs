using System;
using System.Drawing;
using System.Windows.Forms;

class App : Form {
    readonly Form[] pages={new Classic(),new Blocks()};
    readonly Button[] tabs=new Button[2];
    public App(){
        Font=new Font("Segoe UI",10,FontStyle.Bold);
        BackColor=Color.FromArgb(21,23,27);
        AutoScaleMode=AutoScaleMode.None;
        FormBorderStyle=FormBorderStyle.FixedSingle;
        StartPosition=FormStartPosition.CenterScreen;
        MaximizeBox=false;
        for(int i=0;i<2;i++){
            int index=i;
            var tab=tabs[i]=new Button{Text=i==0?"Классика":"Блоки",FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
            tab.FlatAppearance.BorderSize=0;
            tab.SetBounds(262+i*135,17,130,34);
            tab.Click+=(s,e)=>Switch(index);
            Controls.Add(tab);
            var page=pages[i];
            page.TopLevel=false;
            page.FormBorderStyle=FormBorderStyle.None;
            page.ClientSize=i==0?new Size(834,581):new Size(880,612);
            Controls.Add(page);
        }
        Switch(0);
    }
    public void Switch(int index){
        SuspendLayout();
        for(int i=0;i<2;i++){
            tabs[i].BackColor=i==index?Color.FromArgb(23,82,62):Color.FromArgb(52,57,65);
            tabs[i].ForeColor=i==index?Color.FromArgb(77,235,164):Color.WhiteSmoke;
            pages[i].Visible=i==index;
            pages[index].Controls.Add(tabs[i]);
            tabs[i].BringToFront();
        }
        Text=pages[index].Text;
        ClientSize=pages[index].ClientSize;
        ResumeLayout();
    }
    [STAThread] static void Main(){
        Application.EnableVisualStyles();
        Application.Run(new App());
    }
}
