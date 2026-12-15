using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PhoneCtrl
{
    /// <summary>Icon in the Windows notification area (near the clock) with the app menu.</summary>
    internal sealed class TrayIcon : IDisposable
    {
        private readonly NotifyIcon _icon;
        private readonly App _app;

        public TrayIcon(App app)
        {
            _app = app;
            var menu = new ContextMenuStrip();
            var toggle = new ToolStripMenuItem("Hide widget");
            toggle.Click += (_, _) => _app.ToggleWidget();
            menu.Items.Add(toggle);
            menu.Items.Add("Use mouse on iPhone", null, (_, _) => _app.StartCapture());
            menu.Items.Add("Restart Bluetooth", null, (_, _) => _app.RestartBluetooth());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Open settings file", null, (_, _) => App.OpenInShell(AppSettings.FilePath));
            menu.Items.Add("Reload settings", null, (_, _) => _app.ReloadSettings());
            menu.Items.Add("Open log folder", null, (_, _) => App.OpenInShell(Log.Folder));
            menu.Items.Add("Check for updates", null, async (_, _) => await _app.CheckForUpdatesAsync(userAsked: true));
            menu.Items.Add(new ToolStripSeparator());
            var autostart = new ToolStripMenuItem("Start with Windows") { CheckOnClick = true };
            autostart.Click += (_, _) => _app.StartsWithWindows = autostart.Checked;
            menu.Items.Add(autostart);
            menu.Items.Add("Add desktop shortcut", null, (_, _) => _app.CreateDesktopShortcut());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit PhoneCtrl", null, (_, _) => _app.Quit());
            menu.Opening += (_, _) =>
            {
                toggle.Text = _app.WidgetVisible ? "Hide widget" : "Show widget";
                autostart.Checked = _app.StartsWithWindows;
            };

            _icon = new NotifyIcon
            {
                Icon = DrawIcon(),
                Text = $"PhoneCtrl {Updater.CurrentVersion}",
                ContextMenuStrip = menu,
                Visible = true,
            };
            _icon.MouseClick += (_, e) =>
            {
                if (e.Button == MouseButtons.Left) _app.ToggleWidget();
            };
        }

        /// <summary>The app icon (Assets/PhoneCtrl.ico, embedded in the exe) at the tray's size.</summary>
        private static Icon DrawIcon()
        {
            using var stream = typeof(TrayIcon).Assembly.GetManifestResourceStream("PhoneCtrl.ico");
            if (stream != null) return new Icon(stream, SystemInformation.SmallIconSize);
            return SystemIcons.Application;
        }

        public void Notify(string title, string text)
        {
            _icon.ShowBalloonTip(8000, title, text, ToolTipIcon.Info);
        }

        public void Dispose()
        {
            _icon.Visible = false;
            _icon.Dispose();
        }
    }
}
