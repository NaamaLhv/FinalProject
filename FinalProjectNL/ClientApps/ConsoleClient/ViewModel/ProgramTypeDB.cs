using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class ProgramTypeDB : BaseDB
    {
        // 1. שמירה בזיכרון (Cache) כדי לא לפנות ל-DB שוב ושוב
        private static ProgramTypesList list = null;

        // 2. החזרת מופע ריק של הישות
        protected override BaseEntity NewEntity()
        {
            return new ProgramType();
        }

        // 3. מילוי השדות מתוך השורה שחזרה מה-SQL
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ProgramType pt = entity as ProgramType;
            pt.Id = (int)reader["Id"];
            pt.ProgramName = reader["ProgramName"].ToString();
            pt.Description = reader["Description"] != DBNull.Value
                             ? reader["Description"].ToString()
                             : null;
            return pt;
        }

        // 4. שליפת כל השורות מהטבלה
        public ProgramTypesList SelectAll()
        {
            command.CommandText = "SELECT * FROM ProgramTypesTbl";
            list = new ProgramTypesList(base.Select());
            return list;
        }

        // 5. שליפת שורה אחת לפי Id מתוך הזיכרון
        public static ProgramType SelectById(int id)
        {
            if (list == null)
            {
                ProgramTypeDB db = new ProgramTypeDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(p => p.Id == id);
        }
    }
}
