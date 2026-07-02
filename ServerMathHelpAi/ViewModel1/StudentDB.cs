using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel1
{
    public class StudentDB:BaseDB
    {
        public StudentDB() : base("Student")
        { }
       

       
        public List<Student> GetList()
        {
            Select();
            return base.list.Cast<Student>().ToList();
        }
        public Student GetStudentByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.codeStudent == code);
        }

       
        public override BaseEntity CreateModel()
        {
            Student item = new Student();
            item.codeStudent = Convert.ToInt32(reader["codeStudent"]);
            item.userName = reader["userName"].ToString();
            item.studentEmail = reader["studentEmail"].ToString();
            item.statusStudent = Convert.ToBoolean(reader["statusStudent"]);
            item.secretCodeStudent = reader["secretCodeStudent"].ToString();
            item.studentKita = reader["studentKita"].ToString();
            
          
            return item;
        }
        public override int GetNextKey()
        {
            List<Student> list = MyDB.lstStudent.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.codeStudent) + 1);
        }
    }
}

