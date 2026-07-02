using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ManagerClient.ServiceMathHelpAi;

namespace ManagerClient
{
    public partial class Delete : Page
    {
        public Delete()
        {
            InitializeComponent();
            LoadAllData();
        }

        // טעינת רשימת הנושאים לכל תיבות הסטטוס הרלוונטיות בלשוניות השונות
        private void LoadAllData()
        {
            try
            {
                var allTopics = Global.proxy.GetAllTopic().ToList();

                cbTopics.ItemsSource = allTopics;             // לשונית 1
                cbTopicsForSub.ItemsSource = allTopics;      // לשונית 2
                cbTopicsForTemplate.ItemsSource = allTopics; // לשונית 3
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בטעינת הנתונים מהשרת: " + ex.Message, "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // בלשונית תת-נושא: כשבוחרים נושא, מציגים את תתי הנושאים שלו
        private void cbTopicsForSub_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbTopicsForSub.SelectedItem is Topic selectedTopic)
            {
                try
                {
                    cbSubTopics.ItemsSource = Global.proxy.GetAllSubTopicForTopic(selectedTopic).ToList();
                }
                catch { }
            }
        }

        // בלשונית תבנית: כשבוחרים נושא, מציגים את תתי הנושאים שלו בשביל הסינון הבא
        private void cbTopicsForTemplate_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbTopicsForTemplate.SelectedItem is Topic selectedTopic)
            {
                try
                {
                    cbSubTopicsForTemplate.ItemsSource = Global.proxy.GetAllSubTopicForTopic(selectedTopic).ToList();
                    cbTemplates.ItemsSource = null;
                }
                catch { }
            }
        }

        // בלשונית תבנית: כשבוחרים תת-נושא, מציגים את התבניות שלו
        private void cbSubTopicsForTemplate_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbSubTopicsForTemplate.SelectedItem is SubTopic selectedSubTopic)
            {
                try
                {ServiceMathHelpAi.Student s= new ServiceMathHelpAi.Student();
                    cbTemplates.ItemsSource = Global.proxy.GetAllTAvnitForSubTopic(selectedSubTopic).ToList();
                }
                catch { }
            }
        }

        // 1. כפתור מחיקת נושא
        private void btnDeleteTopic_Click(object sender, RoutedEventArgs e)
        {
            if (cbTopics.SelectedItem is Topic selectedTopic)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"🚨 אזהרה חמורה!\n\nמחיקת הנושא '{selectedTopic.nameTopic}' תמחק לצמיתות את כל תתי-הנושאים, התבניות, התרגילים, והציונים של התלמידים הקשורים אליו!\n\nהאם את בטוחה שברצונך להמשיך?",
                    "אישור מחיקה מלאה", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Global.proxy.CompletelyDeleteTopic(selectedTopic);
                        MessageBox.Show("הנושא וכל תכולתו נמחקו בהצלחה! 🗑️", "הצלחה");
                        LoadAllData(); // מרענן את כל התיבות במערכת
                        cbSubTopics.ItemsSource = null;
                    }
                    catch (Exception ex) { MessageBox.Show("המחיקה נכשלה: " + ex.Message); }
                }
            }
            else { MessageBox.Show("נא לבחור נושא תקין."); }
        }

        // 2. כפתור מחיקת תת-נושא
        private void btnDeleteSubTopic_Click(object sender, RoutedEventArgs e)
        {
            if (cbSubTopics.SelectedItem is SubTopic selectedSubTopic)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"🚨 אישור מחיקה\n\nהאם את בטוחה שברצונך למחוק את תת-הנושא '{selectedSubTopic.nameSubTopic}'? הנושא הגדול שלו לא ייפגע!",
                    "אישור מחיקת תת-נושא", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Global.proxy.CompletelyDeleteSubTopic(selectedSubTopic);
                        MessageBox.Show("תת-הנושא נמחק בהצלחה! 🗑️", "הצלחה");

                        // ריענון התיבה הנוכחית
                        if (cbTopicsForSub.SelectedItem is Topic currentTopic)
                        {
                            cbSubTopics.ItemsSource = Global.proxy.GetAllSubTopicForTopic(currentTopic).ToList();
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("המחיקה נכשלה: " + ex.Message); }
                }
            }
            else { MessageBox.Show("נא לבחור תת-נושא."); }
        }

        // 3. כפתור מחיקת תבנית
        private void btnDeleteTemplate_Click(object sender, RoutedEventArgs e)
        {
            if (cbTemplates.SelectedItem is Tavnit selectedTavnit)
            {
                MessageBoxResult result = MessageBox.Show(
                    "האם את בטוחה שברצונך למחוק את תבנית השאלה הזו?",
                    "אישור מחיקת תבנית", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Global.proxy.CompletelyDeleteTavnit(selectedTavnit);
                        MessageBox.Show("התבנית נמחקה בהצלחה! 🗑️", "הצלחה");

                        // ריענון רשימת התבניות
                        if (cbSubTopicsForTemplate.SelectedItem is SubTopic currentSubTopic)
                        {
                            cbTemplates.ItemsSource = Global.proxy.GetAllTAvnitForSubTopic(currentSubTopic).ToList();
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("המחיקה נכשלה: " + ex.Message); }
                }
            }
            else { MessageBox.Show("נא לבחור תבנית."); }
        }

        // 4. כפתור חזרה לדף הבית
        private void btnBackToHome_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null)
            {
                this.NavigationService.Navigate(new Dashboard());
            }
        }
    }
}