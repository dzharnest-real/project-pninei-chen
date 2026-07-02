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
    /// Interaction logic for Edit_Profile.xaml
    /// </summary>
    public partial class Edit_Profile : Page
    {
        // רשימת הכיתות
        List<string> kitot = new List<string> { "כיתה א", "כיתה ב", "כיתה ג", "כיתה ד" };

        public Edit_Profile()
        {
            InitializeComponent();

            // 1. מילוי הקומבובוקס
            comboKita.ItemsSource = kitot;

            // 2. טעינת נתוני התלמיד
            if (Global.currentStudent != null)
            {
                txtStudentName.Text = Global.currentStudent.userName;
                txtStudentEmail.Text = Global.currentStudent.studentEmail;

                // סימון הכיתה הנוכחית של התלמיד בקומבובוקס
                comboKita.SelectedItem = Global.currentStudent.studentKita;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // עדכון הפרטים
            Global.currentStudent.userName = txtStudentName.Text;
            Global.currentStudent.studentEmail = txtStudentEmail.Text;
            Global.currentStudent.studentKita = comboKita.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(txtStudentPass.Password))
                Global.currentStudent.secretCodeStudent = txtStudentPass.Password;

          
            Global.proxy.UpdateStudent(Global.currentStudent);
            
                MessageBox.Show("הפרופיל עודכן! חוזרים לתפריט...");
                GoBackToMenu();
            
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            GoBackToMenu();
        }

        private void GoBackToMenu()
        {
            // ניווט חזרה לדאשבורד (תעבירי את הכיתה המעודכנת)
            this.NavigationService.Navigate(new Dashboard(Global.currentStudent.studentKita));
        }
    }
}
