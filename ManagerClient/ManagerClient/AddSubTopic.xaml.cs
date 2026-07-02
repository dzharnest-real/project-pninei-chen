using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ManagerClient.ServiceMathHelpAi;

namespace ManagerClient
{
    public partial class AddSubTopic : Page
    {
        Topic parentTopic = null; // אובייקט הנושא הראשי
        SubTopic st = new SubTopic();
        List<string> levels = new List<string> { "קל", "בינוני", "קשה", "מאתגר" };

        // בנאי 1: כשמגיעים מהתפריט הראשי
        public AddSubTopic()
        {
            InitializeComponent();
            PreparePage();

            // הגדרות תצוגה לבחירה ידנית
            lblSelectTopic.Visibility = Visibility.Visible;
            panelCurrentTopic.Visibility = Visibility.Collapsed;

            // טעינת כל הנושאים מה-Service
           
                comboTopics.ItemsSource = Global.proxy.GetAllTopic().ToList();
            comboTopics.Visibility = Visibility.Visible;
          
        }

        // בנאי 2: כשמגיעים ישירות אחרי הוספת נושא (מקבל את האובייקט)
        public AddSubTopic(Topic t)
        {
            InitializeComponent();
            PreparePage();

            parentTopic = t;
            topicNameDisplay.Text = t.nameTopic;
            lblSelectTopic.Visibility = Visibility.Collapsed;
            panelCurrentTopic.Visibility = Visibility.Visible;
           
        }

        private void PreparePage()
        {
           
            siyem.IsEnabled = false; // הכפתור נעול עד שתוסיפי לפחות תת-נושא אחד
        }

        private void hossef_Click(object sender, RoutedEventArgs e)
        {
           
            Topic selectedTopic = parentTopic ?? (Topic)comboTopics.SelectedItem;

            if (selectedTopic == null)
            {
                MessageBox.Show("אנא בחרי נושא אליו ישויכו התת-נושאים");
                return;
            }

            if (string.IsNullOrWhiteSpace(boxhachnesssubtopic.Text))
            { 
                sadehovanewsubtopic.Visibility = Visibility.Visible;
                return;
            }

           

          

            try
            {
                // בניית אובייקט תת-הנושא
                st = new SubTopic();
                st.codeSubTopic = Global.proxy.GetSubTopicNextKey();
                st.codeTopic = selectedTopic; // שיוך לנושא האבא
                st.nameSubTopic = boxhachnesssubtopic.Text;
                st.statusSubTopic = true;
               
                // שמירה בשרת
                Global.proxy.AddNewSubTopic(st);

                // הוספה הצליחה - נאפשר לסיים ולעבור לדף התבניות
                siyem.IsEnabled = true;

                MessageBox.Show($"תת הנושא '{st.nameSubTopic}' נשמר בהצלחה!");

                // איפוס שדות כדי שיהיה אפשר להוסיף עוד אחד באותו דף
                boxhachnesssubtopic.Text = "";
               
                boxhachnesssubtopic.BorderBrush = Brushes.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בשמירה: " + ex.Message);
            }
        }

        private void siyem_Click(object sender, RoutedEventArgs e)
        {
            // מעבר לדף תבנית - שולחים את הנושא (Topic) כפי שביקשת בסוף
            Topic targetTopic = parentTopic ?? (Topic)comboTopics.SelectedItem;

            if (targetTopic != null)
            {
                this.NavigationService.Navigate(new AddTavnit(targetTopic));
            }
            else
            {
                MessageBox.Show("חובה לבחור נושא לפני המעבר.");
            }
        }

        private void boxhachnesssubtopic_TextChanged(object sender, TextChangedEventArgs e)
        {
            sadehovanewsubtopic.Visibility = Visibility.Hidden;
            boxhachnesssubtopic.BorderBrush = Brushes.Gray;
        }

        private void comboTopics_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // עדכון הנושא הנבחר במידה ובאנו מהתפריט
            parentTopic = (Topic)comboTopics.SelectedItem;
        }
    }
}