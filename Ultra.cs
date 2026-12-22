using System;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
class Ultra {
 [STAThread] public static void Main(){
  try {
   string edge=null;
   foreach(var root in new[]{Environment.SpecialFolder.ProgramFilesX86,Environment.SpecialFolder.ProgramFiles,Environment.SpecialFolder.LocalApplicationData}){
    var p=Path.Combine(Environment.GetFolderPath(root),@"Microsoft\Edge\Application\msedge.exe");
    if(File.Exists(p)){edge=p;break;}
   }
   if(edge==null) throw new Exception("Microsoft Edge required");
   string dir=Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PrankerUltra")).FullName;
   var file=Path.Combine(dir,"studio.html");
   using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("studio"))
   using(var output=File.Create(file)) input.CopyTo(output);
   Process.Start(edge,"--app=\""+new Uri(file).AbsoluteUri+"\"");
  } catch(Exception e){MessageBox.Show(e.Message,"Pranker Ultra");}
 }
}
