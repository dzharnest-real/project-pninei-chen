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

namespace ClientStudentMathHelpAi
{
    /// <summary>
    /// Interaction logic for Tafrit.xaml
    /// </summary>
    public partial class Tafrit : Window
    {
        public Tafrit()
        {
            InitializeComponent();
            txtPageTitle.Text = txtPageTitle.Text + Global.currentStudent.userName;
            if (Global.currentStudent.studentKita == "כיתה א")
            comboGrades.SelectedIndex = 0;
            if (Global.currentStudent.studentKita == "כיתה ב") 
            comboGrades.SelectedIndex = 1;
            if (Global.currentStudent.studentKita == "כיתה ג") 
            comboGrades.SelectedIndex = 2;
            if (Global.currentStudent.studentKita == "כיתה ד") 
            comboGrades.SelectedIndex = 3;
            frame1.Navigate(new Dashboard(Global.currentStudent.studentKita));

        }

        private void Dashboard_Selected(object sender, RoutedEventArgs e)
        {
            frame1.Navigate(new Dashboard(Global.currentStudent.studentKita));
            Dashboard.IsSelected = false;
        }

      
            private void Logout_Selected(object sender, RoutedEventArgs e)
        {
           
            MessageBox.Show("מתנתק מהמערכת... להתראות! 👋");

            MainWindow loginPage = new MainWindow();

            // 2. הצגת החלון החדש על המסך
            loginPage.Show();

            // 3. סגירת החלון הנוכחי (התפריט) כדי שלא יישאר פתוח ברקע
            Window.GetWindow(this)?.Close();
        }
       
        
        private void Edit_Profile_Selected(object sender, RoutedEventArgs e)
        {
            frame1.Navigate(new Edit_Profile());
        }
        

        private void comboGrades_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboGrades.SelectedItem != null)
            {
                // 1. שולפים את הכיתה שנבחרה
                string selectedGrade = ((ComboBoxItem)comboGrades.SelectedItem).Content.ToString();

                // 2. פותחים את הדאשבורד ושולחים לו את הכיתה
                // נניח של-Frame המרכזי שלך קוראים MainFrame
               frame1.Navigate(new Dashboard(selectedGrade));
            }
        }
        private void frame1_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {

        }
    }
    
}
