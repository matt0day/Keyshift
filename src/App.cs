using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Microsoft.Win32;

partial class LayoutSwitch {
    static readonly string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Keyshift");
    static readonly string devices=Path.Combine(folder,"devices.txt");
    static readonly string rules=Path.Combine(folder,"rules.txt");
    const string run=@"Software\Microsoft\Windows\CurrentVersion\Run";
    static string command="\""+Application.ExecutablePath+"\" --tray";
    string laptop="",external="",candidate="";
    string[] prefixes=new string[0];
    bool learning;
    Dashboard panel;
    static bool Startup {
        get { return (string)Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"Keyshift","")==command; }
        set {
            using(var key=Registry.CurrentUser.CreateSubKey(run)) {
                if(value) key.SetValue("Keyshift",command);
                else if(Startup) key.DeleteValue("Keyshift",false);
            }
        }
    }
    void LoadDevices() {
        if(File.Exists(devices)) {
            var ids=File.ReadAllLines(devices);
            if(ids.Length==2 && ids[0]!=ids[1]) { laptop=ids[0]; external=ids[1]; }
        }
        if(File.Exists(rules)) prefixes=File.ReadAllLines(rules);
        CacheDevices();
    }
    IntPtr LayoutFor(string id) {
        if(String.IsNullOrEmpty(id)) return IntPtr.Zero;
        if(id==laptop) return pt;
        if(id==external) return us;
        foreach(var rule in prefixes) {
            var parts=rule.Split('|');
            if(parts.Length==2 && parts[1].Length>0 && id.StartsWith(parts[1],StringComparison.OrdinalIgnoreCase))
                return parts[0]=="PT"?pt:parts[0]=="US"?us:IntPtr.Zero;
        }
        if(id.StartsWith(@"\\?\ACPI#",StringComparison.OrdinalIgnoreCase)) return pt;
        return id.StartsWith(@"\\?\HID#",StringComparison.OrdinalIgnoreCase)?us:IntPtr.Zero;
    }
    void UpdateStatus(string s) {
        if(learning || paused || tray==null) return;
        tray.Text="Keyshift  /  "+s;
        panel.Status=s; panel.Invalidate();
    }
    void Toggle() {
        if(learning) return;
        paused=!paused;
        verify.Stop();
        panel.EnabledSwitch=!paused;
        panel.Status=paused?"Paused":"Ready";
        tray.Text="Keyshift  /  "+panel.Status;
        panel.Invalidate();
    }
    void Setup() {
        candidate="";
        learning=!learning;
        panel.SetupMode=learning;
        panel.Status=learning?"Tap a key on the laptop":paused?"Paused":"Ready";
        panel.Invalidate();
    }
    void Learn(IntPtr device) {
        if(device==IntPtr.Zero || GetForegroundWindow()!=panel.Handle) return;
        string id=Name(device);
        if(id=="") return;
        if(candidate=="") {candidate=id; panel.Status="Tap a key on the external keyboard"; panel.Invalidate(); return;}
        if(candidate==id) return;
        try {
            Directory.CreateDirectory(folder);
            File.WriteAllLines(devices,new[]{candidate,id});
            LoadDevices(); Setup();
            UpdateStatus("Keyboards paired");
        } catch(Exception e) { Setup(); MessageBox.Show(e.Message,"Keyshift"); }
    }
    void ShowTray(bool hidden) {
        var icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        panel=new Dashboard { Icon=icon, Launch=Startup };
        panel.ActionClicked=delegate(int action) {
            if(action==0) Toggle();
            if(action==1) {
                try { Startup=!Startup; panel.Launch=Startup; panel.Invalidate(); }
                catch(Exception e){MessageBox.Show(e.Message,"Keyshift");}
            }
            if(action==2) Setup();
            if(action==3) panel.Close();
        };
        panel.FormClosing+=delegate(object sender,FormClosingEventArgs e) {
            if(e.CloseReason==CloseReason.UserClosing) {e.Cancel=true; if(learning) Setup(); panel.Hide();}
        };
        EventHandler show=delegate {panel.Show(); panel.Activate();};
        var menu=new ContextMenuStrip();
        menu.Items.Add("Open Keyshift",null,show);
        menu.Items.Add("Pause / resume",null,delegate {Toggle();});
        menu.Items.Add("Exit",null,delegate {Application.ExitThread();});
        tray=new NotifyIcon {Icon=icon,Text="Keyshift",Visible=true,ContextMenuStrip=menu};
        tray.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left) show(null,null);};
        if(!hidden || laptop=="") show(null,null);
        if(laptop=="") Setup();
        var timer=new System.Windows.Forms.Timer {Interval=300};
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
                if(pt==IntPtr.Zero || us==IntPtr.Zero) throw new Exception("Enable Portuguese (Portugal) and US keyboards in Windows Settings, then reopen Keyshift.");
                var app=new LayoutSwitch();
                app.LoadDevices();
                try { app.ShowTray(hidden); Application.Run(); }
                finally {app.tray.Dispose();app.panel.Dispose();app.DestroyHandle();}
            }
            return 0;
        } catch(Exception e) { MessageBox.Show(e.Message,"Keyshift");return 1; }
    }
}
