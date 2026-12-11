using System;
using System.Windows.Forms;
using NAudio.CoreAudioApi;
using System.IO;
using System.Diagnostics;
namespace MicMonitor
{
    internal class Program
    {
        public static string targetGuid;
        public static void ChangeDeviceGUID()
        {
            string installPath = AppDomain.CurrentDomain.BaseDirectory;
            string guidPath = Path.Combine(installPath, "GUID.txt");
            string scriptPath = Path.Combine(installPath, "FindGUID.ps1");

            targetGuid = null;

            try
            {
                if (File.Exists(guidPath))
                    targetGuid = File.ReadAllText(guidPath).Trim();

                if (string.IsNullOrWhiteSpace(targetGuid))
                {
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\"",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    };

                    using (Process process = Process.Start(psi))
                    {
                        string output = process.StandardOutput.ReadToEnd();
                        string error = process.StandardError.ReadToEnd();

                        process.WaitForExit();

                        if (process.ExitCode != 0)
                        {
                            MessageBox.Show("PowerShell error:\n" + error);
                            return;
                        }
                    }

                    if (File.Exists(guidPath))
                        targetGuid = File.ReadAllText(guidPath).Trim();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n" + ex.Message);
            }
        }
        [STAThread]
        static void Main(string[] args)
        {
            
            using var enumerator = new MMDeviceEnumerator();
            ChangeDeviceGUID();
            MMDevice mic = null;

            try
            {
                // Find device by its specific ID
                mic = enumerator.GetDevice($"{targetGuid}");
            }
            catch
            {
                // Fallback to default capture device if exact ID string format differs
                mic = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
            }
            using var tray = new SysIcnTray();  
            // 1. Initial State Check
            if (mic.AudioEndpointVolume.Mute)
            {
                tray.ChangeIcon("NA.ico");
                tray.ChangeTitle("Your Mic Is NOT Active.");
            }
            else
            {
                tray.ChangeIcon("IA.ico");
                tray.ChangeTitle("Your Mic Is Active.");
            }
            // 2. Event Listener (Zero-CPU, triggers instantly on key press)
            mic.AudioEndpointVolume.OnVolumeNotification += (AudioVolumeNotificationData data) =>
            {
                if (data.Muted)
                {
                    tray.ChangeIcon("NA.ico");
                    tray.ChangeTitle("Your Mic Is NOT Active.");
                }
                else
                {
                    tray.ChangeIcon("IA.ico");
                    tray.ChangeTitle("Your Mic Is Active.");
                }
            };

            Application.Run();

            mic.Dispose();
        }
        

    }
}
