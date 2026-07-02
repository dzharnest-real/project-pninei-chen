using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel1
{
    public class StudentTargilDB : BaseDB
    {
        public StudentTargilDB() : base(" StudentTargil")
        { }



        public List<StudentTargil> GetList()
        {
            Select();
            return base.list.Cast<StudentTargil>().ToList();
        }
        public StudentTargil GetStudentTargilByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.codeStudentTargil == code);
        }


        public override BaseEntity CreateModel()
        {
            StudentTargil item = new StudentTargil();
            item.codeStudentTargil = Convert.ToInt32(reader["codeStudentTargil"]);
            item.codeStudent = MyDB.lstStudent.GetStudentByCode(Convert.ToInt32(reader["codeStudent"]));
            item.codeTargil = MyDB.lstTargil.GetTargilByCode(Convert.ToInt32(reader["codeTargil"]));
            item.goodAnswer = Convert.ToBoolean(reader["goodAnswer"]);
            item.zman = Convert.ToInt32(reader["zman"]);
            item.taarih = Convert.ToDateTime(reader["taarih"]);

            return item;
        }
        public override int GetNextKey()
        {
            List<StudentTargil> list = MyDB.lstStudentTargil.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.codeStudentTargil) + 1);
        }
    }
}
