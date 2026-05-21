using System;
using System.Collections.Generic;

namespace ClipboardLinePaster
{
    public class LineBuffer
    {
        private List<string> lines = new();
        private int currentIndex = 0;

        public void Initialize(List<string> newLines)
        {
            lines = newLines ?? new List<string>();
            currentIndex = 0;
        }

        public string GetCurrentLine()
        {
            if (lines.Count == 0) return "";
            return lines[currentIndex];
        }

        public int GetCurrentLineNumber()
        {
            return currentIndex + 1;
        }

        public int GetTotalLines()
        {
            return lines.Count;
        }

        public void Advance()
        {
            if (lines.Count > 0)
            {
                currentIndex = (currentIndex + 1) % lines.Count;
            }
        }

        public string GetStatus()
        {
            if (lines.Count == 0)
                return "等待复制内容...";
            return $"第 {GetCurrentLineNumber()} 行 / 共 {GetTotalLines()} 行";
        }

        public List<string> GetLines()
        {
            return new List<string>(lines);
        }

        public int GetCurrentIndex()
        {
            return currentIndex;
        }

        public void SetCurrentIndex(int index)
        {
            if (index >= 0 && index < lines.Count)
            {
                currentIndex = index;
            }
        }
    }
}
