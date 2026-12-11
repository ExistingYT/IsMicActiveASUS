Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;

[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
class MMDeviceEnumeratorComObject {}

[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),
 InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceEnumerator {
    int EnumAudioEndpoints(int dataFlow, int stateMask, out object devices);
    int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice device);
}

[Guid("D666063F-1587-4E43-81F1-B948E807363F"),
 InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDevice {
    int Activate(ref Guid iid, int clsCtx, IntPtr activationParams, out IntPtr interfacePointer);
    int OpenPropertyStore(int access, out IntPtr properties);
    int GetId(out IntPtr id);
    int GetState(out int state);
}

public class MicEndpoint {
    public static string GetDefaultCaptureId() {
        var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
        IMMDevice device;
        Marshal.ThrowExceptionForHR(enumerator.GetDefaultAudioEndpoint(1, 0, out device));
        IntPtr id;
        Marshal.ThrowExceptionForHR(device.GetId(out id));
        string result = Marshal.PtrToStringUni(id);
        Marshal.FreeCoTaskMem(id);
        return result;
    }
}
'@

[MicEndpoint]::GetDefaultCaptureId()
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;

[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
class MMDeviceEnumeratorComObject {}

[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),
 InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceEnumerator {
    int EnumAudioEndpoints(int dataFlow, int stateMask, out object devices);
    int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice device);
}

[Guid("D666063F-1587-4E43-81F1-B948E807363F"),
 InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDevice {
    int Activate(ref Guid iid, int clsCtx, IntPtr activationParams, out IntPtr interfacePointer);
    int OpenPropertyStore(int access, out IntPtr properties);
    int GetId(out IntPtr id);
    int GetState(out int state);
}

public class MicEndpoint {
    public static string GetDefaultCaptureId() {
        var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
        IMMDevice device;
        Marshal.ThrowExceptionForHR(enumerator.GetDefaultAudioEndpoint(1, 0, out device));
        IntPtr id;
        Marshal.ThrowExceptionForHR(device.GetId(out id));
        string result = Marshal.PtrToStringUni(id);
        Marshal.FreeCoTaskMem(id);
        return result;
    }
}
'@

[MicEndpoint]::GetDefaultCaptureId()
$micID = [MicEndpoint]::GetDefaultCaptureId()
$micID | Out-File "C:\Program Files\Is My Mic Active\GUID.txt"