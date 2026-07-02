using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientStudentMathHelpAi
{
    public class Global
    {
        public static ServiceMathHelpAi.ImathhelpserviceClient proxy= new ServiceMathHelpAi.ImathhelpserviceClient();
        public static ServiceMathHelpAi.Student currentStudent;
        

        public static string GetCurrentPath()
        {
            string path = System.IO.Directory.GetCurrentDirectory();
            string[] arr = path.Split('\\');
            path = "";
            for (int i = 0; i < arr.Length - 2; i++)
            {
                path += arr[i] + "\\";
            }
            return path;
        }

        
    }
    }

