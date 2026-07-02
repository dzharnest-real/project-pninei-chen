using ManagerClient.ServiceMathHelpAi;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Linq;
using System.Security.Cryptography;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media;
using static System.Net.Mime.MediaTypeNames;

namespace ManagerClient
{
    public partial class AddTavnit : Page
    {
        bool doubletavnit = false;
        ServiceMathHelpAi.Tavnit t;
        List<int> lst = new List<int> { 1, 2, 3 };

        // בנאי שמקבל נושא (הגעה מהוספת תת-נושא)
        public AddTavnit(ServiceMathHelpAi.Topic selectedTopic)
        {
            InitializeComponent();
            InitializeData();

            if (selectedTopic != null)
            {
                // בחירת הנושא שהגיע בתיבה ומשיכת תתי הנושאים שלו
                comboTopic.SelectedItem = comboTopic.Items.Cast<Topic>()
                    .FirstOrDefault(x => x.codeTopic == selectedTopic.codeTopic);
            }
        }

        // בנאי ריק (הגעה מהדאשבורד)
        public AddTavnit()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            leveltavnit.ItemsSource = lst;
            // טעינת כל הנושאים ל-ComboBox הראשי
            comboTopic.ItemsSource = Global.proxy.GetAllTopic();
        }

        // כשבוחרים נושא ראשי - נטען את תתי הנושאים שלו
        private void comboTopic_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboTopic.SelectedItem is Topic selected)
            {
                boxhachnesssubtopic.ItemsSource = Global.proxy.GetAllSubTopicForTopic(selected);
                // איפוס שגיאות
                comboTopic.BorderBrush = null;
                sadehovatopic.Visibility = Visibility.Hidden;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
           string text=boxtochen.Text;
            //int countvariable = 0;
            //int countopen = 0;
            //int countclose = 0;
            bool check = true;
            // 1. בדיקת תקינות שדות חובה קודם כל (לפני לוגיקת הסוגריים)
            if (comboTopic.SelectedItem == null) { HighlightError(comboTopic, sadehovatopic); check = false;  }
            if (boxhachnesssubtopic.SelectedItem == null) { HighlightError(boxhachnesssubtopic, sadehovasubtopic); check = false; ; }
            if (string.IsNullOrEmpty(boxtochen.Text)) { HighlightError(boxtochen, sadehovatochen); check = false; ; }
            if (string.IsNullOrEmpty(nusha.Text)) { HighlightError(nusha, sadehovanusha); check = false; ; }
         
            if (leveltavnit.SelectedItem == null) { HighlightError(leveltavnit, sadehovalevel); check = false; ; }
            if (!check)
                return;
            
            string result = "";
            for (int k = 0; k < boxtochen.Text.Length; k++)
            {
                if (boxtochen.Text[k] == '#')
                {
                    result += '#';
                    k++;
                    while (k < boxtochen.Text.Length && boxtochen.Text[k] != '#')
                    {
                        if (boxtochen.Text[k] != ' ') result += boxtochen.Text[k];
                        k++;
                    }
                    result += '#';
                }
                else result += boxtochen.Text[k];
            }
            text = result;





            bool foundOne = false;

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '#')
                {
                    // check that next char exists and is not #
                    if (i + 1 >= text.Length || text[i + 1] == '#')
                    {
                        MessageBox.Show("צורת הבנאי לא תקינה: אין תו אחרי #");
                        return;
                    }
                    // check that the char after that is a closing #
                    if (i + 2 >= text.Length || text[i + 2] != '#')
                    {
                        MessageBox.Show("צורת הבנאי לא תקינה: חסר # סוגר");
                        return;
                    }

                    foundOne = true;
                    i += 2; // skip the char and closing #
                }
            }

            if (!foundOne)
            {
                MessageBox.Show("צורת הבנאי לא תקינה: חייב להיות לפחות משתנה אחד בין ##");
                return ;
            }

        
      

            
            if (Global.proxy.DoubleTavnit(boxtochen.Text))
            {
                MessageBox.Show("התבנית כבר קיימת במערכת");
                doubletavnit = true;
                return; // 🌟 עצירה מוחלטת
            }

            // 5. שלב השמירה הראשונית ויצירת פקדי המשתנים (רץ רק אם הכל 100% תקין)
            comboTopic.IsEnabled = false;
            boxhachnesssubtopic.IsEnabled = false;
            boxtochen.IsEnabled = false;
            nusha.IsEnabled = false;
            leveltavnit.IsEnabled = false;
            boxesbertochen.IsEnabled = false;
            try
            {
                t = new ServiceMathHelpAi.Tavnit();

                t.codeTavnit = Global.proxy.GetTavnitNextKey();
                t.nushaTavnit = nusha.Text;
                t.statusTavnit = false;
                t.tavnitText = boxtochen.Text;
                t.textExplanation = boxesbertochen.Text;
                t.levelTavnit = (int)leveltavnit.SelectedItem;
                t.codeSubTopic = ((SubTopic)boxhachnesssubtopic.SelectedItem);

                btnFinish.Visibility = Visibility.Visible;
                item.Children.Clear(); // ניקוי משתנים קודמים
                btnSaveAndNext.Visibility = Visibility.Visible;
                
                List<char> lst1 = Global.proxy.GetVariables(boxtochen.Text);
                foreach (char c in lst1)
                {
                    VariableControl b = new VariableControl(c, t);
                    item.Children.Add(b);
                }
                Global.proxy.AddTavnit(t);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

       
        private void HighlightError(Control c, TextBlock t)
        {
            c.BorderBrush = Brushes.Red;
            t.Visibility = Visibility.Visible;
        }

        
        private void boxtochen_TextChanged(object sender, TextChangedEventArgs e) { ResetError(boxtochen, sadehovatochen); doubletavnit = false; }
        private void boxesbertochen_TextChanged(object sender, TextChangedEventArgs e) { ResetError(boxesbertochen, sadehovaexplanation); }
        private void nusha_TextChanged(object sender, TextChangedEventArgs e) { ResetError(nusha, sadehovanusha); }
        private void boxhachnesssubtopic_SelectionChanged(object sender, SelectionChangedEventArgs e) { ResetError(boxhachnesssubtopic, sadehovasubtopic); }
        private void leveltavnit_SelectionChanged(object sender, SelectionChangedEventArgs e) { ResetError(leveltavnit, sadehovalevel); }

        private void ResetError(Control c, TextBlock t)
        {
            c.BorderBrush = null;
            t.Visibility = Visibility.Hidden;
        }

        private void btnFinish_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Dashboard());
        }

        private void btnSaveAndNext_Click(object sender, RoutedEventArgs e)
        {
             
            if (item.Children.Count == 0)
            {
                MessageBox.Show("חובה ללחוץ על 'הוסף ערכים' לפני השמירה.");
                return;
            }

            
            foreach (var child in item.Children)
            {
                if (child is VariableControl vc)
                {
                    if (vc.IsSaved == false) 
                    {
                        MessageBox.Show($"שכחת לשמור את הטווח של המשתנה: {vc.variable.Text}");
                        return; // עוצר הכל ולא מעדכן!
                    }
                }
            }

           
            comboTopic.IsEnabled = true;
            boxhachnesssubtopic.IsEnabled = true;
            boxtochen.IsEnabled = true;
            nusha.IsEnabled = true;
            leveltavnit.IsEnabled = true;
            boxesbertochen.IsEnabled = true;
            try
            {
                t.statusTavnit = true;
                Global.proxy.UpdateTavnit(t);
                MessageBox.Show("התבנית נשמרה בהצלחה!");

               
                boxtochen.Clear();
                nusha.Clear();
                boxhachnesssubtopic.SelectedItem = null;
                boxesbertochen.Clear();
                item.Children.Clear(); // מוחק את השורות הישנות
                btnFinish.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex) { MessageBox.Show("שגיאה בשמירת התבנית: " + ex.Message); }
        }

       
    }
}