using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel1
{
    public class SubTopicDB : BaseDB
    {
        public SubTopicDB() : base("SubTopic")
        { }



        public List<SubTopic> GetList()
        {
            Select();
            return base.list.Cast<SubTopic>().ToList();
        }
        public SubTopic GetSubTopicByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.codeSubTopic == code);
        }


        public override BaseEntity CreateModel()
        {
            SubTopic item = new SubTopic();
            item.codeSubTopic = Convert.ToInt32(reader["codeSubTopic"]);
            item.nameSubTopic = reader["nameSubTopic"].ToString();
          
            item.codeTopic = MyDB.lstTopic.GetTopicByCode(Convert.ToInt32(reader["codeTopic"]));
            item.statusSubTopic = Convert.ToBoolean(reader["statusSubTopic"]);
           item.imageSubTopic = reader["imageSubTopic"].ToString();
            
            return item;
        }
        public override int GetNextKey()
        {
            List<SubTopic> list = MyDB.lstSubTopic.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.codeSubTopic) + 1);
        }
    }
}


    
