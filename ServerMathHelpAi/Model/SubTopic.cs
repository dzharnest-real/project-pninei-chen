using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public  class SubTopic: BaseEntity
    { public int codeSubTopic {  get; set; }// קוד תת נושא 
        public Topic codeTopic { get; set; }// קוד נושא 
        public string nameSubTopic { get; set; }// שם תת נושא
        public bool statusSubTopic { get; set; }// תת נושא רלוונטי או לא 



        public string imageSubTopic { get; set; }// תמונה של תת נושא
     
        public override string GetTableName()// מחזירה שם של טבלה, מחלקה 
        { return "SubTopic"; }
        public override string[] GetKeyFields()
        { return new string[] { "codeSubTopic" }; }//מחזירה שם של המפתח הראשי 
        public override string ToString()
        {
            return this.codeSubTopic.ToString();
        }


    }

}
