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

namespace ClientStudentMathHelpAi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void btnenter_Click(object sender, RoutedEventArgs e)
        { Windowknissa windowknissa = new Windowknissa();
          windowknissa.Show();
          this.Close();

        }

        private void btngetstarted_Click(object sender, RoutedEventArgs e)
        {MessageBox.Show(Global.proxy.TestWordPicker());
            Windowbuilduser1 windowbuilduser1 = new Windowbuilduser1();
            windowbuilduser1.Show();
            this.Close();

        }
    }
}
