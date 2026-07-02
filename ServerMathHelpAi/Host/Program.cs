using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using WcfServiceLibrary1;

namespace Host
{
    public class Program
    {
        static void Main(string[] args)
        {
                ServiceHost host = new ServiceHost(typeof(MathHelpService));
                host.Open();
                Console.WriteLine("This is My Service. Do not close!!");
                Console.ReadLine();
            }
        }
    }
    