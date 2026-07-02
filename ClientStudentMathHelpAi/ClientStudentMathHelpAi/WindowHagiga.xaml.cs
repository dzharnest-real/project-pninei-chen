using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Shapes;

using System;
using System.Windows;
using System.Windows.Threading;

namespace ClientStudentMathHelpAi
{
    public partial class WindowHagiga : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        int progress = 0;

        public WindowHagiga()
        {
            InitializeComponent();

            // הגדרת הטיימר שירוץ כל 30 מילי-שניות
            timer.Interval = TimeSpan.FromMilliseconds(30);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            progress += 2; // קצב הטעינה
            progBar.Value = progress;

            // שינוי טקסט תוך כדי טעינה כדי שיהיה מעניין
            if (progress == 40) txtStatus.Text = "משחיזים את העפרונות... ✏️";
     
            if (progress == 90) txtStatus.Text = "כמעט שם... ✨";

            if (progress >= 100)
            {
                timer.Stop();

                // פתיחת התפריט הראשי (Tafrit)
                Tafrit menu = new Tafrit();
                menu.Show();

                this.Close();
            }
        }
    }
}