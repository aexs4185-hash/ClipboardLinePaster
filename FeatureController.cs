using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace ClipboardLinePaster
{
    public class FeatureController
    {
        private ClipboardProcessor clipboardProcessor = new();
        private LineBuffer lineBuffer = new();
        private Paster paster = new();
        private KeyboardInterceptor? interceptor = null;
        private bool enabled = false;
        private bool processing = false;
        private DateTime lastPasteTime = DateTime.MinValue;
        private const int PASTE_DELAY_MS = 100;
        private string originalClipboard = ""; // 保存原始剪贴板内容
        private bool autoEnter = false; // 是否自动回车

        public event Action? OnStatusChanged;

        public void SetInterceptor(KeyboardInterceptor keyboardInterceptor)
        {
            interceptor = keyboardInterceptor;
        }

        public void SetAutoEnter(bool enabled)
        {
            autoEnter = enabled;
        }

        public List<string> GetLines()
        {
            return lineBuffer.GetLines();
        }

        public int GetCurrentIndex()
        {
            return lineBuffer.GetCurrentIndex();
        }

        public void SetCurrentIndex(int index)
        {
            lineBuffer.SetCurrentIndex(index);
            
            // 更新剪贴板为新的当前行
            if (lineBuffer.GetTotalLines() > 0)
            {
                string currentLine = lineBuffer.GetCurrentLine();
                clipboardProcessor.SetClipboard(currentLine);
                OnStatusChanged?.Invoke();
            }
        }

        public void Start()
        {
            string content = clipboardProcessor.ReadClipboard();
            originalClipboard = content; // 保存原始内容
            
            var lines = clipboardProcessor.SplitLines(content);
            lineBuffer.Initialize(lines);
            
            if (lineBuffer.GetTotalLines() > 0)
            {
                // 把第一行放到剪贴板，准备第一次粘贴
                string firstLine = lineBuffer.GetCurrentLine();
                clipboardProcessor.SetClipboard(firstLine);
                // 不要在这里 Advance，等第一次 Ctrl+V 后再移动
            }
            
            enabled = true;
            interceptor?.SetEnabled(true);
            OnStatusChanged?.Invoke();
        }

        public void Stop()
        {
            enabled = false;
            interceptor?.SetEnabled(false);
            
            // 还原原始剪贴板内容
            if (!string.IsNullOrEmpty(originalClipboard))
            {
                clipboardProcessor.SetClipboard(originalClipboard);
            }
            
            OnStatusChanged?.Invoke();
        }

        public void OnCtrlVPressed()
        {
            if (!enabled || lineBuffer.GetTotalLines() == 0 || processing)
                return;

            // 防止重复触发
            if ((DateTime.Now - lastPasteTime).TotalMilliseconds < PASTE_DELAY_MS)
                return;

            lastPasteTime = DateTime.Now;
            processing = true;

            // 延迟一下，让当前的粘贴完成，然后准备下一行
            Task.Run(() =>
            {
                try
                {
                    Thread.Sleep(50); // 等待当前粘贴完成
                    
                    // 如果启用自动回车，模拟按下回车键
                    if (autoEnter)
                    {
                        Thread.Sleep(50); // 再等一下确保粘贴完成
                        paster.SimulateEnter();
                    }
                    
                    // 移动到下一行
                    lineBuffer.Advance();
                    
                    // 在 UI 线程更新剪贴板（必须在 STA 线程）
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        string nextLine = lineBuffer.GetCurrentLine();
                        clipboardProcessor.SetClipboard(nextLine);
                    });
                    
                    OnStatusChanged?.Invoke();
                }
                catch { }
                finally
                {
                    processing = false;
                }
            });
        }

        public string GetStatus()
        {
            if (!enabled)
                return "已停止";
            
            if (lineBuffer.GetTotalLines() == 0)
                return "等待复制内容...";
            
            // 显示当前剪贴板中的行（即将要粘贴的行）
            return $"下次粘贴: 第 {lineBuffer.GetCurrentLineNumber()} 行 / 共 {lineBuffer.GetTotalLines()} 行";
        }

        public bool IsEnabled => enabled;
    }
}
