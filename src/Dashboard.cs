using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

class Surface : Form {
    protected static Color ink=Color.FromArgb(17,21,30),card=Color.FromArgb(30,36,49),
        line=Color.FromArgb(51,60,78),paper=Color.FromArgb(245,248,255),
        mint=Color.FromArgb(119,240,201),muted=Color.FromArgb(179,192,213),purple=Color.FromArgb(190,175,255);
    protected Surface(int w,int h,string title) {
        Text=title; BackColor=ink; ForeColor=paper;
        Font=new Font("Segoe UI",10);
        ClientSize=new Size(w,h); FormBorderStyle=FormBorderStyle.FixedSingle;
        StartPosition=FormStartPosition.CenterScreen;
        MaximizeBox=false; KeyPreview=true;
        KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape) Close();};
    }
    protected Label Caption(string text,int x,int y,int w,int h,float size,Color color,bool bold=false) {
        var label=new Label {Text=text,Left=x,Top=y,Width=w,Height=h,ForeColor=color,
            Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),
            TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,UseMnemonic=false};
        Controls.Add(label);return label;
    }
    protected Button ButtonAt(string title,int x,int y,int w,Action action,bool primary=false) {
        var b=new Button {Text=title,Left=x,Top=y,Width=w,Height=38,FlatStyle=FlatStyle.Flat,
            BackColor=primary?mint:card,ForeColor=primary?ink:paper,Cursor=Cursors.Hand,
            Font=new Font("Segoe UI",10,FontStyle.Bold)};
        b.FlatAppearance.BorderSize=0;
        b.FlatAppearance.MouseOverBackColor=primary?Color.PaleTurquoise:line;
        b.Click+=delegate {action();};
        Controls.Add(b);return b;
    }
}
class Dashboard : Surface {
    public Action<int> ActionClicked;
    public string ActiveDevice;
    public Label Status;
    public ListBox List;
    public CheckBox Automatic,Launch;
    Button edit,remove;
    Label empty;
    bool reset;
    void Act(int id) {if(!reset && ActionClicked!=null) ActionClicked(id);}
    public void ResetLaunch(bool value){reset=true;Launch.Checked=value;reset=false;}
    public Dashboard() : base(600,524,"Keyshift") {
        Caption("KEYSHIFT    /    2.0",24,17,260,25,13,mint,true);
        Status=Caption("Ready",22,47,554,44,25,paper,true);
        Caption("Your keyboards",23,108,282,38,18,paper,true);
        ButtonAt("+  Add keyboard",416,108,160,delegate {Act(5);},true);
        List=new ListBox {Left=24,Top=161,Width=552,Height=192,ItemHeight=64,
            DrawMode=DrawMode.OwnerDrawFixed,BackColor=card,BorderStyle=BorderStyle.None,
            ForeColor=paper,IntegralHeight=false,AccessibleName="Keyboard assignments"};
        List.DrawItem+=DrawRow;
        List.SelectedIndexChanged+=delegate {edit.Enabled=remove.Enabled=List.SelectedIndex>=0;};
        List.DoubleClick+=delegate {if(List.SelectedIndex>=0) Act(6);};
        List.KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Enter && List.SelectedIndex>=0){e.SuppressKeyPress=true;Act(6);}};
        Controls.Add(List);
        empty=Caption("Choose Add keyboard, then tap a key on the device.\nRepeat for each keyboard you use.",25,162,550,190,16,muted);
        empty.TextAlign=ContentAlignment.MiddleCenter;empty.BackColor=card;empty.BringToFront();
        edit=ButtonAt("Edit",24,367,74,delegate {Act(6);});
        remove=ButtonAt("Remove",106,367,98,delegate {Act(4);});
        ButtonAt("Refresh layouts",246,367,153,delegate {Act(2);});
        ButtonAt("Windows settings",407,367,169,delegate {Act(3);});
        Automatic=new CheckBox {Text="Automatic switching",Checked=true,Left=25,Top=425,Width=254,Height=34};
        Launch=new CheckBox {Text="Start at sign-in",Left=328,Top=425,Width=246,Height=34};
        Automatic.CheckedChanged+=delegate {Act(0);};
        Launch.CheckedChanged+=delegate {Act(1);};
        Controls.AddRange(new Control[]{Automatic,Launch});
        Caption("Close to keep running in the tray. Right-click the K icon to exit.",23,473,554,28,14,muted);
    }
    void DrawRow(object sender,DrawItemEventArgs e) {
        if(e.Index<0 || e.Index>=List.Items.Count) return;
        var a=(Assignment)List.Items[e.Index];
        int y=e.Bounds.Y,w=e.Bounds.Width;
        var accent=e.Index%2==0?mint:purple;
        bool active=a.Device==ActiveDevice;
        using(var fill=new SolidBrush((e.State&DrawItemState.Selected)!=0?line:card)) e.Graphics.FillRectangle(fill,e.Bounds);
        using(var brush=new SolidBrush(accent)) e.Graphics.FillRectangle(brush,15,y+14,38,36);
        var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
        using(var bold=new Font("Segoe UI",11,FontStyle.Bold)) {
            TextRenderer.DrawText(e.Graphics,(e.Index+1).ToString("00"),bold,new Rectangle(15,y+14,38,36),ink,flags|TextFormatFlags.HorizontalCenter);
            TextRenderer.DrawText(e.Graphics,a.Name,bold,new Rectangle(66,y,171,64),paper,flags);
        }
        TextRenderer.DrawText(e.Graphics,LayoutSwitch.Description(a.Layout),Font,new Rectangle(242,y,w-260,64),active?mint:muted,flags);
        if(active) using(var b=new SolidBrush(mint)) e.Graphics.FillEllipse(b,w-15,y+28,7,7);
        if(List.Focused) e.DrawFocusRectangle();
    }
    public void Render(List<Assignment> entries,int index) {
        ActiveDevice=null;
        List.BeginUpdate(); List.Items.Clear();
        foreach(var a in entries) List.Items.Add(a);
        empty.Visible=entries.Count==0;
        List.SelectedIndex=Math.Min(index,entries.Count-1);List.EndUpdate();
        edit.Enabled=remove.Enabled=List.SelectedIndex>=0;
        Status.Text=!Automatic.Checked?"Switching paused":entries.Count==0?"Set up your first keyboard":"Ready to switch";
    }
}
class Editor : Surface {
    public Assignment Result;
    public bool Capturing;
    public DateTime ListenAfter;
    void BeginDetection() {
        Capturing=true;
        ListenAfter=DateTime.UtcNow.AddMilliseconds(250);
        ActiveControl=null;
        hint.Text="Tap a key on your keyboard";
        save.Enabled=false;
    }
    string device;
    Label hint;
    TextBox name;
    ComboBox layouts;
    Button save;
    public void CaptureDevice(string id) {
        if(!Capturing || String.IsNullOrEmpty(id)) return;
        Capturing=false;device=id;
        hint.Text="Keyboard detected";
        save.Enabled=layouts.SelectedIndex>=0;
    }
    public Editor(Assignment old,List<LayoutSwitch.Choice> choices,List<Assignment> entries)
        : base(500,399,old==null?"Add keyboard":"Edit keyboard") {
        StartPosition=FormStartPosition.CenterParent;MinimizeBox=false;
        device=old==null?null:old.Device;
        hint=Caption(old==null?"Tap a key on your keyboard":"Keyboard assigned",20,18,458,41,21,mint,true);
        ButtonAt("Detect again",22,69,143,delegate {BeginDetection();});
        Caption("Keyboard name",20,125,455,24,15,muted,true);
        name=new TextBox {Left=22,Top=155,Width=456,MaxLength=36,Text=old==null?"Keyboard "+(entries.Count+1):old.Name,
            AccessibleName="Keyboard name",Font=new Font("Segoe UI",12)};
        Controls.Add(name);
        Caption("Windows keyboard layout",20,201,450,24,15,muted,true);
        layouts=new ComboBox {Left=22,Top=230,Width=456,DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Layout",Font=new Font("Segoe UI",11)};
        foreach(var c in choices) {
            layouts.Items.Add(c);
            if(old!=null && old.Layout==c.Id) layouts.SelectedItem=c;
        }
        Controls.Add(layouts);
        Caption("Missing a layout? Add it in Windows, then use Refresh layouts.",20,267,460,35,14,muted);
        ButtonAt("Cancel",224,332,105,delegate {Close();});
        save=ButtonAt("Save",338,332,140,delegate {
            if(String.IsNullOrWhiteSpace(name.Text)){name.Focus();return;}
            if(entries.Exists(a=>a!=old && String.Equals(a.Device,device,StringComparison.OrdinalIgnoreCase))) {
                hint.Text="Already assigned. Edit that keyboard.";return;
            }
            Result=new Assignment {Name=name.Text.Trim(),Device=device,Layout=((LayoutSwitch.Choice)layouts.SelectedItem).Id};
            DialogResult=DialogResult.OK;
        },true);
        save.Enabled=device!=null && layouts.SelectedIndex>=0;
        layouts.SelectedIndexChanged+=delegate {save.Enabled=!Capturing && device!=null && layouts.SelectedIndex>=0;};
        Shown+=delegate {if(old==null) BeginDetection();};
    }
}
