using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Collections.Generic;
using Microsoft.Win32;

[assembly:System.Reflection.AssemblyVersion("2.0.0.0")]
[assembly:System.Reflection.AssemblyProduct("Keyshift")]
[assembly:System.Reflection.AssemblyDescription("Per-keyboard layouts for Windows")]

partial class LayoutSwitch {
    const string run=@"Software\Microsoft\Windows\CurrentVersion\Run";
    static string command="\""+Application.ExecutablePath+"\" --tray";
    Dashboard panel;
    Editor editor;
    static bool Startup {
        get { return (string)Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"Keyshift","")==command; }
        set {
            using(var key=Registry.CurrentUser.CreateSubKey(run)) {
                if(value) key.SetValue("Keyshift",command);
                else if(Startup) key.DeleteValue("Keyshift",false);
            }
        }
    }
    void UpdateStatus(string s) {
        if(editor!=null || paused || tray==null) return;
        var id=Name(lastDevice);
        var a=entries.Find(x=>x.Device==id);
        string text=s=="Switch failed"?s:(a==null?"Active":a.Name)+"   /   "+s;
        if(panel.Status.Text==text) return;
        panel.Status.Text=text;
        tray.Text="Keyshift  /  "+text.Substring(0,Math.Min(48,text.Length));
        panel.ActiveDevice=id;
        panel.List.Invalidate();
    }
    void Reload(int index) {
        verify.Stop();
        FindLayouts(false);
        LoadDevices();
        panel.Render(entries,index);
        tray.Text="Keyshift";
    }
    void Change(int action) {
        if(editor!=null) return;
        try {
            int index=panel.List.SelectedIndex;
            if(action==0) {
                paused=!panel.Automatic.Checked;
                verify.Stop();
                tray.Text=paused?"Keyshift paused":"Keyshift";
                panel.Render(entries,index);
                return;
            }
            if(action==1) {Startup=panel.Launch.Checked; return;}
            if(action==2) {Reload(index);return;}
            if(action==3) {System.Diagnostics.Process.Start("ms-settings:regionlanguage");return;}
            var next=new List<Assignment>(entries);
            if(action==4) {
                if(index<0 || MessageBox.Show(panel,"Remove this keyboard assignment?","Keyshift",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
                next.RemoveAt(index);
            } else {
                verify.Stop();
                if(action==5) index=-1;
                using(var dialog=new Editor(index<0?null:entries[index],choices,entries)) {
                    editor=dialog;
                    try {
                        if(dialog.ShowDialog(panel)!=DialogResult.OK) return;
                        if(index<0) {index=next.Count;next.Add(dialog.Result);}
                        else next[index]=dialog.Result;
                    } finally {editor=null;}
                }
            }
            Save(next);
            Reload(index);
        } catch(Exception e) {
            if(action==1) panel.ResetLaunch(Startup);
            MessageBox.Show(panel,e.Message,"Keyshift");
        }
    }
    void ShowTray(bool hidden) {
        var icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        panel=new Dashboard { Icon=icon };
        panel.ResetLaunch(Startup);
        panel.Render(entries,0);
        panel.ActionClicked=Change;
        panel.FormClosing+=delegate(object sender,FormClosingEventArgs e) {
            if(e.CloseReason==CloseReason.UserClosing) {e.Cancel=true; panel.Hide();}
        };
        EventHandler show=delegate {
            if(editor!=null){editor.Activate();return;}
            panel.Show();panel.WindowState=FormWindowState.Normal;panel.Activate();
        };
        var menu=new ContextMenuStrip();
        menu.Items.Add("Open Keyshift",null,show);
        menu.Items.Add("Pause / resume",null,delegate {if(editor==null) panel.Automatic.Checked=!panel.Automatic.Checked;});
        menu.Items.Add("View releases on GitHub",null,delegate {
            try {System.Diagnostics.Process.Start("https://github.com/matt0day/Keyshift/releases/latest");}
            catch(Exception e){MessageBox.Show(e.Message,"Keyshift");}
        });
        menu.Items.Add("Exit",null,delegate {Application.ExitThread();});
        tray=new NotifyIcon {Icon=icon,Text="Keyshift",Visible=true,ContextMenuStrip=menu};
        tray.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left) show(null,null);};
        if(!hidden || entries.Count==0) show(null,null);
        var timer=new System.Windows.Forms.Timer {Interval=350};
        timer.Tick+=delegate {if(signal.WaitOne(0)) show(null,null);};
        timer.Start();
        panel.Disposed+=delegate {timer.Dispose();};
    }
    static EventWaitHandle signal;
    [STAThread] static int Main(string[] args) {
        Application.EnableVisualStyles();
        bool hidden=Array.IndexOf(args,"--tray")>=0;
        try {
            bool first;
            using(var mutex=new Mutex(true,@"Local\Keyshift.PT.US",out first))
            using(signal=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\Keyshift.Show")) {
                if(!first) {if(!hidden) signal.Set();return 0;}
                FindLayouts(false);
                var app=new LayoutSwitch();
                app.LoadDevices();
                try { app.ShowTray(hidden); Application.Run(); }
                finally {
                    if(app.tray!=null) app.tray.Dispose();
                    if(app.panel!=null) app.panel.Dispose();
                    app.DestroyHandle();
                }
            }
            return 0;
        } catch(Exception e) { MessageBox.Show(e.Message,"Keyshift");return 1; }
    }
}
