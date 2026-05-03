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
using System.Windows.Shapes;

namespace Osterhase
{
    /// <summary>
    /// Interaction logic for NewPersonDialog.xaml
    /// </summary>
    public partial class NewPersonDialog : Window
    {
        public string Name { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }

        public NewPersonDialog()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (NameBox.Text == "" || LongitudeBox.Text == "" || LatitudeBox.Text == "")
            {
                return;
            }

            Name = NameBox.Text;
            Longitude = double.Parse(LongitudeBox.Text);
            Latitude = double.Parse(LatitudeBox.Text);

            DialogResult = true;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
