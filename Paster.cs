using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace ClipboardLinePaster
{
    public class Paster
    {
        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        private const uint KEYEVENTF_KEYDOWN = 0;
        private const uint KEYEVENTF_KEYUP = 2;

        public void SimulatePaste()
        {
            // Ctrl down
            keybd_event(0x11, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            Thread.Sleep(10);
            
            // V down
            keybd_event(0x56, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            Thread.Sleep(10);
            
            // V up
            keybd_event(0x56, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            Thread.Sleep(10);
            
            // Ctrl up
            keybd_event(0x11, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }
        public void SimulateEnter()
        {
            // Enter down
            keybd_event(0x0D, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            Thread.Sleep(10);
            
            // Enter up
            keybd_event(0x0D, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }
    }
}
