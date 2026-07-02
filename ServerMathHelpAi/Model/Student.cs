using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Student : BaseEntity
    {
        public int codeStudent { get; set; }// מספר משתמש 
        public string userName { get; set; }// שם משתמש 
        public string secretCodeStudent { get; set; }//מספר סודי של המשתמש 
        public bool statusStudent { get; set; }//משתמש פעיל\ לא פעיל 
        public string studentKita { get; set; } //כיתה של התלמיד 
        public string studentEmail { get; set; } //מייל של התלמיד 
      
       
       
        public override string GetTableName()// מחזירה שם של טבלה, מחלקה 
        { return "Student"; }
        public override string[] GetKeyFields()
        { return new string[] { "codeStudent" }; }//מחזירה שם של המפתח הראשי 
        public override string ToString()
        {
            return this.codeStudent.ToString();
        }
    }
}