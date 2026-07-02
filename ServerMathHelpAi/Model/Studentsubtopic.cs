using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Studentsubtopic : BaseEntity
    {
        public int codeStudentsubtopic { get; set; }//קוד תת נושא של המשתמש 
        public Student codeStudent { get; set; }// קוד משתמש 
        public SubTopic codeSubTopic { get; set; }// קוד סוג תבנית 
       
        public int numberStars { get; set; }// מספר כוכבים 
       

        public override string GetTableName()// מחזירה שם של טבלה, מחלקה 
        { return "Studentsubtopic"; }
        public override string[] GetKeyFields() 
        { return new string[] { "codeStudentsubtopic" }; }//מחזירה שם של המפתח הראשי 
        public override string ToString()
        {
            return this.codeStudentsubtopic.ToString();
        }

    }
}