using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Targil: BaseEntity
    { public int codeTargil { get; set; }// קוד תרגיל 
       public Topic codetopic { get; set; }// קוד נושא
        public string  textTargil { get; set; }// טקסט השאלה 
        public string textAnswer { get; set; }// טקסט התשובה 
        public Tavnit codeTavnit { get; set; }// קוד תבנית 
        public override string GetTableName()// מחזירה שם של טבלה, מחלקה 
        { return "Targil"; }
        public override string[] GetKeyFields()
        { return new string[] { "codeTargil" }; }//מחזירה שם של המפתח הראשי 
        public override string ToString()
        {
            return this.codeTargil.ToString();
        }


    }
}
