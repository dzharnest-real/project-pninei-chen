using ManagerClient.ServiceMathHelpAi;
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

namespace ManagerClient
{
    /// <summary>
    /// Interaction logic for AddTopic.xaml
    /// </summary>
    public partial class AddTopic : Page
    {
        ServiceMathHelpAi.Topic t = new ServiceMathHelpAi.Topic();
        bool doubletopics = false;
        public AddTopic()
        {
            InitializeComponent();
            List<string> kitotList = new List<string>();
            kitotList.Add("כיתה א");
            kitotList.Add("כיתה ב");
            kitotList.Add("כיתה ג");
            kitotList.Add("כיתה ד");

            boxhachnesskitatopic.ItemsSource = kitotList;
        }

        private void boxhachnesstopic_TextChanged(object sender, TextChangedEventArgs e)
        {
            boxhachnesstopic.BorderBrush = null;

            doubletopics = false;
            sadehovatopic.Visibility = Visibility.Hidden;
        }

        private void addtopic_Click(object sender, RoutedEventArgs e)
        {

            if (Global.proxy.DoubleTopics(boxhachnesstopic.Text) || boxhachnesstopic.Text == "" || boxhachnesskitatopic.SelectedItem == null)
            {
                if (Global.proxy.DoubleTopics(boxhachnesstopic.Text))
                {
                    MessageBox.Show("הנושא כבר קיים במערכת");
                    doubletopics = true;
                }
                if (boxhachnesstopic.Text == "")
                {
                    boxhachnesstopic.BorderBrush = Brushes.Red;

                    sadehovatopic.Visibility = Visibility.Visible;

                }
                if (boxhachnesskitatopic.SelectedItem == null)
                {
                    boxhachnesskitatopic.BorderBrush = Brushes.Red;
                    sadehovakitatopic.Visibility = Visibility.Visible;
                }

            }
            else
            {
                try
                {
                    t.codeTopic = Global.proxy.GetTopicNextKey();
                    t.nameTopic = boxhachnesstopic.Text;
                    t.kitaTopic = boxhachnesskitatopic.Text;
                    t.statusTopic = true;

                    Global.proxy.AddTopic(t);
                    MessageBox.Show("הנושא נשמר בהצלחה");
                    this.NavigationService.Navigate(new AddSubTopic(t));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                this.NavigationService.Navigate(new AddSubTopic(t));

            }
        }


        private void boxhachnesskitatopic_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            boxhachnesskitatopic.BorderBrush = null;


            sadehovakitatopic.Visibility = Visibility.Hidden;
        }


    }
}
