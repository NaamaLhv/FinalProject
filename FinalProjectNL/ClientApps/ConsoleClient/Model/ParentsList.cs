using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class ParentsList : List<Parent>
    {
        public ParentsList() { }
        public ParentsList(IEnumerable<Parent> list) : base(list) { }
        public ParentsList(IEnumerable<BaseEntity> list) : base(list.Cast<Parent>().ToList()) { }

        // סינון לפי שם
        public ParentsList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new ParentsList(this);
            return new ParentsList(this.Where(p =>
                (p.Person.FirstName != null && p.Person.FirstName.Contains(namePart)) ||
                (p.Person.LastName != null && p.Person.LastName.Contains(namePart))));
        }

        // מיון לפי שם משפחה ואז פרטי
        public ParentsList SortByName()
        {
            return new ParentsList(this.OrderBy(p => p.Person.LastName).ThenBy(p => p.Person.FirstName));
        }
    }
}
