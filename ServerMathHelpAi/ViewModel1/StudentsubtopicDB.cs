using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel1
{
    public class StudentsubtopicDB : BaseDB
    {
        public StudentsubtopicDB() : base(" Studentsubtopic")
        { }



        public List<Studentsubtopic> GetList()
        {
            Select();
            return base.list.Cast<Studentsubtopic>().ToList();
        }
        public Studentsubtopic GetStudentsubtopicByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.codeStudentsubtopic == code);
        }


        public override BaseEntity CreateModel()
        {
            Studentsubtopic item = new Studentsubtopic();
            item.codeStudentsubtopic = Convert.ToInt32(reader["codeStudentsubtopic"]);
            item.codeStudent = MyDB.lstStudent.GetStudentByCode(Convert.ToInt32(reader["codeStudent"]));
            item.codeSubTopic = MyDB.lstSubTopic.GetSubTopicByCode(Convert.ToInt32(reader["codeSubTopic"]));
          
            item.numberStars = Convert.ToInt32(reader["numberStars"]);
            
         
            return item;
        }
        public override int GetNextKey()
        {
            List<Studentsubtopic> list = MyDB.lstStudentsubtopic.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.codeStudentsubtopic) + 1);
        }
    }
}


    

