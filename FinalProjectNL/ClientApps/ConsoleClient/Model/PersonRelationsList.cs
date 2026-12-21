using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class PersonRelationsList : List<PersonRelation>
    {
        public PersonRelationsList() { }
        public PersonRelationsList(IEnumerable<PersonRelation> list) : base(list) { }
        public PersonRelationsList(IEnumerable<BaseEntity> list) : base(list.Cast<PersonRelation>().ToList()) { }
    }
}
