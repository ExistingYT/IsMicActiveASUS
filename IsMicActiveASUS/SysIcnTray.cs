using System.Drawing;
using System.Windows.Forms;

public class SysIcnTray : IDisposable
{
    public readonly NotifyIcon tray;

    public SysIcnTray()
    {
        tray = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Is My Mic On?",
            Visible = true
        };

        var menu = new ContextMenuStrip();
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