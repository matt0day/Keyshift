using System;
partial class LayoutSwitch {
    [STAThread] public static int TestMain(string[] args) {
        System.Windows.Forms.Application.EnableVisualStyles();
        FindLayouts(false);
        if(us==IntPtr.Zero || pt==IntPtr.Zero) throw new Exception("Install both layouts first.");
        var app=new LayoutSwitch();
        app.ProfileTests();
        app.entries.Clear();
        app.entries.Add(new Assignment {Device="builtin",Name="Laptop",Layout=Legacy("00000816")});
        app.entries.Add(new Assignment {Device="wireless",Name="Desk",Layout=Legacy("00000409")});
        app.prefixes=new[]{"IGNORE|mouse","PT|internal"};
        string[] ids={"wireless","builtin","mouse","wireless","internal","wireless","builtin","wireless"};
        var win=new IntPtr(long.Parse(args[0]));
        using(var ack=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,"Keyshift.Test."+args[0]))
        for(int i=0;i<ids.Length;i++) {
            var handle=new IntPtr(i+1);
            app.cache[handle]=app.LayoutFor(ids[i]);
            app.Route(handle,win);
            var expected=ids[i]=="wireless"?us:pt;
            if(app.thread==0 || GetKeyboardLayout(app.thread)!=expected) return 1;
            var vk=MapVirtualKeyEx(0x27,1,expected);
            if(!PostMessage(win,0x100,new IntPtr(vk),new IntPtr(0x270001))) return 2;
            // Wait for WM_CHAR before switching the target thread to the next layout.
            if(!ack.WaitOne(5000)) return 3;
        }
        app.DestroyHandle();
        return 0;
    }
}
class TestProgram {
    [STAThread] static int Main(string[] args) {return LayoutSwitch.TestMain(args);}
}
