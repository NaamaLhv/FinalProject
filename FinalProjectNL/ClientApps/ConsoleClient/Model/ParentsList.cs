using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class ParentsList : List<Parent>
    {
        public ParentsList() { }
        public ParentsList(IEnumerable<Parent> list) : base(list) { }
        public ParentsList(IEnumerable<BaseEntity> list) : base(list.Cast<Parent>().ToList()) { }
    }
}
