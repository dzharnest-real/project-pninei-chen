using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class Tavnit: BaseEntity
    {
        public int codeTavnit {  get; set; }// קוד תבנית 
        
        public string tavnitText { get; set; }// טקסט התבנית
        public SubTopic codeSubTopic { get; set; }// קוד תת נושא 
        public string nushaTavnit { get; set; }// נוסחה לפתרון התבנית
        public bool statusTavnit { get; set; } // סטטוס של התבנית
        public int levelTavnit { get; set; } //רמה של התבנית
       public string textExplanation { get; set; } //הסבר לתבנית
       
        public override string GetTableName()// מחזירה שם של טבלה, מחלקה 
        { return "Tavnit"; }
        public override string[] GetKeyFields()
        { return new string[] { "codeTavnit" }; }//מחזירה שם של המפתח הראשי 
        public override string ToString()
        {
           
            return this.codeTavnit.ToString();
        }


    }
}
