using System;
using System.IO;
using System.Collections.Generic;

partial class LayoutSwitch {
    // Test-only constructor. No HWND, user settings or input registration.
    LayoutSwitch(bool isolated) {}
    static int checks;
    static void Expect(bool condition,string label) {
        if(!condition) throw new Exception(label);
        checks++;
    }
    void Reject(string xml,string label) {
        File.WriteAllText(FileName,xml);
        bool failed=false;
        try {ReadProfiles();}
        catch(InvalidDataException){failed=true;}
        catch(InvalidOperationException){failed=true;}
        catch(System.Xml.XmlException){failed=true;}
        bool blocked=false;
        try { Save(new List<Assignment>()); }
        catch(InvalidOperationException) {blocked=true;}
        Expect(failed && blocked && entries.Count==3 && LayoutFor("third")==new IntPtr(3)
            && File.ReadAllText(FileName)==xml,label);
    }
    void Exercise() {
        pt=new IntPtr(1); us=new IntPtr(2);
        choices.Add(new Choice {Id="0816:00000816",Handle=pt});
        choices.Add(new Choice {Id="0409:00000409",Handle=us});
        choices.Add(new Choice {Id="0407:00000407",Handle=new IntPtr(3)});
        ReadProfiles();
        Expect(entries.Count==0 && LayoutFor("other")==IntPtr.Zero,"clean install");
        File.WriteAllLines(Path.Combine(folder,"devices.txt"),new[]{"first","second"});
        File.WriteAllLines(Path.Combine(folder,"rules.txt"),new[]{"IGNORE|pad","US|p","PT|second"});
        ReadProfiles();
        Expect(LayoutFor("FIRST")==pt && LayoutFor("second")==us,"migration and exact match");
        Expect(LayoutFor("pad1")==IntPtr.Zero && LayoutFor("p2")==us,"rule order");
        entries.Add(new Assignment {Name="Third",Device="third",Layout=choices[2].Id});
        Save(entries); ReadProfiles();
        Expect(entries.Count==3 && LayoutFor("third")==new IntPtr(3),"three layouts");
        choices[2].Handle=new IntPtr(42);
        Expect(LayoutFor("third")==new IntPtr(42),"layout handle changed");
        choices[2].Handle=new IntPtr(3);
        paused=true;
        Route(new IntPtr(9),new IntPtr(8));
        Expect(cache.Count==0 && desired==IntPtr.Zero,"paused request ignored");
        paused=false;
        cache[new IntPtr(9)]=IntPtr.Zero;
        Route(new IntPtr(9),new IntPtr(8));
        Expect(desired==IntPtr.Zero,"unknown device ignored");
        var backup=File.ReadAllText(FileName);
        Reject("<ArrayOfAssignment><Unexpected/></ArrayOfAssignment>","unsupported element");
        Reject("<broken","malformed");
        Reject("","empty file");
        Reject("<ArrayOfAssignment><Assignment /></ArrayOfAssignment>","missing fields");
        string row="<Assignment><Device>x</Device><Name>A</Name><Layout>L</Layout></Assignment>";
        Reject("<ArrayOfAssignment>"+row+row+"</ArrayOfAssignment>","duplicate");
        Reject("<ArrayOfAssignment>"+new string(' ',1048600)+"</ArrayOfAssignment>","oversize");
        Reject("<!DOCTYPE x><ArrayOfAssignment/>","DTD rejected");
        File.WriteAllText(FileName,backup);
        ReadProfiles();
        Expect(entries.Count==3 && !settingsBlocked,"recover after restore");
        Save(new List<Assignment>());ReadProfiles();
        Expect(entries.Count==0,"removed profiles stay removed");
    }
    public static void IsolatedChecks() {
        folder=Path.Combine(Path.GetTempPath(),"KeyshiftChecks-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try {
            var app=new LayoutSwitch(true);
            app.Exercise();
            app.verify.Dispose();
            Console.WriteLine("Passed {0} isolated checks.",checks);
        } finally {
            foreach(string name in new[]{"devices.txt","rules.txt","keyboards.xml","keyboards.xml.tmp"})
                File.Delete(Path.Combine(folder,name));
            Directory.Delete(folder);
        }
    }
}
class IsolatedChecks {
    [STAThread] static void Main() {LayoutSwitch.IsolatedChecks();}
}
