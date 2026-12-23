using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class CoordinatorsList : List<Coordinator>
    {
        public CoordinatorsList() { }
        public CoordinatorsList(IEnumerable<Coordinator> list) : base(list) { }
        public CoordinatorsList(IEnumerable<BaseEntity> list) : base(list.Cast<Coordinator>().ToList()) { }

        // סינון לפי שם
        public CoordinatorsList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new CoordinatorsList(this);
            return new CoordinatorsList(this.Where(c =>
                (c.Person.FirstName != null && c.Person.FirstName.Contains(namePart)) ||
                (c.Person.LastName != null && c.Person.LastName.Contains(namePart))));
        }

        // מיון לפי שם משפחה ואז פרטי
        public CoordinatorsList SortByName()
        {
            return new CoordinatorsList(this.OrderBy(c => c.Person.LastName).ThenBy(c => c.Person.FirstName));
        }
    }
}
