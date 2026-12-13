using System;
using System.IO;
using System.Windows.Forms;
using System.Linq;
partial class LayoutSwitch {
    static void Check(bool value,string label) {if(!value) throw new Exception(label);}
    void ProfileTests() {
        string previous=folder;
        folder=Path.Combine(Path.GetTempPath(),"Keyshift.Tests."+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try {
            File.WriteAllLines(Path.Combine(folder,"devices.txt"),new[]{"a","b"});
            LoadDevices();
            Check(entries.Count==2 && LayoutFor("a")==pt && LayoutFor("b")==us,"v1 migration");
            Check(LayoutFor(@"\\?\HID#Unknown")==IntPtr.Zero,"Unpaired device");
            var original=choices.ToArray();
            choices.Clear();
            choices.Add(new Choice {Title="French",Id="040C:0000040C",Handle=new IntPtr(33)});
            choices.Add(new Choice {Title="German",Id="0407:00000407",Handle=new IntPtr(44)});
            Check(LayoutFor("a")==IntPtr.Zero,"Missing layout");
            var edit=new Editor(null,choices,entries);
            using(edit) {
                edit.Show(); Application.DoEvents();
                edit.CaptureDevice("c");
                var save=edit.Controls.OfType<Button>().Single(b=>b.Text=="Save");
                Check(!save.Enabled,"Require selection");
                edit.Controls.OfType<ComboBox>().Single().SelectedIndex=0;
                edit.Controls.OfType<TextBox>().Single().Text="Bureau";
                save.PerformClick();
                Check(edit.Result.Device=="c","Pair third device");
                entries.Add(edit.Result);
            }
            Save(entries);LoadDevices();
            Check(entries.Count==3 && LayoutFor("c").ToInt32()==33,"Profile persistence");
            using(var form=new Editor(entries[2],choices,entries)) {
                form.Show(); Application.DoEvents();
                form.Controls.OfType<ComboBox>().Single().SelectedIndex=1;
                form.Controls.OfType<Button>().Single(b=>b.Text=="Save").PerformClick();
                entries[2]=form.Result;
            }
            Save(entries);LoadDevices();
            Check(LayoutFor("c").ToInt32()==44,"Reassign layout");
            entries.Clear();Save(entries);LoadDevices();
            Check(entries.Count==0,"Removed profiles stay removed");
            choices.Clear();choices.AddRange(original);
            Console.WriteLine("Profile migration, missing layouts, pairing, editing, persistence and removal passed.");
        } finally {
            File.Delete(Path.Combine(folder,"devices.txt"));
            File.Delete(FileName);
            Directory.Delete(folder);
            folder=previous;
        }
    }
}
