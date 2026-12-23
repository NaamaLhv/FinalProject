using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class AssistantsList : List<Assistant>
    {
        public AssistantsList() { }
        public AssistantsList(IEnumerable<Assistant> list) : base(list) { }
        public AssistantsList(IEnumerable<BaseEntity> list) : base(list.Cast<Assistant>().ToList()) { }

        // סינון לפי שם
        public AssistantsList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new AssistantsList(this);
            return new AssistantsList(this.Where(a =>
                (a.Person.FirstName != null && a.Person.FirstName.Contains(namePart)) ||
                (a.Person.LastName != null && a.Person.LastName.Contains(namePart))));
        }

        // מיון לפי שם משפחה ואז פרטי
        public AssistantsList SortByName()
        {
            return new AssistantsList(this.OrderBy(a => a.Person.LastName).ThenBy(a => a.Person.FirstName));
        }
    }
}
