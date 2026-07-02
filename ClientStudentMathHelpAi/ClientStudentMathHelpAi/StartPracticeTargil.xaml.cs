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
using System.Xml.Linq;

namespace ClientStudentMathHelpAi
{
    public partial class StartPracticeTargil : Page
    {
        List<ServiceMathHelpAi.Targil> tar = new List<ServiceMathHelpAi.Targil>();
        int current = 0;
        int goodanswer = 0;
        ServiceMathHelpAi.SubTopic t1;

        public StartPracticeTargil(ServiceMathHelpAi.SubTopic t, int level)
        {
            InitializeComponent();
            t1 = t;

            int currentLevel = level;
            List<ServiceMathHelpAi.Tavnit> templates = Global.proxy.GetAllTAvnitForSubTopic(t1).ToList();
            var filteredTemplates = templates.Where(temp => temp.levelTavnit == currentLevel).ToList();

            // תיקון יצירת התרגילים: מייצרים תרגילי מטרה (למשל 9 תרגילים)
            // גם אם יש רק 2 תבניות ב-DB, הלולאה הזו תמשיך לקחת אותן בסבב עד שנגיע ל-9!
            if (filteredTemplates != null && filteredTemplates.Count > 0)
            {
                int targetNumberOfQuestions = 9;  
                int templateIndex = 0;

                while (tar.Count < targetNumberOfQuestions)
                {
                    var currentTemplate = filteredTemplates[templateIndex];

                    ServiceMathHelpAi.Targil newTar = Global.proxy.MakeTargilFromTavnit(currentTemplate);
                    if (newTar != null)
                    {
                        tar.Add(newTar);
                    }

                    // עוברים לתבנית הבאה, ואם הגענו לסוף הרשימה - חוזרים להתחלה (סבב מחזורי)
                    templateIndex = (templateIndex + 1) % filteredTemplates.Count;
                }
            }

           
            pbProgress.Minimum = 0;
            pbProgress.Maximum = tar.Count;
            pbProgress.Value = 0; // 

            // הצגת השאלה הראשונה
            if (tar.Count > 0)
            {
                name.Text = tar[current].textTargil;
            }
            else
            {
                name.Text = "אוי, לא נמצאו תבניות מתאימות לרמה זו בבסיס הנתונים.";
            }
        }

        private void ShowNextQuestion()
        {
            if (current < tar.Count)
            {
                name.Text = tar[current].textTargil;
                answer.Value = 0;
            }
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            //  אם הרשימה ריקה בטעות, שלא יקרוס
            if (tar.Count == 0) return;

            bool isCorrect = false;

            // בדיקה אם התשובה נכונה
            if (answer.Value.ToString() == tar[current].textAnswer)
            {
                goodanswer++;
                isCorrect = true;
            }

            
            try
            {
                ServiceMathHelpAi.StudentTargil st = new ServiceMathHelpAi.StudentTargil();
                st.codeStudent = Global.currentStudent;
                st.codeTargil = tar[current];
                st.goodAnswer = isCorrect;
                st.taarih = DateTime.Now;
                Global.proxy.AddNewStudentTargil(st);
            }
            catch { /* שגיאת תקשורת שקטה */ }

            // קידום השאלה ועדכון ה-ProgressBar
            current++;
            pbProgress.Value = current;

            if (current < tar.Count)
            {
                ShowNextQuestion();
            }
            else
            {
                // סיום המשימה
             

                if (goodanswer >= 7)
                {
                    name.Text = $"כל הכבוד! עברת את השיעור!\nקיבלת כוכב חדש! ⭐";
                }
                else
                {
                    name.Text = "סיימת את התרגול. נסה שוב כדי להשתפר ולקבל כוכב!";
                }

                btnSave.Visibility = Visibility.Collapsed;
                btnFinish.Visibility = Visibility.Visible;
                answer.Visibility = Visibility.Collapsed;
                btnShowExplanation.Visibility = Visibility.Hidden;
                tshuva.Visibility = Visibility.Hidden;
            }
        }

        private void btnFinish_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Global.proxy.UpdateStudentScore(Global.currentStudent, t1, goodanswer);
                MessageBox.Show("כל הכבוד! ההישגים שלך נשמרו ⭐");

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("הייתה בעיה בשמירת הציון, אבל תרגלת נהדר!");
                this.NavigationService.GoBack();
            }
        }

       

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "אוי חבל... ☹️\nאם תצא עכשיו, כל ההתקדמות בשיעור הזה לא תישמר.\nאתה בטוח שאתה רוצה להפסיק?",
                "ביטול תרגול",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
        }

        private void btnShowExplanation_Click(object sender, RoutedEventArgs e)
        {
            // הגנה למקרה שאין תרגילים ברשימה
            if (tar.Count == 0 || current >= tar.Count) return;

            
            string currentExplanation = tar[current].codeTavnit.textExplanation;

            // בדיקה אם ההסבר ריק או לא קיים
            if (string.IsNullOrWhiteSpace(currentExplanation))
            {
                currentExplanation = "אין הסבר";
            }

            MessageBox.Show(
                currentExplanation,
                "הסבר ממוקד 💡",
                MessageBoxButton.OK,
                MessageBoxImage.Information,
                MessageBoxResult.OK,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }
    }
}
    