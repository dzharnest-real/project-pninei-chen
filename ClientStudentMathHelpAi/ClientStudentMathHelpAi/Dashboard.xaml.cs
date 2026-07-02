using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ClientStudentMathHelpAi.ServiceMathHelpAi;

namespace ClientStudentMathHelpAi
{
    public partial class Dashboard : Page
    {
        private string _selectedKita;

        public Dashboard(string kita)
        {
            InitializeComponent();
            _selectedKita = kita;

            LoadTopics(kita);
        }

        private void LoadTopics(string kita)
        {
            // 1. ניקוי כרטיסים ישנים מהמסך ומניעת כפילויות בזיכרון
            CardsContainer.Children.Clear();

            // 2. שליפת רשימת הנושאים מהשרת
            List<Topic> lst = Global.proxy.GetAllTopicByKita(kita);

            // 3. מאגר צבעים מודרניים לכרטיסים
            string[] colors = {
                "#6C63FF", // סגול עמוק
                "#845EF7", // סגול لילך
                "#5C7CFA", // כחול רויאל
                "#339AF0", // כחול שמיים
                "#22B8CF", // טורקיז
                "#FF85EB"  // ורוד מסטיק
            };

            int colorIndex = 0;

            // 4. לולאה שרצה על כל הנושאים שחזרו מהבסיס נתונים
            foreach (var topic in lst)
            {
                // בחירת צבע בצורה מחזורית חכמה (מונע קריסה)
                string selectedColor = colors[colorIndex % colors.Length];

                // יצירת מופע של ה-UserControl (הכרטיס) והעברת הנתונים אליו בקונסטרקטור
                TopicCard card = new TopicCard(topic, selectedColor);

                // הזרקת הכרטיס המוכר והמעוצב אל תוך הקונטיינר בדאשבורד
                CardsContainer.Children.Add(card);

                colorIndex++;
            }
        }
    }
}