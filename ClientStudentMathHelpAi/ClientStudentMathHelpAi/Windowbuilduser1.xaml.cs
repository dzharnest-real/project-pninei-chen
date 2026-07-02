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
    /// Interaction logic for Windowbuilduser1.xaml
    /// </summary>
    public partial class Windowbuilduser1 : Window
    {
    
        public Windowbuilduser1()
        {
            InitializeComponent();
            Global.currentStudent= new ServiceMathHelpAi.Student();
        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            // אם את רוצה לחזור למסך ההרשמה (נניח שקראת לו WindowSignUp או משהו דומה)
            // הערה: חשוב לוודא ששם המחלקה של חלון ההרשמה נכון
            MainWindow backWindow = new MainWindow();
            backWindow.Show();

            // סגירת החלון הנוכחי של בחירת כיתה
            this.Close();
        }
        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
           if(raddiobuttonkitayoud.IsChecked==true)
                Global.currentStudent.studentKita = "כיתה ב";
            if (raddiobuttonkitateth.IsChecked == true)
                Global.currentStudent.studentKita = "כיתה א";
            if (raddiobuttonkitayoudaleph.IsChecked == true)
                Global.currentStudent.studentKita = "כיתה ג";
            if (raddiobuttonkitayoudbeth.IsChecked == true)
                Global.currentStudent.studentKita = "כיתה ד";
            if (Global.currentStudent.studentKita== null)
                MessageBox.Show("בחר כיתה");
            else
            {
                Windowbuilduser4 windowbuilduser4 = new Windowbuilduser4();
                windowbuilduser4.Show();
                this.Close();
            }
        }

    

      
    }
}
