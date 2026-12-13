using System;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Threading;
using Microsoft.Win32;

partial class LayoutSwitch : NativeWindow {
    [StructLayout(LayoutKind.Sequential)]
    struct Device { public IntPtr handle; public uint type; }
    [StructLayout(LayoutKind.Sequential)]
    struct Registration { public ushort page, usage; public uint flags; public IntPtr target; }
    [StructLayout(LayoutKind.Sequential)]
    struct Header { public uint type, size; public IntPtr device, param; }
    [DllImport("user32")] static extern uint GetRawInputDeviceList([Out] Device[] devices, ref uint n, int size);
    [DllImport("user32",CharSet=CharSet.Unicode)] static extern uint GetRawInputDeviceInfo(IntPtr device,uint cmd,StringBuilder name,ref uint length);
    [DllImport("user32")] static extern uint GetRawInputData(IntPtr input,uint cmd,out Header header,ref uint size,uint headerSize);
    [DllImport("user32")] static extern bool RegisterRawInputDevices(Registration[] list,uint count,int size);
    [DllImport("user32")] static extern int GetKeyboardLayoutList(int n,[Out] IntPtr[] layouts);
    [DllImport("user32")] static extern IntPtr GetKeyboardLayout(uint thread);
    [DllImport("user32")] static extern IntPtr ActivateKeyboardLayout(IntPtr layout,uint flags);
    [DllImport("user32",CharSet=CharSet.Unicode)] static extern bool GetKeyboardLayoutName(StringBuilder name);
    [DllImport("user32")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32")] static extern uint GetWindowThreadProcessId(IntPtr window,IntPtr pid);
    [DllImport("user32")] static extern bool PostMessage(IntPtr window,uint msg,IntPtr wp,IntPtr lp);
    static IntPtr pt,us;
    static string Name(IntPtr device) {
        uint n=0;
        GetRawInputDeviceInfo(device,0x20000007,null,ref n);
        if(n==0 || n>32768) return "";
        var s=new StringBuilder((int)n);
        return GetRawInputDeviceInfo(device,0x20000007,s,ref n)==uint.MaxValue ? "" : s.ToString();
    }
    static void FindLayouts(bool report) {
        choices.Clear(); pt=us=IntPtr.Zero;
        var old=GetKeyboardLayout(0);
        var list=new IntPtr[GetKeyboardLayoutList(0,null)];
        int n=GetKeyboardLayoutList(list.Length,list);
        try {
            for(int i=0;i<n;i++) {
                if(ActivateKeyboardLayout(list[i],0)==IntPtr.Zero) continue;
                var s=new StringBuilder(9);
                if(!GetKeyboardLayoutName(s)) continue;
                string id=s.ToString();
                string real=(string)Registry.GetValue(@"HKEY_CURRENT_USER\Keyboard Layout\Substitutes",id,id) ?? id;
                if(report) Console.WriteLine("{0:X} {1} {2}",list[i].ToInt64(),id,real);
                RegisterLayout(real,list[i]);
                if(real=="00000816") pt=list[i];
                if(real=="00000409") us=list[i];
            }
        } finally { ActivateKeyboardLayout(old,0); }
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Gui { public int size,flags; public IntPtr active,focus,capture,menu,move,caret; public Rectangle rect; }
    [DllImport("user32")] static extern bool GetGUIThreadInfo(uint thread,ref Gui info);
    [DllImport("user32")] static extern uint MapVirtualKeyEx(uint code,uint mode,IntPtr hkl);
    NotifyIcon tray;
    bool paused;
    IntPtr target,desired,lastDevice;
    uint thread;
    bool retry;
    System.Windows.Forms.Timer verify=new System.Windows.Forms.Timer {Interval=130};

    LayoutSwitch() {
        CreateHandle(new CreateParams { Caption="KeyboardLayouts", Parent=new IntPtr(-3) });
        var r=new Registration { page=1, usage=6, flags=0x2100, target=Handle };
        if(!RegisterRawInputDevices(new[]{r},1,Marshal.SizeOf(typeof(Registration))))
            throw new Exception("Windows could not register keyboard notifications.");
        verify.Tick+=delegate {
            verify.Stop();
            if(paused || thread==0 || target!=GetForegroundWindow()) return;
            var actual=GetKeyboardLayout(thread);
            if(actual!=desired && retry) {
                retry=false;
                PostMessage(target,0x50,IntPtr.Zero,desired);
                verify.Start(); return;
            }
            UpdateStatus(actual==desired ? LabelFor(actual) : "Switch failed");
        };
    }
    [DllImport("user32")] static extern IntPtr SendMessageTimeout(IntPtr w,uint msg,IntPtr wp,IntPtr lp,uint flags,uint timeout,out IntPtr result);
    readonly System.Collections.Generic.Dictionary<IntPtr,IntPtr> cache=new System.Collections.Generic.Dictionary<IntPtr,IntPtr>();
    void CacheDevices() {
        cache.Clear();
        uint count=0;
        int size=Marshal.SizeOf(typeof(Device));
        GetRawInputDeviceList(null,ref count,size);
        var devices=new Device[count];
        uint n=GetRawInputDeviceList(devices,ref count,size);
        if(n<=count) for(int i=0;i<n;i++) if(devices[i].type==1) cache[devices[i].handle]=LayoutFor(Name(devices[i].handle));
    }
    void Route(IntPtr device,IntPtr window) {
        if(paused || device==IntPtr.Zero || window==IntPtr.Zero) return;
        IntPtr layout; if(!cache.TryGetValue(device,out layout)) cache[device]=layout=LayoutFor(Name(device));
        if(layout==IntPtr.Zero) return;
        lastDevice=device;
        desired=layout;
        target=window;
        var gui=new Gui {size=Marshal.SizeOf(typeof(Gui))};
        var focus=GetGUIThreadInfo(0,ref gui) && gui.focus!=IntPtr.Zero && gui.active==window ? gui.focus:window;
        thread=GetWindowThreadProcessId(focus,IntPtr.Zero);
        if(thread==0) return;
        verify.Stop();
        retry=focus!=window;
        if(GetKeyboardLayout(thread)!=desired) {
            IntPtr result;
            if(SendMessageTimeout(focus,0x50,IntPtr.Zero,desired,0x23,40,out result)==IntPtr.Zero || GetKeyboardLayout(thread)!=desired)
                PostMessage(window,0x50,IntPtr.Zero,desired);
        }
        verify.Start();
    }
    protected override void WndProc(ref Message m) {
        if(m.Msg==0xFE && cache!=null) cache.Remove(m.LParam);
        if(m.Msg==0xFF && (!paused || editor!=null)) {
            Header h;
            uint hs=(uint)Marshal.SizeOf(typeof(Header)),size=hs;
            if(GetRawInputData(m.LParam,0x10000005,out h,ref size,hs)!=uint.MaxValue && h.type==1) {
                if(editor!=null) {
                    if(editor.Capturing && DateTime.UtcNow>=editor.ListenAfter && h.device!=IntPtr.Zero && GetForegroundWindow()==editor.Handle)
                        editor.CaptureDevice(Name(h.device));
                } else Route(h.device,GetForegroundWindow());
            }
        }
        base.WndProc(ref m);
    }
}
