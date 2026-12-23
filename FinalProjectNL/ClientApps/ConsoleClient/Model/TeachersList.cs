using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class TeachersList : List<Teacher>
    {
        public TeachersList() { }
        public TeachersList(IEnumerable<Teacher> list) : base(list) { }
        public TeachersList(IEnumerable<BaseEntity> list) : base(list.Cast<Teacher>().ToList()) { }

        // סינון לפי שם
        public TeachersList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new TeachersList(this);
            return new TeachersList(this.Where(t =>
                (t.Person.FirstName != null && t.Person.FirstName.Contains(namePart)) ||
                (t.Person.LastName != null && t.Person.LastName.Contains(namePart))));
        }

        // מיון לפי שם משפחה ואז פרטי
        public TeachersList SortByName()
        {
            return new TeachersList(this.OrderBy(t => t.Person.LastName).ThenBy(t => t.Person.FirstName));
        }
    }
}
