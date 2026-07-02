using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel1
{
    public class TavnitDB : BaseDB
    {
        public TavnitDB() : base("Tavnit")
        { }



        public List<Tavnit> GetList()
        {
            Select();
            return base.list.Cast<Tavnit>().ToList();
        }
        public Tavnit GetTavnitByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.codeTavnit == code);
        }


        public override BaseEntity CreateModel()
        {
            Tavnit item = new Tavnit();
            item.codeTavnit = Convert.ToInt32(reader["codeTavnit"]);
           item.statusTavnit = Convert.ToBoolean(reader["statusTavnit"]);
            item.nushaTavnit= reader["nushaTavnit"].ToString();
            item.codeSubTopic = MyDB.lstSubTopic.GetSubTopicByCode(Convert.ToInt32(reader["codeSubTopic"]));
            item.tavnitText = reader["tavnitText"].ToString();

            item.levelTavnit = Convert.ToInt32(reader["levelTavnit"]);
           
            item.textExplanation = reader["textExplanation"].ToString();

            return item;
        }
        public override int GetNextKey()
        {
            List<Tavnit> list = MyDB.lstTavnit.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.codeTavnit) + 1);
        }
    }
}
