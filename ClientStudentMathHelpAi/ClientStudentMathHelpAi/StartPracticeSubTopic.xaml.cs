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
    /// Interaction logic for StartPracticeSubTopic.xaml
    /// </summary>
    public partial class StartPracticeSubTopic : Page
    {
        ServiceMathHelpAi.Topic x;

        public StartPracticeSubTopic(ServiceMathHelpAi.Topic c)
        {
            InitializeComponent();
            this.x = c;

            // נרשמים לאירוע Loaded כדי שהדף יתרענן בכל פעם שרואים אותו
            this.Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshUI();
        }

        public void RefreshUI()
        {
            // 1. מביאים את הציונים הכי מעודכנים מהשרת
            var userProgress = Global.proxy.GetProgressByStudent(Global.currentStudent).ToList();

            // 2. מנקים את ה-WrapPanel כדי שלא ייווצרו כפתורים כפולים
            wpSubTopic.Children.Clear();

            // 3. מביאים את רשימת תתי הנושאים
            List<ServiceMathHelpAi.SubTopic> lst = Global.proxy.GetAllSubTopicForTopic(x);

            // 4. בניית הכפתורים מחדש
            foreach (var i in lst)
            {
               
                var myScoreRecord = userProgress.FirstOrDefault(p => p.codeSubTopic.codeSubTopic == i.codeSubTopic);
                int score = (myScoreRecord != null) ? myScoreRecord.numberStars : 0;

                // יוצרים את הקונטרול עם הציון המעודכן
                wpSubTopic.Children.Add(new SubTopicControl(i, score));
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }
    }
}