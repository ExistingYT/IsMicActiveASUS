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
        bool MUTE;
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
                MUTE = false;
                AppSignals.HaveMuted?.Invoke(MUTE);
            }
            else if (!Program.mic.AudioEndpointVolume.Mute)
            {
                MUTE = true;
                AppSignals.HaveMuted?.Invoke(MUTE);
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
            MessageBox.Show("Made by Existing_YT | @s1mpl7_e8i5t1ng on YT | github.com/ExistingYT");
        });
        menu.Items.Add("Version", null, (s, e) =>
        {
            MessageBox.Show("Version V5.1");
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

        var colors = new (string Name, string Suffix)[]
        {
            ("Black with White BG", "DF"),
            ("Red", "_1"),
            ("Yellow", "_2"),
            ("Green", "_3"),
            ("Light Blue", "_4"),
            ("Dark Blue", "_5"),
            ("Pink", "_6")
        };

        int top = 15;
        foreach (var (name, suffix) in colors)
        {
            var btn = new Button
            {
                Text = name,
                Location = new Point(30, top),
                Size = new Size(160, 32)
            };

            btn.Click += (s, e) =>
            {
                File.WriteAllText("Clr.txt", suffix);
                SysIcnTray.AppSignals.NewIcnClr?.Invoke(suffix);
                this.Close();
            };

            this.Controls.Add(btn);
            top += 40;
        }
    }
}
