using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class Dashboard : Form {
    public Action<int> ActionClicked;
    public string Status="Ready";
    public bool EnabledSwitch=true,Launch,SetupMode;
    static Color ink=Color.FromArgb(17,21,30),card=Color.FromArgb(29,35,47),paper=Color.FromArgb(245,248,255),
        mint=Color.FromArgb(119,240,201),muted=Color.FromArgb(169,182,201),purple=Color.FromArgb(190,175,255);
    Graphics g;
    int hover=-1;
    Rectangle[] zones={new Rectangle(24,299,424,63),new Rectangle(24,363,424,63),
        new Rectangle(24,442,205,44),new Rectangle(419,18,36,36)};
    public Dashboard() {
        Text="Keyshift"; BackColor=ink; ClientSize=new Size(472,504);
        FormBorderStyle=FormBorderStyle.None; DoubleBuffered=true;
        StartPosition=FormStartPosition.CenterScreen;
        KeyPreview=true;
        KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape) Close();};
        MouseMove+=delegate(object s,MouseEventArgs e) {
            int n=Array.FindIndex(zones,r=>r.Contains(e.Location));
            if(n!=hover){hover=n;Cursor=n<0?Cursors.Default:Cursors.Hand;Invalidate();}
        };
        MouseLeave+=delegate {hover=-1;Invalidate();};
        MouseDown+=delegate(object s,MouseEventArgs e){
            if(e.Button!=MouseButtons.Left) return;
            int n=Array.FindIndex(zones,r=>r.Contains(e.Location));
            if(n>=0 && ActionClicked!=null) ActionClicked(n);
            else if(e.Y<66){ReleaseCapture();SendMessage(Handle,0xA1,new IntPtr(2),IntPtr.Zero);}
        };
    }
    [System.Runtime.InteropServices.DllImport("user32")] static extern bool ReleaseCapture();
    [System.Runtime.InteropServices.DllImport("user32")] static extern IntPtr SendMessage(IntPtr w,int msg,IntPtr wp,IntPtr lp);
    void Box(int x,int y,int w,int h,int radius,Color color) {
        using(var path=new GraphicsPath()) using(var b=new SolidBrush(color)) {
            int d=radius*2;
            path.AddArc(x,y,d,d,180,90);path.AddArc(x+w-d,y,d,d,270,90);
            path.AddArc(x+w-d,y+h-d,d,d,0,90);path.AddArc(x,y+h-d,d,d,90,90);
            path.CloseFigure();g.FillPath(b,path);
        }
    }
    void Txt(string s,int x,int y,float size,Color color,bool bold=false) {
        using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var b=new SolidBrush(color)) g.DrawString(s,f,b,x,y);
    }
    void Key(int x,string glyph,string label,string lang,Color accent,bool active) {
        Box(x,156,206,125,16,active?Color.FromArgb(44,55,69):card);
        Box(x+16,175,46,43,9,Color.FromArgb(85,96,118));
        Box(x+16,172,46,42,9,accent);
        Txt(glyph,x+29,174,24,ink,true);
        Txt(label,x+73,184,15,muted,true);
        Txt(lang,x+15,232,18,paper,true);
        if(active) Box(x+177,178,10,10,5,accent);
    }
    void Switch(int i,string s,bool on) {
        int y=zones[i].Y;
        if(hover==i) Box(28,y+3,416,56,12,Color.FromArgb(40,47,62));
        Txt(s,42,y+20,16,paper,true);
        Box(379,y+18,49,27,13,on?mint:muted);
        Box(on?404:382,y+21,21,21,10,ink);
    }
    protected override void OnPaint(PaintEventArgs e) {
        g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        Box(24,22,32,32,16,mint); Txt("K",30,24,20,ink,true);
        Txt("Keyshift",64,21,21,paper,true);
        Txt("\u00d7",426,17,25,hover==3?paper:muted);
        Box(26,86,9,9,4,EnabledSwitch?mint:muted);
        Txt(SetupMode?"PAIRING":EnabledSwitch?"AUTOMATIC SWITCHING":"SWITCHING OFF",42,81,12,EnabledSwitch?mint:muted,true);
        Txt(Status,22,101,Status.Length>25?22:27,paper,true);
        Key(24,"\u00e7","Laptop","Portuguese (PT)",mint,Status.StartsWith("Portuguese"));
        Key(242,";","External","US ANSI",purple,Status=="US ANSI");
        Box(24,299,424,127,16,card);
        Switch(0,"Automatic switching",EnabledSwitch);
        using(var p=new Pen(Color.FromArgb(54,62,77))) g.DrawLine(p,44,362,426,362);
        Switch(1,"Start at sign-in",Launch);
        Txt(SetupMode?"Cancel pairing":"Pair keyboards",24,453,15,hover==2?paper:mint,true);
        Txt("v1.0",415,455,13,muted);
    }
}
