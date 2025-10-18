using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;

namespace L2_13092025KovalMK
{
    public partial class DrawingWindow : Window
    {
        public DrawingWindow()
        {
            InitializeComponent();

            InkField.DefaultDrawingAttributes.Color = Colors.Black;
            InkField.DefaultDrawingAttributes.Width = 3;
            InkField.DefaultDrawingAttributes.Height = 3;
        }

        private void ColorSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InkField.EditingMode == InkCanvasEditingMode.Ink)
            {
                string colorName = (ColorSelector.SelectedItem as ComboBoxItem)?.Content.ToString();
                InkField.DefaultDrawingAttributes.Color = (Color)ColorConverter.ConvertFromString(colorName);
            }
        }

        private void Mode_Checked(object sender, RoutedEventArgs e)
        {
            if (DrawMode.IsChecked == true)
                InkField.EditingMode = InkCanvasEditingMode.Ink;
            else if (EditMode.IsChecked == true)
                InkField.EditingMode = InkCanvasEditingMode.Select;
            else if (EraseMode.IsChecked == true)
                InkField.EditingMode = InkCanvasEditingMode.EraseByStroke;
        }
    }
}
