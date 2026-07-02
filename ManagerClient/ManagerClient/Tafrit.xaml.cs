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

namespace ManagerClient
{
    /// <summary>
    /// Interaction logic for Tafrit.xaml
    /// </summary>
    public partial class Tafrit : Window
    {
        public Tafrit()
        {
            InitializeComponent();
            frame1.Navigate(new Dashboard()); // הדאשבורד נטען ישר על ההתחלה
        }

        private void AddTopic_Selected(object sender, RoutedEventArgs e)
        {
            this.frame1.Navigate(new AddTopic());
        }

        private void AddSubTopic_Selected(object sender, RoutedEventArgs e)
        {
            this.frame1.Navigate(new AddSubTopic());
        }

        private void Addtavnit_Selected(object sender, RoutedEventArgs e)
        {
            this.frame1.Navigate(new AddTavnit());
        }
        private void Delete_Selected(object sender, RoutedEventArgs e)
        {
            this.frame1.Navigate(new Delete());
        }
        private void Home_Selected(object sender, RoutedEventArgs e)
        {
            this.frame1.Navigate(new Dashboard1());
        }

    }
}
