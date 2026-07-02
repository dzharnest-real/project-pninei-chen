using ClientStudentMathHelpAi.ServiceMathHelpAi;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace ClientStudentMathHelpAi
{
    public partial class SubTopicControl : UserControl
    {
        ServiceMathHelpAi.SubTopic currentSubTopic;
        int currentStars = 0; 

        public SubTopicControl(ServiceMathHelpAi.SubTopic st, int score)
        {
            InitializeComponent();
            this.currentSubTopic = st;
            this.currentStars = score; 

            txtSubTopicName.Text = st.nameSubTopic;

            // טעינת תמונה (נשאר אותו דבר)
            if (!string.IsNullOrEmpty(st.imageSubTopic))
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage(new Uri(st.imageSubTopic, UriKind.RelativeOrAbsolute));
                    imgSubTopic.ImageSource = bitmap;
                    txtDefaultIcon.Visibility = Visibility.Collapsed;
                }
                catch
                {
                    txtDefaultIcon.Visibility = Visibility.Visible;
                }
            }

            // עדכון התצוגה לפי מספר הכוכבים
            UpdateStarsDisplay(currentStars);
        }

        private void UpdateStarsDisplay(int starsCount)
        {
            // עוברים על 3 הכוכבים שיש ב-UI
            for (int i = 0; i < 3; i++)
            {
                if (StarsPanel.Children[i] is TextBlock star)
                {
                    if (i < starsCount)
                    {
                        star.Text = "★"; // כוכב מלא
                        star.Foreground = Brushes.Gold;
                    }
                    else
                    {
                        star.Text = "☆"; // כוכב ריק
                        star.Foreground = Brushes.Gray;
                    }
                }
            }
        }

        private void btnMain_Click(object sender, RoutedEventArgs e)
        {
            if (this.currentSubTopic != null)
            {
              
                int nextLevel = currentStars + 1;

                if (nextLevel > 3) nextLevel = 3; // שלא יעבור את רמה 3

                NavigationService nav = NavigationService.GetNavigationService(this);
                // שולחים את תת-הנושא ואת הרמה המחושבת
                nav.Navigate(new StartPracticeTargil(currentSubTopic, nextLevel));
            }
        }
    }
}