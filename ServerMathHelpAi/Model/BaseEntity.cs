using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public abstract class BaseEntity
    {
        public abstract string GetTableName();// מחזירה שם של טבלה, מחלקה 
        public abstract  string[] GetKeyFields();//מחזירה שם של המפתח הראשי 
    }
}
