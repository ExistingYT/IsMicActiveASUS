using NAudio.CoreAudioApi;
using Timer = System.Windows.Forms.Timer;

namespace MicMonitor
{
    internal class Program
    {
        public static string targetGuid;
        public static string CurrentColor = "";
        public static MMDevice mic = null;
        private static MMDeviceEnumerator enumerator = new MMDeviceEnumerator();
        public static SysIcnTray tray = null;

        public static void AudioThingName(AudioVolumeNotificationData data)
        {
            try
            {
                IconChanger();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating icon:\n" + ex.Message);
            }
        }
        public static void ChangeDeviceGUID()
        {
            targetGuid = null;

            try
            {
                using var defaultMic = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
                targetGuid = defaultMic.ID;
                if (mic != null)
                {
                    try { mic.AudioEndpointVolume.OnVolumeNotification -= AudioThingName; } catch { }
                    try { mic.Dispose(); } catch { }
                    mic = null;
                }
                try
                {
                    mic = enumerator.GetDevice($"{targetGuid}");
                }
                catch
                {
                    mic = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
                }
                mic.AudioEndpointVolume.OnVolumeNotification -= AudioThingName;
                mic.AudioEndpointVolume.OnVolumeNotification += AudioThingName;
                IconChanger();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error finding microphone GUID:\n" + ex.Message);
            }
        }

        public static void IconChanger()
        {
            if (mic == null || tray == null)
                return;
            
            if (mic.AudioEndpointVolume.Mute)
            {
                tray.ChangeIcon($"NA{CurrentColor}.ico");
                tray.ChangeTitle("Your Mic Is NOT Active.");
                        
            }
            else if(!mic.AudioEndpointVolume.Mute)
            {
                tray.ChangeIcon($"IA{CurrentColor}.ico");
                tray.ChangeTitle("Your Mic Is Active.");
            }
            else
            {
                tray.ChangeIcon($"Err.ico");
                tray.ChangeTitle("Somthing happend.");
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
                tray = new SysIcnTray();          
                ChangeDeviceGUID();


                SysIcnTray.AppSignals.NewIcnClr = (newColor) =>
                {
                    CurrentColor = (newColor == "DF") ? "" : newColor;
                    IconChanger();
                };
                SysIcnTray.AppSignals.HaveMuted = (Mute) =>
                {
                    if (Mute)
                    {
                        mic.AudioEndpointVolume.Mute = true;
                        IconChanger();
                    }
                    else if(!Mute)
                    {
                        mic.AudioEndpointVolume.Mute = false;
                        IconChanger();
                    }
                };
                IconChanger();
                var checkTimer = new Timer();
               checkTimer.Interval = 500;
               checkTimer.Tick += (s, e) =>
               {
                   try
                   {
                       using var current = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
                       if (current.ID != targetGuid)
                       {
                           ChangeDeviceGUID();
                       }
                   }
                   catch { }
               };
               checkTimer.Start();
                Application.Run();

                mic?.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error has accured, please try again later. | {ex.Message}");
            }
        }
    }
}
