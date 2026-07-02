using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TavnitRange: BaseEntity
    { public int codeTavnitRange {  get; set; }//קוד משתנה  
        public Tavnit codeTavnit { get; set; }// קוד תבנית 
        public string nameVariablenumber { get; set; }//  אם המשתנה מסוג מספר השם שלו ייכנס לכאן 
        public string nameVariablestring { get; set; }//אם המשתנה מסוג "סטרינג" השם שלו ייכנס לכאן
        public string words { get; set; }//מחרוזת של מילים אופציונליות עבור משתנה מסוג טקסט
        public double minValue { get; set; }//(ערך מינימלי של משתנה (אם הוא מסוג מספר
        public double maxValue { get; set; }//(ערך מקסימלי של משתנה (אם הוא מסוג מספר
        public override string GetTableName()// מחזירה שם של טבלה, מחלקה 
        { return "TavnitRange"; }
        public override string[] GetKeyFields()
        { return new string[] { "codeTavnitRange" }; }//מחזירה שם של המפתח הראשי 
        public override string ToString()
        {
            return this.codeTavnitRange.ToString();
        }
        
    }
}
