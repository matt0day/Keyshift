using System;
using System.Windows.Forms;
class Target : Form {
    protected override void WndProc(ref Message m) {
        if(m.Msg==0x102) {
            Console.WriteLine("U+"+m.WParam.ToInt32().ToString("X4"));
            using(var ack=System.Threading.EventWaitHandle.OpenExisting("Keyshift.Test."+Handle.ToInt64())) ack.Set();
        }
        base.WndProc(ref m);
    }
    [STAThread] static void Main() {
        using(var f=new Target()){
            Console.WriteLine(f.Handle.ToInt64());
            var t=new Timer { Interval=90000 };
            t.Tick+=delegate {Application.ExitThread();}; t.Start();
            Application.Run();
        }
    }
}
