using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TelHai.CS.CsharpCourse.Events
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //1.define the delegate for the event
        public event EventHandler<Color> ColorChange;
        public MainWindow()
        {
            InitializeComponent();
            GetColors();
            this.Title += " " + Environment.ProcessId.ToString()+" - "
                + Environment.MachineName.ToString()+" - " + Environment.OSVersion.ToString()
                + Guid.NewGuid().ToString();
        }
        
        private void GetColors()
        {
            //use reflaction to get all the colors from the Colors class
            var colorsProps = typeof(Colors).GetProperties(BindingFlags.Public | BindingFlags.Static);
            
            //create an anonymous object with the color name and brush property
            var colors = colorsProps.Select(p => new
            {
                Name = p.Name,   //+"("+p?.GetValue(null).ToString()+")"
                Brush = new SolidColorBrush((Color)p.GetValue(null))
            })
            .OrderBy(c => c.Name)
            .ToList();

            //bind to list box
            this.lstColors.ItemsSource = colors;


        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender">the object invoker</param>
        /// <param name="e">dara object related to the event </param>
        private void lstColors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { 
            if(sender is ListBox lb && lb.SelectedItem is not null)
            {
                dynamic selectedColor = lb.SelectedItem;
                if(selectedColor.Brush is SolidColorBrush brushColor)
                {
                    Color colorSelected = brushColor.Color;
                    //raise the custom event
                    if (ColorChange != null)
                    {
                        ColorChange.Invoke(this, colorSelected);
                    }
                }
            }
        }

        private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //03 subscribe to the event
            SubWindow subWindow = new SubWindow();
            this.ColorChange += subWindow.MainWindow_ColorChange;
            subWindow.Show();

        }

        
    }
}