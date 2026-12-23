using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class PeopleList : List<Person>
    {
        public PeopleList() { }
        public PeopleList(IEnumerable<Person> list) : base(list) { }
        public PeopleList(IEnumerable<BaseEntity> list) : base(list.Cast<Person>().ToList()) { }

        // סינון לפי שם פרטי או שם משפחה
        public PeopleList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new PeopleList(this);
            return new PeopleList(this.Where(p =>
                (p.FirstName != null && p.FirstName.Contains(namePart)) ||
                (p.LastName != null && p.LastName.Contains(namePart))));
        }

        // סינון לפי טווח גילאים
        public PeopleList FilterByAgeRange(int minAge, int maxAge)
        {
            return new PeopleList(this.Where(p => p.Age >= minAge && p.Age <= maxAge));
        }

        // חישוב גיל ממוצע
        public double GetAverageAge()
        {
            if (this.Count == 0) return 0;
            return this.Average(p => p.Age);
        }

        // מיון לפי שם משפחה ואז שם פרטי
        public PeopleList SortByFullName()
        {
            return new PeopleList(this.OrderBy(p => p.LastName).ThenBy(p => p.FirstName));
        }

        // מיון לפי תאריך לידה (מהמבוגר לצעיר)
        public PeopleList SortByBirthDate()
        {
            return new PeopleList(this.OrderBy(p => p.BirthDate));
        }
    }
}
