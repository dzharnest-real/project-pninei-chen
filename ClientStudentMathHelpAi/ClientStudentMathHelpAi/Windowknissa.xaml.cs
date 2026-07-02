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
using System.Xml.Linq;


    /// <summary>
    /// Interaction logic for Windowknissa.xaml
    /// </summary>
    using System;
    using System.Windows;
    using System.Windows.Media;

    namespace ClientStudentMathHelpAi
    {
        public partial class Windowknissa : Window
        {
            public Windowknissa()
            {
                InitializeComponent();
            }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            // פתיחת חלון ראשי (שנינו שקוראים לו MainWindow)
            MainWindow home = new MainWindow();
            home.Show();

            // סגירת חלון הכניסה הנוכחי
            this.Close();
        }
        private void btnlogin_Click(object sender, RoutedEventArgs e)
            {
                // 1. בדיקת שדות ריקים לפני שבכלל פונים לשרת (חוסך זמן ומשפר UX)
                if (string.IsNullOrWhiteSpace(boxhachnessusername.Text) || string.IsNullOrWhiteSpace(boxpassword.Password))
                {
                    MessageBox.Show("נא להזין אימייל וסיסמה");
                    return;
                }

                try
                {
                    // 2. בדיקה מול השרת האם המשתמש קיים והסיסמה נכונה
                    if (Global.proxy.CheckStudent(boxhachnessusername.Text, boxpassword.Password))
                    {
                        // 3. שליפת האובייקט המלא של הסטודנט ושמירתו במשתנה הגלובלי
                        // זה כולל את הקוד שלו, השם, הכיתה וכל מה ששמור במסד הנתונים
                        Global.currentStudent = Global.proxy.FindStudentincurrentSignIn(boxhachnessusername.Text, boxpassword.Password);

                        if (Global.currentStudent != null)
                        {
                            // 4. פתיחת התפריט
                            // אם ה-Constructor של התפריט דורש פרמטרים, אפשר להעביר אותם כאן
                            // למשל: Tafrit p = new Tafrit(Global.currentStudent.Kita);
                            Tafrit p = new Tafrit();
                            p.Show();

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("שגיאה בטעינת נתוני המשתמש");
                        }
                    }
                    else
                    {
                        MessageBox.Show("כתובת מייל או סיסמה שגויים");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("שגיאה בהתחברות: " + ex.Message);
                }
            }
        }
    }
