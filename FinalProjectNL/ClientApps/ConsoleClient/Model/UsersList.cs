using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class UsersList : List<User>
    {
        public UsersList() { }
        public UsersList(IEnumerable<User> list) : base(list) { }
        public UsersList(IEnumerable<BaseEntity> list) : base(list.Cast<User>().ToList()) { }

        // חיפוש משתמש לפי שם משתמש
        public User GetByUsername(string username)
        {
            return this.FirstOrDefault(u => u.Username == username);
        }

        // סינון לפי שם פרטי/משפחה
        public UsersList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new UsersList(this);
            return new UsersList(this.Where(u =>
                (u.Person.FirstName != null && u.Person.FirstName.Contains(namePart)) ||
                (u.Person.LastName != null && u.Person.LastName.Contains(namePart))));
        }

        // מיון לפי שם משתמש
        public UsersList SortByUsername()
        {
            return new UsersList(this.OrderBy(u => u.Username));
        }

        // מיון לפי שם מלא
        public UsersList SortByFullName()
        {
            return new UsersList(this.OrderBy(u => u.Person.LastName).ThenBy(u => u.Person.FirstName));
        }
    }
}
