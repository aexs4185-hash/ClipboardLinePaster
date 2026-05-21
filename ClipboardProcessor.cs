using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ClipboardLinePaster
{
    public class ClipboardProcessor
    {
        public string ReadClipboard()
        {
            try
            {
                return Clipboard.GetText() ?? "";
            }
            catch
            {
                return "";
            }
        }

        public List<string> SplitLines(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return new List<string>();

            var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            return lines.Count > 0 ? lines : new List<string> { content };
        }

        public void SetClipboard(string text)
        {
            try
            {
                Clipboard.SetText(text);
            }
            catch { }
        }
    }
}
