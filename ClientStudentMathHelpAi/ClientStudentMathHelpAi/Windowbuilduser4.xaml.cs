using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Interaction logic for Windowbuilduser4.xaml
    /// </summary>
    public partial class Windowbuilduser4 : Window
    {
        bool doubleuser = false;
        public Windowbuilduser4()
        {
            InitializeComponent();
            this.DataContext = Global.currentStudent;
        }
        private void btnharchama_Click(object sender, RoutedEventArgs e)
        {
            // 1. איפוס משתני עזר בכל לחיצה
            doubleuser = false;

            // 2. בדיקה מול השרת אם האימייל כבר קיים
            if (!string.IsNullOrWhiteSpace(boxhachnessmail.Text))
            {
                if (Global.proxy.HasDoubleUsers(boxhachnessmail.Text))
                {
                    doubleuser = true;
                }
            }

            // 3. בדיקת תקינות מבנה האימייל (משתמש בפונקציה IsValidEmail שכתבת)
            bool isEmailValid = IsValidEmail(boxhachnessmail.Text);

            // 4. ריכוז כל השגיאות הלוגיות
            if (doubleuser || !isEmailValid ||
                string.IsNullOrWhiteSpace(boxhachnessmail.Text) ||
                string.IsNullOrWhiteSpace(boxhachnessprivatename.Text) ||
                string.IsNullOrWhiteSpace(boxhachnessfamilyname.Text) ||
                string.IsNullOrWhiteSpace(boxpassword.Text))
            {
                // הצגת הודעות רלוונטיות
                if (doubleuser)
                    MessageBox.Show("המשתמש כבר קיים במערכת");

                else if (!isEmailValid && !string.IsNullOrWhiteSpace(boxhachnessmail.Text))
                    MessageBox.Show("כתובת האימייל שהזנת אינה תקינה");

                // סימון שדות ריקים באדום והצגת הודעות ה"שדה חובה" (ה-TextBlock-ים שלך)
                if (string.IsNullOrWhiteSpace(boxhachnessmail.Text))
                {
                    boxhachnessmail.BorderBrush = Brushes.Red;
                    sadehovamail.Visibility = Visibility.Visible;
                }

                if (string.IsNullOrWhiteSpace(boxhachnessprivatename.Text))
                {
                    boxhachnessprivatename.BorderBrush = Brushes.Red;
                    sadehovaprivatename.Visibility = Visibility.Visible;
                }

                if (string.IsNullOrWhiteSpace(boxhachnessfamilyname.Text))
                {
                    boxhachnessfamilyname.BorderBrush = Brushes.Red;
                    sadehovafamilyname.Visibility = Visibility.Visible;
                }

                if (string.IsNullOrWhiteSpace(boxpassword.Text))
                {
                    boxpassword.BorderBrush = Brushes.Red;
                    sadehovapassword.Visibility = Visibility.Visible;
                }

                return; // עוצרים כאן ולא ממשיכים לשרת אם יש שגיאה
            }

            // 5. אם הכל תקין - עדכון הנתונים ושליחה לשרת
            try
            {
                // כאן אני מניח ש-Global.currentStudent כבר קיים אצלך
                Global.currentStudent.studentEmail = boxhachnessmail.Text;
                Global.currentStudent.codeStudent = Global.proxy.GetStudentNextKey();

                // חיבור שם פרטי ומשפחה עם רווח ביניהם
                Global.currentStudent.userName = boxhachnessprivatename.Text + " " + boxhachnessfamilyname.Text;

                Global.currentStudent.secretCodeStudent = boxpassword.Text;
                Global.currentStudent.statusStudent = true;

                // שליחה לשרת
                Global.proxy.AddNewStudent(Global.currentStudent);

                MessageBox.Show("נרשמת בהצלחה! 🎉");

                // מעבר לחלון החגיגה
                WindowHagiga mainWindow2 = new WindowHagiga();
                mainWindow2.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("אופס! הייתה שגיאה בתקשורת עם השרת: " + ex.Message);
            }
        }


        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            // פתיחת חלון הפתיחה או חלון הכניסה (תלוי מאיפה הגיעו לכאן)
            // אם הגעת מ-MainWindow:
           Windowbuilduser1 home = new Windowbuilduser1();
            home.Show();

            this.Close();
        }

        private void boxhachnessmail_TextChanged(object sender, TextChangedEventArgs e)
        {
            boxhachnessmail.BorderBrush= null;
           
            doubleuser = false;
            sadehovamail.Visibility = Visibility.Hidden;
        }
        private void boxhachnessprivatename_TextChanged(object sender, TextChangedEventArgs e)
        {
            boxhachnessprivatename.BorderBrush = null;
           
            sadehovaprivatename.Visibility = Visibility.Hidden;

        }
        private void boxhachnessfamilyname_TextChanged(object sender, TextChangedEventArgs e)
        {
            boxhachnessfamilyname.BorderBrush = null;
           
            sadehovafamilyname.Visibility = Visibility.Hidden; 
        }
        private void boxpassword_TextChanged(object sender, TextChangedEventArgs e)
        {
            boxpassword.BorderBrush = null;
           
            sadehovapassword.Visibility = Visibility.Hidden;
        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // תבנית שבודקת מבנה בסיסי של אימייל
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

    }
}

  
        
    
