using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Runtime.InteropServices;
class Shade : Form {
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 protected override CreateParams CreateParams {get {var p=base.CreateParams;p.ExStyle|=0x080800A0;return p;}}
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override void OnFormClosing(FormClosingEventArgs e){
 if(e.CloseReason==CloseReason.UserClosing && !exiting)e.Cancel=true;
 base.OnFormClosing(e);
 }
 bool exiting;
 [STAThread] static void Main(){
 bool first;
 using(var mutex=new Mutex(true,@"Local\ScreenDimmer_4172",out first)){
 if(!first)return;
 SetProcessDPIAware();
 Application.EnableVisualStyles();
 using(var f=new Shade())
 using(var tray=new NotifyIcon())
 using(var menu=new ContextMenuStrip()){
 f.FormBorderStyle=FormBorderStyle.None;
 f.StartPosition=FormStartPosition.Manual;
 f.Bounds=Screen.PrimaryScreen.Bounds;
 f.BackColor=Color.Black;
 f.ShowInTaskbar=false;
 f.TopMost=true;
 tray.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 tray.ContextMenuStrip=menu;
 menu.Items.Add("Dimming level").Enabled=false;
 foreach(int level in new[]{0,10,15,20,25,30,35,40,45,50,55,60,65,70,75,80}){
 var item=new ToolStripMenuItem(level+"%");
 item.Click+=delegate{
 foreach(ToolStripItem other in menu.Items) if(other is ToolStripMenuItem)((ToolStripMenuItem)other).Checked=other==item;
 f.Opacity=level/100.0;
 tray.Text="Screen Dimmer - "+level+"% - Right-click for options";
 };
 menu.Items.Add(item);
 if(level==40)item.PerformClick();
 }
 menu.Items.Add(new ToolStripSeparator());
 menu.Items.Add("Exit",null,delegate{f.exiting=true;f.Close();});
 tray.Visible=true;
 Application.Run(f);
 }
 }
 }
}
