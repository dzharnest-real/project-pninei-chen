using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class StudentTargil: BaseEntity
    { public int codeStudentTargil {  get; set; }// קוד תררגיל נוכחי של המשתמש 
        public Student codeStudent { get; set; }// קוד משתמש 
        public Targil codeTargil { get; set; }// קוד תרגיל 
        public bool goodAnswer { get; set; }// האם ענה נכון או לא לשאלה 
        public DateTime taarih { get; set; }// תאריך 
        public int zman { get; set; }// זמן שלקח למשתמש לפתור את השאלה 



        public override string GetTableName()// מחזירה שם של טבלה, מחלקה 
        { return "StudentTargil"; }
        public override string[] GetKeyFields()
        { return new string[] { "codeStudentTargil" }; }//מחזירה שם של המפתח הראשי 
        public override string ToString()
        {
            return this.codeStudentTargil.ToString();
        }
    }
}
