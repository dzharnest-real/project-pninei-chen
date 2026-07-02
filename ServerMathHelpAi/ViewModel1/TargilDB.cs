using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel1
{
    public class TargilDB : BaseDB
    {
        public TargilDB() : base("Targil")
        { }



        public List<Targil> GetList()
        {
            Select();
            return base.list.Cast<Targil>().ToList();
        }
        public Targil GetTargilByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.codeTargil == code);
        }


        public override BaseEntity CreateModel()
        {
            Targil item = new Targil();
            item.codeTargil = Convert.ToInt32(reader["codeTargil"]);
           
            item.textTargil = reader["textTargil"].ToString();
            item.textAnswer = reader["textAnswer"].ToString();
            
            item.codeTavnit = MyDB.lstTavnit.GetTavnitByCode(Convert.ToInt32(reader["codeTavnit"]));

            return item;
        }
        public override int GetNextKey()
        {
            List<Targil> list = MyDB.lstTargil.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.codeTargil) + 1);
        }
    }
}
