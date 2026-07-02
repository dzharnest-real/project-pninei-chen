using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ManagerClient
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard1 : Page
    {
        public Dashboard1()
        {
            InitializeComponent();
        }
        private void AddTopic_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new AddTopic());
        }

        private void AddSubTopic_Click(object sender, RoutedEventArgs e)
        {
            // משתמש בבנאי הריק שמאפשר בחירת נושא בתוך הדף
            this.NavigationService.Navigate(new AddSubTopic());
        }

        private void AddTavnit_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new AddTavnit());
        }
    }
}
