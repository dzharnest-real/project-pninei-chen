using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using ClientStudentMathHelpAi.ServiceMathHelpAi; // ודאי שה-using הזה מתאים לשם ה-Service שלך

namespace ClientStudentMathHelpAi
{
    public partial class TopicCard : UserControl
    {
        // משתנה שישמור את הנושא הספציפי שהכרטיס הזה מציג
        public Topic CurrentTopic { get; private set; }

        // הקונסטרקטור מקבל את הנושא ואת מחרוזת הצבע
        public TopicCard(Topic topic, string colorStr)
        {
            InitializeComponent();

            CurrentTopic = topic;
            txtTitle.Text = topic.nameTopic; // שותל את שם הנושא האמיתי בטקסט

            // המרת הסטרינג (למשל "#6C63FF") לצבע אמיתי של WPF
            Color themeColor = (Color)ColorConverter.ConvertFromString(colorStr);
            SolidColorBrush themeBrush = new SolidColorBrush(themeColor);

            // צביעת הפס התחתון והצל בצבע הדינמי שקיבלנו
            FooterBorder.Background = themeBrush;
            CardShadow.Color = themeColor;
        }

        // אירוע לחיצה על הכרטיס
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("בחרת בנושא: " + CurrentTopic.nameTopic + " (קוד: " + CurrentTopic.codeTopic + ")");

            // שליפת ה-NavigationService של העמוד הנוכחי כדי לעבור מסך
            NavigationService navService = NavigationService.GetNavigationService(this);
            if (navService != null)
            {
                // ניווט לעמוד הבא והעברת הנושא הנוכחי אליו בבטחה
                navService.Navigate(new StartPracticeSubTopic(CurrentTopic));
            }
        }
    }
}