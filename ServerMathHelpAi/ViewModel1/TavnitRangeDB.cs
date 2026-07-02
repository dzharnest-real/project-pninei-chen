using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel1
{
    public class TavnitRangeDB : BaseDB
    {
        public TavnitRangeDB () : base(" TavnitRange")
        { }



        public List<TavnitRange> GetList()
        {
            Select();
            return base.list.Cast<TavnitRange>().ToList();
        }
        public TavnitRange GetTavnitRangeByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.codeTavnitRange == code);
        }


        public override BaseEntity CreateModel()
        {
            TavnitRange item = new TavnitRange();
            item.codeTavnitRange = Convert.ToInt32(reader["codeTavnitRange"]);
            item.codeTavnit = MyDB.lstTavnit.GetTavnitByCode(Convert.ToInt32(reader["codeTavnit"]));
            item.nameVariablenumber = reader["nameVariablenumber"].ToString();
            item.nameVariablestring = reader["nameVariablestring"].ToString();
            item.words = reader["words"].ToString();
            item.minValue = Convert.ToDouble(reader["minValue"]);
            item.maxValue = Convert.ToDouble(reader["maxValue"]);

            return item;
        }
        public override int GetNextKey()
        {
            List<TavnitRange> list = MyDB.lstTavnitRange.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.codeTavnitRange) + 1);
        }
       
    }
}
