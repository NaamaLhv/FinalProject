using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class PeopleList : List<Person>
    {
        public PeopleList() { }
        public PeopleList(IEnumerable<Person> list) : base(list) { }
        public PeopleList(IEnumerable<BaseEntity> list) : base(list.Cast<Person>().ToList()) { }
    }
}
