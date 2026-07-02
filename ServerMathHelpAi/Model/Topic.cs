using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Topic : BaseEntity
    { public int codeTopic {  get; set; }// קוד נושא 
        public string nameTopic { get; set; }// שם נושא 
        public string kitaTopic { get; set; }// כיתה של הנושא
        public bool statusTopic { get; set; }// האם הנושא רלוונטי או לא 
        public string imageTopic { get; set; }// תמונה של הנושא


        public override string GetTableName()// מחזירה שם של טבלה, מחלקה 
        { return "Topic"; }
        public override string[] GetKeyFields()
        { return new string[] { "codeTopic" }; }//מחזירה שם של המפתח הראשי 
        public override string ToString()
        {
            return this.codeTopic.ToString();
        }
    }

}
