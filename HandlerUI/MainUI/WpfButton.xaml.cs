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

namespace HandlerUI
{
    /// <summary>
    /// WpfButton.xaml 的交互逻辑
    /// </summary>
    public partial class WpfButton : UserControl
    {
        public event EventHandler Click;

        public WpfButton()
        {
            InitializeComponent();
        }
        public void SetSource(string fileName)
        {
            //var bmp = new BitmapImage(new Uri(fileName,UriKind.Relative));
            var bmp = new BitmapImage(new Uri(fileName));
            bmp.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
            Img.Source = bmp;
        }

        public string Text { get { return Txt.Text; } set { Txt.Text = value; } }

        public string GetText()
        {
            return Txt.Text;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Click != null)
            {
                Click.Invoke(sender, e);
            }
        }
    }
}
