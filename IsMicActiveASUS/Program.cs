using NAudio.CoreAudioApi;
using System.Diagnostics;
using System;
namespace MicMonitor
{
    internal class Program
    {
        public static string targetGuid;
        public static string CurrentColor = "";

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
            try
            {
                if (File.Exists("Clr.txt"))
                {
                    CurrentColor = File.ReadAllText("Clr.txt").Trim();
                    if (string.IsNullOrWhiteSpace(CurrentColor) || CurrentColor == "DF")
                    {
                        CurrentColor = "";
                    }
                }

                using var enumerator = new MMDeviceEnumerator();
                ChangeDeviceGUID();
                MMDevice mic = null;

                try
                {
                    mic = enumerator.GetDevice($"{targetGuid}");
                }
                catch
                {
                    mic = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
                }

                using var tray = new SysIcnTray();

                SysIcnTray.AppSignals.NewIcnClr = (newColor) =>
                {
                    CurrentColor = (newColor == "DF") ? "" : newColor;

                    if (mic.AudioEndpointVolume.Mute)
                    {
                        tray.ChangeIcon($"NA{CurrentColor}.ico");
                        tray.ChangeTitle("Your Mic Is NOT Active.");
                    }
                    else
                    {
                        tray.ChangeIcon($"IA{CurrentColor}.ico");
                        tray.ChangeTitle("Your Mic Is Active.");
                    }
                };

                if (mic.AudioEndpointVolume.Mute)
                {
                    tray.ChangeIcon($"NA{CurrentColor}.ico");
                    tray.ChangeTitle("Your Mic Is NOT Active.");
                }
                else if (!mic.AudioEndpointVolume.Mute)
                {
                    tray.ChangeIcon($"IA{CurrentColor}.ico");
                    tray.ChangeTitle("Your Mic Is Active.");
                }
                else
                {
                    tray.ChangeIcon("Err.ico");
                    tray.ChangeTitle("Something went wrong.");
                }

                mic.AudioEndpointVolume.OnVolumeNotification += (AudioVolumeNotificationData data) =>
                {
                    if (data.Muted)
                    {
                        tray.ChangeIcon($"NA{CurrentColor}.ico");
                        tray.ChangeTitle("Your Mic Is NOT Active.");
                    }
                    else if (!data.Muted)
                    {
                        tray.ChangeIcon($"IA{CurrentColor}.ico");
                        tray.ChangeTitle("Your Mic Is Active.");
                    }
                    else
                    {
                        tray.ChangeIcon("Err.ico");
                        tray.ChangeTitle("Something went wrong.");
                    }
                };

                Application.Run();

                mic.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error has accured, please try again later. | {ex.Message}");
            }
        }
    }
}
