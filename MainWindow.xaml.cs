using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace ClipboardLinePaster
{
    public partial class MainWindow : Window
    {
        private FeatureController controller = new();
        private KeyboardInterceptor interceptor = new();
        private LineSelectionWindow? selectionWindow = null;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
            this.Closing += MainWindow_Closing;
            
            controller.SetInterceptor(interceptor);
            controller.OnStatusChanged += UpdateDisplay;
            AutoEnterCheckBox.Checked += (s, e) => controller.SetAutoEnter(true);
            AutoEnterCheckBox.Unchecked += (s, e) => controller.SetAutoEnter(false);
            UpdateDisplay();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 注册低级键盘钩子
            interceptor.Register();
            interceptor.OnCtrlVPressed += () => controller.OnCtrlVPressed();
            interceptor.OnAltPressed += ShowLineSelection;
            interceptor.OnAltReleased += CloseLineSelection;

            // 定位到屏幕中上方
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            this.Left = (screenWidth - this.Width) / 2;
            this.Top = 50;
        }

        private void ShowLineSelection()
        {
            if (!controller.IsEnabled)
                return;

            Dispatcher.Invoke(() =>
            {
                if (selectionWindow != null)
                    return; // 已经打开了

                var lines = controller.GetLines();
                if (lines.Count == 0)
                    return;

                selectionWindow = new LineSelectionWindow();
                selectionWindow.SetLines(lines, controller.GetCurrentIndex());
                
                selectionWindow.OnLineHovered += (index) =>
                {
                    controller.SetCurrentIndex(index);
                };
                
                selectionWindow.Closed += (s, e) =>
                {
                    selectionWindow = null;
                };
                
                selectionWindow.ShowAtCenter();
            });
        }

        private void CloseLineSelection()
        {
            Dispatcher.Invoke(() =>
            {
                if (selectionWindow != null)
                {
                    selectionWindow.ConfirmSelection();
                    selectionWindow = null;
                }
            });
        }

        private void UpdateDisplay()
        {
            Dispatcher.Invoke(() =>
            {
                StatusText.Text = controller.GetStatus();
                
                if (controller.IsEnabled)
                {
                    StartBtn.Content = "✓ 已启用";
                    StartBtn.Background = System.Windows.Media.Brushes.LimeGreen;
                    StartBtn.IsEnabled = false; // 禁用按钮
                }
                else
                {
                    StartBtn.Content = "启用";
                    StartBtn.Background = System.Windows.Media.Brushes.Lime;
                    StartBtn.IsEnabled = true; // 启用按钮
                }
            });
        }

        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!controller.IsEnabled)
            {
                controller.Start();
            }
        }

        private void StopBtn_Click(object sender, RoutedEventArgs e)
        {
            controller.Stop();
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            if (controller.IsEnabled)
            {
                controller.Stop();
            }
            this.Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            interceptor.Unregister();
        }
    }
}
