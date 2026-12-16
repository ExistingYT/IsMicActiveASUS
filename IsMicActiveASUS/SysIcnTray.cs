using MicMonitor;
using NAudio.CoreAudioApi;

public class SysIcnTray : IDisposable
{
    public readonly NotifyIcon tray;

    public static class AppSignals
    {
        public static Action<string>? NewIcnClr;
        public static Action<bool>? HaveMuted;
    }

    public SysIcnTray()
    {
        tray = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Is My Mic On?",
            Visible = true
        };
        Program.ChangeDeviceGUID();
        var menu = new ContextMenuStrip();
        menu.SizeChanged += (_, _) =>
        {
            int radius = Math.Min(menu.LogicalToDeviceUnits(10), Math.Min(menu.Width, menu.Height) / 2);
            if (radius <= 0) return;

            using var outline = new System.Drawing.Drawing2D.GraphicsPath();
            outline.AddRoundedRectangle(menu.ClientRectangle, new Size(radius, radius));
            menu.Region = new Region(outline);
        };
        menu.Items.Add("Mute/UnMute", null, (s, e) =>
        {
            if (Program.mic.AudioEndpointVolume.Mute)
            {
                AppSignals.HaveMuted?.Invoke(false);
            }
            else if (!Program.mic.AudioEndpointVolume.Mute)
            {
                AppSignals.HaveMuted?.Invoke(true);
            }
        });
        menu.Items.Add("Icon Color", null, (s, e) =>
        {
            using var colorWindow = new ColorPickerWindow();
            colorWindow.ShowDialog();
        });

        menu.Items.Add("Microphone info", null, (s, e) =>
        {
            try
            {
                using var enumerator = new MMDeviceEnumerator();
                using var defaultMic = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
                MessageBox.Show(
                    $"Device name: {defaultMic.FriendlyName}\nGUID: {defaultMic.ID}",
                    "Current Microphone"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not detect microphone: {ex.Message}");
            }
        });
        menu.Items.Add("About", null, (s, e) =>
        {
            using var aboutWindow = new AboutWindow();
            aboutWindow.ShowDialog();
        });
        menu.Items.Add("Exit", null, (s, e) =>
        {
            Application.Exit();
        });
        tray.ContextMenuStrip = menu;
    }

    public void ChangeTitle(string title)
    {
        tray.Text = title;
    }

    public void ChangeIcon(string path)
    {
        if (!File.Exists(path)) return;

        var newIcon = new Icon(path);
        var oldIcon = tray.Icon;

        tray.Icon = newIcon;
        oldIcon?.Dispose();
    }

    public void Dispose()
    {
        tray.Visible = false;
        tray.Dispose();
    }
}

public class ColorPickerWindow : Form
{
    public ColorPickerWindow()
    {
        this.Text = "Select Icon Color";
        this.Size = new Size(240, 360);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
       var btn1 = new Button
       {
           Text = "Default",
           Location = new Point(30, 15), 
           Size = new Size(160, 32),
           BackColor = System.Drawing.Color.White
       };

       btn1.Click += (s, e) =>
       {
           File.WriteAllText("Clr.txt", "DF");
           SysIcnTray.AppSignals.NewIcnClr?.Invoke("DF");
           this.Close();
       };
       var btn2 = new Button
       {
           Text = "Red",
           Location = new Point(30, 55), 
           Size = new Size(160, 32),
           BackColor = System.Drawing.Color.DarkRed,
           ForeColor =  Color.White
       };

       btn2.Click += (s, e) =>
       {
           File.WriteAllText("Clr.txt", "_1");
           SysIcnTray.AppSignals.NewIcnClr?.Invoke("_1");
           this.Close();
       };
       var btn3 = new Button
       {
           Text = "Yellow",
           Location = new Point(30, 95), 
           Size = new Size(160, 32),
           BackColor = System.Drawing.Color.LightYellow
       };

       btn3.Click += (s, e) =>
       {
           File.WriteAllText("Clr.txt", "_2");
           SysIcnTray.AppSignals.NewIcnClr?.Invoke("_2");
           this.Close();
       };
       var btn4 = new Button
       {
           Text = "Green",
           Location = new Point(30, 135), 
           Size = new Size(160, 32),
           BackColor = System.Drawing.Color.Green
       };

       btn4.Click += (s, e) =>
       {
           File.WriteAllText("Clr.txt", "_3");
           SysIcnTray.AppSignals.NewIcnClr?.Invoke("_3");
           this.Close();
       };
       var btn5 = new Button
       {
           Text = "Light Blue",
           Location = new Point(30, 175), 
           Size = new Size(160, 32),
           BackColor = System.Drawing.Color.LightBlue
       };

       btn5.Click += (s, e) =>
       {
           File.WriteAllText("Clr.txt", "_4");
           SysIcnTray.AppSignals.NewIcnClr?.Invoke("_4");
           this.Close();
       };
       var btn6 = new Button
       {
           Text = "Dark Blue",
           Location = new Point(30, 215), 
           Size = new Size(160, 32),
           BackColor = System.Drawing.Color.MidnightBlue,
           ForeColor =  Color.White
       };

       btn6.Click += (s, e) =>
       {
           File.WriteAllText("Clr.txt", "_5");
           SysIcnTray.AppSignals.NewIcnClr?.Invoke("_5");
           this.Close();
       };
       var btn7 = new Button
       {
           Text = "Pink",
           Location = new Point(30, 255), 
           Size = new Size(160, 32),
           BackColor = System.Drawing.Color.Pink
       };

       btn7.Click += (s, e) =>
       {
           File.WriteAllText("Clr.txt", "_6");
           SysIcnTray.AppSignals.NewIcnClr?.Invoke("_6");
           this.Close();
       };
       this.Controls.Add(btn1);
       this.Controls.Add(btn2);
       this.Controls.Add(btn3);
       this.Controls.Add(btn4);
       this.Controls.Add(btn5);
       this.Controls.Add(btn6);
       this.Controls.Add(btn7);
    }
}
public class AboutWindow : Form
{
    public AboutWindow()
    {
        this.Text = "About this Program";
        this.ClientSize = new Size(360, 200);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        var picture = new PictureBox
        {
            Location = new Point(20, 25),
            Size = new Size(120, 120),
            SizeMode = PictureBoxSizeMode.Zoom
        };

        string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "1.jpg");
        if (File.Exists(imagePath))
            picture.Image = Image.FromFile(imagePath);
        else
            picture.BorderStyle = BorderStyle.FixedSingle;

        var credits = new Label
        {
            Text = "Version 5.2\nMade by Existing_YT\n@s1mpl7_e8i5t1ng on YT\ngithub.com/ExistingYT",
            Location = new Point(160, 35),
            Size = new Size(180, 90),
            AutoSize = false
        };

        this.Controls.Add(picture);
        this.Controls.Add(credits);
    }

}
