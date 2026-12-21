using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class UsersList : List<User>
    {
        public UsersList() { }
        public UsersList(IEnumerable<User> list) : base(list) { }
        public UsersList(IEnumerable<BaseEntity> list) : base(list.Cast<User>().ToList()) { }
    }
}
