using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ClipboardLinePaster
{
    public partial class LineSelectionWindow : Window
    {
        public int SelectedIndex { get; private set; } = -1;
        public event Action<int>? OnLineHovered;
        public event Action<int>? OnLineSelected;

        public LineSelectionWindow()
        {
            InitializeComponent();
            LineListBox.MouseMove += LineListBox_MouseMove;
        }

        public void SetLines(List<string> lines, int currentIndex)
        {
            LineListBox.Items.Clear();
            for (int i = 0; i < lines.Count; i++)
            {
                string prefix = (i == currentIndex) ? "► " : "  ";
                LineListBox.Items.Add($"{prefix}{i + 1}. {lines[i]}");
            }
            
            if (currentIndex >= 0 && currentIndex < lines.Count)
            {
                LineListBox.SelectedIndex = currentIndex;
                LineListBox.ScrollIntoView(LineListBox.Items[currentIndex]);
            }
        }

        private void LineListBox_MouseMove(object sender, MouseEventArgs e)
        {
            var item = GetItemAtPosition(e.GetPosition(LineListBox));
            if (item != null)
            {
                int index = LineListBox.Items.IndexOf(item);
                if (index >= 0)
                {
                    LineListBox.SelectedIndex = index;
                    SelectedIndex = index;
                    OnLineHovered?.Invoke(index);
                }
            }
        }

        public void ConfirmSelection()
        {
            if (SelectedIndex >= 0)
            {
                OnLineSelected?.Invoke(SelectedIndex);
            }
            this.Close();
        }

        private object? GetItemAtPosition(Point position)
        {
            var element = LineListBox.InputHitTest(position) as DependencyObject;
            while (element != null)
            {
                if (element is ListBoxItem item)
                    return item.Content;
                element = System.Windows.Media.VisualTreeHelper.GetParent(element);
            }
            return null;
        }

        public void ShowAtCenter()
        {
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;
            this.Left = (screenWidth - this.Width) / 2;
            this.Top = (screenHeight - this.Height) / 2;
            this.Show();
        }
    }
}
