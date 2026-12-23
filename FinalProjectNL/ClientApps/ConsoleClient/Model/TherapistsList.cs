using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class TherapistsList : List<Therapist>
    {
        public TherapistsList() { }
        public TherapistsList(IEnumerable<Therapist> list) : base(list) { }
        public TherapistsList(IEnumerable<BaseEntity> list) : base(list.Cast<Therapist>().ToList()) { }

        //פרטי\משפחה סינון לפי שם 
        public TherapistsList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new TherapistsList(this);
            return new TherapistsList(this.Where(t =>
                (t.Person.FirstName != null && t.Person.FirstName.Contains(namePart)) ||
                (t.Person.LastName != null && t.Person.LastName.Contains(namePart))));
        }

        // מיון לפי שם משפחה ואז פרטי
        public TherapistsList SortByName()
        {
            return new TherapistsList(this.OrderBy(t => t.Person.LastName).ThenBy(t => t.Person.FirstName));
        }
    }
}
