using System;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace ClipboardLinePaster
{
    public class KeyboardInterceptor
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;
        private const int VK_V = 0x56;
        private const int VK_CONTROL = 0x11;
        private const int VK_LMENU = 0xA4; // Left ALT
        private const int VK_RMENU = 0xA5; // Right ALT

        private IntPtr hookId = IntPtr.Zero;
        private LowLevelKeyboardProc? keyboardProc = null;
        private bool isEnabled = false;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string? lpModuleName);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        public event Action? OnCtrlVPressed;
        public event Action? OnAltPressed;
        public event Action? OnAltReleased;

        public void Register()
        {
            keyboardProc = HookCallback;
            string? moduleName = Process.GetCurrentProcess().MainModule?.ModuleName;
            IntPtr moduleHandle = GetModuleHandle(moduleName);
            hookId = SetWindowsHookEx(WH_KEYBOARD_LL, keyboardProc, moduleHandle, 0);
        }

        public void Unregister()
        {
            if (hookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(hookId);
                hookId = IntPtr.Zero;
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && isEnabled)
            {
                try
                {
                    KBDLLHOOKSTRUCT kbd = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
                    
                    // 检测 Ctrl+V
                    if (wParam == (IntPtr)WM_KEYDOWN && kbd.vkCode == VK_V && (GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0)
                    {
                        OnCtrlVPressed?.Invoke();
                    }
                    
                    // 检测 ALT 按下（左或右 ALT）
                    if ((wParam == (IntPtr)WM_SYSKEYDOWN || wParam == (IntPtr)WM_KEYDOWN) && 
                        (kbd.vkCode == VK_LMENU || kbd.vkCode == VK_RMENU))
                    {
                        OnAltPressed?.Invoke();
                    }
                    
                    // 检测 ALT 松开（左或右 ALT）
                    if ((wParam == (IntPtr)WM_SYSKEYUP || wParam == (IntPtr)WM_KEYUP) && 
                        (kbd.vkCode == VK_LMENU || kbd.vkCode == VK_RMENU))
                    {
                        OnAltReleased?.Invoke();
                    }
                }
                catch { }
            }
            return CallNextHookEx(hookId, nCode, wParam, lParam);
        }

        public void SetEnabled(bool enabled)
        {
            isEnabled = enabled;
        }

        public bool IsRegistered => hookId != IntPtr.Zero;
    }
}
