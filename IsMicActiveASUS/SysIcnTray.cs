using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public class SysIcnTray : IDisposable
{
    public readonly NotifyIcon tray;

    public static class AppSignals
    {
        public static Action<string>? NewIcnClr;
    }

    public SysIcnTray()
    {
        tray = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Is My Mic On?",
            Visible = true
        };

        var menu = new ContextMenuStrip();
        menu.Items.Add("About", null, (s, e) =>
        {
            MessageBox.Show("Made by Existing_YT | @s1mpl7_e8i5t1ng on YT | github.com/ExistingYT");
        });
        
        menu.Items.Add("Icon Color", null, (s, e) =>
        {
            using var colorWindow = new ColorPickerWindow();
            colorWindow.ShowDialog();
        });

        menu.Items.Add("Mic GUID", null, (s, e) =>
        {
            if (File.Exists("GUID.txt"))
            {
                string GUID = File.ReadAllText("GUID.txt");
                MessageBox.Show($"Your microphones current GUID is : {GUID}  If this is wrong, change it in GUID.txt or rerun FindGUID.ps1");
            }
            else
            {
                MessageBox.Show("GUID.txt is empty.");
            }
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
