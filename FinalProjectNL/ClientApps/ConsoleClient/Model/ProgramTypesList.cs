using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class ProgramTypesList : List<ProgramType>
    {
        public ProgramTypesList() { }
        public ProgramTypesList(IEnumerable<ProgramType> list) : base(list) { }
        public ProgramTypesList(IEnumerable<BaseEntity> list) : base(list.Cast<ProgramType>().ToList()) { }

        // סינון לפי שם תוכנית (חיפוש חלקי)
        public ProgramTypesList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new ProgramTypesList(this);
            return new ProgramTypesList(this.Where(p => p.ProgramName != null && p.ProgramName.Contains(namePart)));
        }

        // שליפת תוכנית לפי מזהה
        public ProgramType GetById(int id)
        {
            return this.FirstOrDefault(p => p.Id == id);
        }

        // מיון לפי שם תוכנית (א'-ב')
        public ProgramTypesList SortByName()
        {
            return new ProgramTypesList(this.OrderBy(p => p.ProgramName));
        }
    }
}
