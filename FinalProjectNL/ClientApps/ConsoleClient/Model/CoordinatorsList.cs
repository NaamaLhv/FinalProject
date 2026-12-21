using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class CoordinatorsList : List<Coordinator>
    {
        public CoordinatorsList() { }
        public CoordinatorsList(IEnumerable<Coordinator> list) : base(list) { }
        public CoordinatorsList(IEnumerable<BaseEntity> list) : base(list.Cast<Coordinator>().ToList()) { }

    }
}
