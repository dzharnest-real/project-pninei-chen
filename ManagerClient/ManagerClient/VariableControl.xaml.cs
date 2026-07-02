using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ManagerClient
{
    /// <summary>
    /// Interaction logic for VariableControl.xaml
    /// </summary>
    public partial class VariableControl : UserControl
    {
        public bool IsSaved { get; private set; } = false;
        List<string> lst = new List<string> { "מספרים", "מילים" };
        ServiceMathHelpAi.TavnitRange t1 = new ServiceMathHelpAi.TavnitRange();

        public VariableControl(char c, ServiceMathHelpAi.Tavnit t)
        {
            InitializeComponent();
            boxhachnesstype.ItemsSource = lst;
            variable.Text = c.ToString();
            t1.codeTavnit = t;
            t1.words = ""; // איפוס המחרוזת כדי שלא תתחיל ב-null
        }

        private void boxhachnesstype_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // איפוס תצוגה
            ResetFieldsVisibility();
            boxhachnesstype.BorderBrush = null;

            if (boxhachnesstype.SelectedItem != null)
            {
                string selected = boxhachnesstype.SelectedItem.ToString();
                if (selected == "מילים")
                {
                    stringg.Visibility = Visibility.Visible;
                    hossefvariablestring.Visibility = Visibility.Visible;
                    savevariable.IsEnabled = false;
                }
                 if (selected == "מספרים")
                {
                    numbers1.Visibility = Visibility.Visible;
                    numbers2.Visibility = Visibility.Visible;
                    numbers3.Visibility = Visibility.Visible;
                    savevariable.Visibility = Visibility.Visible;
                    savevariable.IsEnabled = true;
                }
            }
        }

        private void hossefvariablestring_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(stringg.Text))
                {
                MessageBox.Show("התיבה ריקה");
                return; }
            if (string.IsNullOrEmpty(t1.words))
            { t1.words = stringg.Text; }
            else
                t1.words += "," + stringg.Text;
                savevariable.IsEnabled = true;
                stringg.Text = "";
                stringg.BorderBrush = null;
                savevariable.Visibility = Visibility.Visible;
                MessageBox.Show("המילה נוספה לרשימה זמנית. אל תשכח/י ללחוץ על שמור בסוף.");
            
        }

        private void savevariable_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
                return;

            try
            {
                t1.codeTavnitRange = Global.proxy.GetTavnitRangeNextKey();

                if (boxhachnesstype.SelectedItem.ToString() == "מילים")
                {
                    if (!string.IsNullOrWhiteSpace(stringg.Text))
                    {
                        if (string.IsNullOrEmpty(t1.words)) t1.words = stringg.Text;
                        else t1.words += "," + stringg.Text;
                    }
                    t1.nameVariablestring = variable.Text;
                }
                else
                {
                    
                    t1.minValue = Convert.ToDouble(numbers1.Value);
                    t1.maxValue = Convert.ToDouble(numbers3.Value);
                    t1.nameVariablenumber = variable.Text;
                    t1.words = "";
                    if (numbers1.Value > numbers3.Value)
                    { MessageBox.Show("הערך המינימלי יותר גדול מהערך המקסימלי נא לשנות את זה  "); return; }
                }

                Global.proxy.AddTavnitRange(t1);
                MessageBox.Show($"המשתנה {variable.Text} נשמר בהצלחה!");
                this.IsSaved = true;
                savevariable.IsEnabled = false; // נעילת השורה למניעת כפילויות
                hossefvariablestring.IsEnabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בשמירה: " + ex.Message);
            }
        }

        private bool IsValid()
        {
            bool valid = true;
            if (boxhachnesstype.SelectedItem == null)
            {
                boxhachnesstype.BorderBrush = Brushes.Red;
                valid = false;
            }
            else if (boxhachnesstype.SelectedItem.ToString() == "מילים" && string.IsNullOrEmpty(t1.words) && string.IsNullOrWhiteSpace(stringg.Text))
            {
                stringg.BorderBrush = Brushes.Red;
                valid = false;
            }
            else if (boxhachnesstype.SelectedItem.ToString() == "מספרים" && (numbers1.Value == null || numbers3.Value == null))
            {
                if (numbers1.Value == null) numbers1.BorderBrush = Brushes.Red;
                if (numbers3.Value == null) numbers3.BorderBrush = Brushes.Red;
                valid = false;
            }
            return valid;
        }

        private void ResetFieldsVisibility()
        {
            stringg.Visibility = Visibility.Collapsed;
            numbers1.Visibility = Visibility.Collapsed;
            numbers2.Visibility = Visibility.Collapsed;
            numbers3.Visibility = Visibility.Collapsed;
            hossefvariablestring.Visibility = Visibility.Collapsed;
        }

       
    }
}