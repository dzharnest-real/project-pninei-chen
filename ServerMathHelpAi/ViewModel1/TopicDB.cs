using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel1
{
    public class TopicDB : BaseDB
    {
        public TopicDB() : base("Topic")
        { }



        public List<Topic> GetList()
        {
            Select();
            return base.list.Cast<Topic>().ToList();
        }
        public Topic GetTopicByCode(int code)
        {
            return GetList().FirstOrDefault(x => x.codeTopic == code);
        }


        public override BaseEntity CreateModel()
        {
            Topic item = new Topic();
            item.codeTopic = Convert.ToInt32(reader["codeTopic"]);
            item.nameTopic = reader["nameTopic"].ToString();
            item.statusTopic = Convert.ToBoolean(reader["statusTopic"]);
            item.kitaTopic = reader["kitaTopic"].ToString();
            item.imageTopic = reader["imageTopic"].ToString();
            return item;
        }
        public override int GetNextKey()
        {
            List<Topic> list = MyDB.lstTopic.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.codeTopic) + 1);
        }
    }
}

  
