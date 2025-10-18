using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace L2_13092025KovalMK
    {public partial class MainWindow : Window
     { public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenDraw(object sender, RoutedEventArgs e)
        {
            DrawingWindow dw = new DrawingWindow();
            dw.Show();
        }

        private void MenuItem_Clicki(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Version: 0.0\n KovalMK", "About");
        }
        private void MenuItem_ClickC(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void Background_White(object sender, RoutedEventArgs e)
        {
            MainWindow1.Background = System.Windows.Media.Brushes.White;
        }
        private void Background_LightBlue(object sender, RoutedEventArgs e)
        {
            MainWindow1.Background = System.Windows.Media.Brushes.LightBlue;
        }
        private void Background_Beige(object sender, RoutedEventArgs e)
        {
            MainWindow1.Background = System.Windows.Media.Brushes.Beige;
        }
        private void Menu_MouseEnter(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem item)
                StatusText.Text = $"Menu Item: {item.Header}";
        }

        private void Menu_MouseLeave(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Done.";
        }

        private void Button_MouseEnter(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement btn && btn.ToolTip != null)
                StatusText.Text = btn.ToolTip.ToString();
        }

        private void Button_MouseLeave(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Done.";
        }


        
        }

}

