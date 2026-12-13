using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Microsoft.Win32;

public class Assignment {
    public string Device, Name, Layout;
    public override string ToString() {return Name+"   /   "+LayoutSwitch.Description(Layout);}
}

partial class LayoutSwitch {
    internal class Choice {
        public string Id,Title;
        public IntPtr Handle;
        public override string ToString() {return Title;}
    }
    static readonly List<Choice> choices=new List<Choice>();
    static void RegisterLayout(string klid, IntPtr h) {
        string lang=(h.ToInt64()&0xffff).ToString("X4");
        string id=lang+":"+klid.ToUpperInvariant();
        if(choices.Any(c=>c.Id==id)) return;
        string title=Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Keyboard Layouts\"+klid,"Layout Text",null) as string;
        if(String.IsNullOrEmpty(title)) title="Layout "+klid;
        string language=lang;
        try { language=System.Globalization.CultureInfo.GetCultureInfo(Convert.ToInt32(lang,16)).EnglishName; }
        catch(System.Globalization.CultureNotFoundException) {}
        if(klid=="00000816") title="Portuguese (Portugal)";
        if(klid=="00000409") title="US (ANSI)";
        var same=choices.Find(c=>c.Title==title);
        if(same!=null) same.Title+="  /  "+same.Id.Substring(0,4);
        if(same!=null || choices.Any(c=>c.Title.StartsWith(title+"  /  "))) title+="  /  "+language;
        choices.Add(new Choice {Id=id,Title=title,Handle=h});
    }
    internal static string Description(string id) {
        var item=choices.Find(c=>c.Id==id);
        return item==null?"Unavailable  /  "+id:item.Title;
    }
    static string LabelFor(IntPtr h) {
        var item=choices.Find(c=>c.Handle==h);
        return item==null?"Unknown layout":item.Title;
    }
    static string Legacy(string klid) {
        var item=choices.Find(c=>c.Id.EndsWith(":"+klid));
        return item!=null?item.Id:klid.Substring(4)+":"+klid;
    }
    static string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Keyshift");
    static string FileName { get {return Path.Combine(folder,"keyboards.xml");} }
    readonly List<Assignment> entries=new List<Assignment>();
    string[] prefixes=new string[0];
    static readonly XmlSerializer serializer=new XmlSerializer(typeof(List<Assignment>));
    void LoadDevices() {
        try { ReadProfiles(); }
        catch(Exception ex) {
            throw new InvalidDataException("Could not load keyboard profiles. Exit Keyshift and back up %LOCALAPPDATA%\\Keyshift before repairing or renaming invalid settings.",ex);
        }
        CacheDevices();
    }
    static string[] LegacyLines(string path) {
        if(!File.Exists(path)) return new string[0];
        if(new FileInfo(path).Length>1048576) throw new InvalidDataException("Legacy settings too large.");
        return File.ReadAllLines(path);
    }
    bool settingsBlocked;
    void ReadProfiles() {
        settingsBlocked=true;
        var next=new List<Assignment>();
        bool migrate=false;
        var legacy=Path.Combine(folder,"devices.txt");
        var rules=Path.Combine(folder,"rules.txt");
        var nextPrefixes=LegacyLines(rules);
        if(File.Exists(FileName)) {
            var events=new System.Xml.Serialization.XmlDeserializationEvents();
            events.OnUnknownElement=delegate {throw new InvalidDataException("Unknown profile element.");};
            using(var reader=System.Xml.XmlReader.Create(FileName,new System.Xml.XmlReaderSettings {MaxCharactersInDocument=1048576,XmlResolver=null}))
                next.AddRange((List<Assignment>)serializer.Deserialize(reader,events));
        } else if(File.Exists(legacy)) {
            var ids=LegacyLines(legacy);
            if(ids.Length!=2 || ids[0]==ids[1])
                throw new InvalidDataException("Expected two distinct legacy devices.");
            next.Add(new Assignment {Name="Laptop",Device=ids[0],Layout=Legacy("00000816")});
            next.Add(new Assignment {Name="External",Device=ids[1],Layout=Legacy("00000409")});
            migrate=true;
        }
        var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var a in next) {
            if(a==null || String.IsNullOrWhiteSpace(a.Device) || String.IsNullOrWhiteSpace(a.Name)
                || String.IsNullOrWhiteSpace(a.Layout) || !seen.Add(a.Device))
                throw new InvalidDataException("A keyboard assignment is incomplete or duplicated.");
        }
        if(migrate) WriteProfiles(next);
        entries.Clear();
        entries.AddRange(next);
        prefixes=nextPrefixes;
        settingsBlocked=false;
    }
    void Save(List<Assignment> next) {
        if(settingsBlocked)
            throw new InvalidOperationException("Settings were not loaded. Restore them and use Refresh layouts before saving.");
        WriteProfiles(next);
    }
    void WriteProfiles(List<Assignment> next) {
        Directory.CreateDirectory(folder);
        string temp=FileName+".tmp";
        using(var file=File.Create(temp)) serializer.Serialize(file,next);
        if(File.Exists(FileName)) File.Replace(temp,FileName,null);
        else File.Move(temp,FileName);
    }
    IntPtr LayoutFor(string id) {
        if(String.IsNullOrEmpty(id)) return IntPtr.Zero;
        var match=entries.Find(a=>String.Equals(a.Device,id,StringComparison.OrdinalIgnoreCase));
        if(match!=null) {
            var layout=choices.Find(c=>c.Id==match.Layout);
            return layout==null?IntPtr.Zero:layout.Handle;
        }
        foreach(var rule in prefixes) {
            var parts=rule.Split('|');
            if(parts.Length==2 && parts[1].Length>0 && id.StartsWith(parts[1],StringComparison.OrdinalIgnoreCase))
                return parts[0]=="PT"?pt:parts[0]=="US"?us:IntPtr.Zero;
        }
        return IntPtr.Zero;
    }
}
