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
using ClientStudentMathHelpAi.ServiceMathHelpAi;

namespace ClientStudentMathHelpAi
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class StudentHome : Page
    {


        // משתנה שישמור את הכיתה לשימוש בכל הדף
        private string _selectedKita;

        // הקונסטרקטור שקיבלת
        public StudentHome(string kita)
        {

            InitializeComponent();
            _selectedKita = kita;



            LoadTopics(kita);
        }
        private void LoadTopics(string kita)
        {
            CardsContainer.Children.Clear();
            List<ServiceMathHelpAi.Topic> lst = Global.proxy.GetAllTopicByKita(kita);

            // פלטת צבעים שמתאימה לרקע של אפליקציה לימודית מודרנית
            string[] colors = {
    "#6C63FF", // סגול עמוק (צבע ראשי)
        "#845EF7", // סגול לילך
        "#5C7CFA", // כחול רויאל
        "#339AF0", // כחול שמיים
        "#22B8CF", // טורקיז
        "#FF85EB"  // ורוד מסטיק (להוספת עניין)
    };

            int colorIndex = 0;

            foreach (var topic in lst)
            {
                string selectedColor = colors[colorIndex % colors.Length];

                // שליחת הצבע לפונקציית יצירת הכרטיס
                Button card = CreateTopicCard(topic, selectedColor);
                CardsContainer.Children.Add(card);

                colorIndex++;
            }
        }

        private Button CreateTopicCard(Topic topic, string color)
        {
            // המרת הסטרינג לצבע אמיתי של WPF לשימוש חוזר
            System.Windows.Media.Color themeColor = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color);
            System.Windows.Media.SolidColorBrush themeBrush = new System.Windows.Media.SolidColorBrush(themeColor);

            // יצירת הכפתור הראשי
            Button btn = new Button
            {
                Background = System.Windows.Media.Brushes.Transparent,
                BorderThickness = new System.Windows.Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand,
                Margin = new System.Windows.Thickness(15),
                Tag = topic
            };
            btn.Click += btn_Click;

            // המסגרת של הכרטיס
            Border border = new Border
            {
                Background = System.Windows.Media.Brushes.White,
                CornerRadius = new System.Windows.CornerRadius(25),
                Height = 220,
                Width = 190,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 20,
                    Opacity = 0.2, // העליתי מעט את האטימות לצל צבעוני נוכח יותר
                    ShadowDepth = 4,
                    Color = themeColor // הצל עכשיו בצבע של הכרטיס!
                }
            };

            Grid cardContent = new Grid();

            StackPanel infoPanel = new StackPanel
            {
                VerticalAlignment = System.Windows.VerticalAlignment.Center,
                Margin = new System.Windows.Thickness(0, 0, 0, 20)
            };

            TextBlock iconDisplay = new TextBlock
            {
                Text = "📚",
                FontSize = 45,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                Margin = new System.Windows.Thickness(0, 0, 0, 10)
            };

            TextBlock titleDisplay = new TextBlock
            {
                Text = topic.nameTopic,
                FontSize = 18,
                FontWeight = System.Windows.FontWeights.Black,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#333333")),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                TextWrapping = System.Windows.TextWrapping.Wrap,
                TextAlignment = System.Windows.TextAlignment.Center
            };

            infoPanel.Children.Add(iconDisplay);
            infoPanel.Children.Add(titleDisplay);

            // פס תחתון מעוצב עם צבע דינמי
            Border footer = new Border
            {
                Background = themeBrush, // משתמש בצבע שהתקבל בפרמטר
                Height = 45,
                VerticalAlignment = System.Windows.VerticalAlignment.Bottom,
                CornerRadius = new System.Windows.CornerRadius(0, 0, 25, 25)
            };

            footer.Child = new TextBlock
            {
                Text = "התחל ללמוד 🚀",
                Foreground = System.Windows.Media.Brushes.White,
                FontWeight = System.Windows.FontWeights.Bold,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                VerticalAlignment = System.Windows.VerticalAlignment.Center
            };

            cardContent.Children.Add(infoPanel);
            cardContent.Children.Add(footer);
            border.Child = cardContent;
            btn.Content = border;

            return btn;
        }
        private void btn_Click(object sender, RoutedEventArgs e)
        {
            Button b = (Button)sender;
            Topic selected = (Topic)b.Tag; // שולפים את האובייקט המלא

            MessageBox.Show("בחרת בנושא: " + selected.nameTopic + " (קוד: " + selected.codeTopic + ")");

            // כאן את עוברת לדף התרגול ושולחת לו את קוד הנושא
            NavigationService.Navigate(new StartPracticeSubTopic(selected));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //NavigationService nav = NavigationService.GetNavigationService(this);
            //nav.Navigate(new Dashboard(_selectedKita));

        }
    }
}
