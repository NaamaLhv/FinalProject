using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class AssistantsList : List<Assistant>
    {
        public AssistantsList() { }
        public AssistantsList(IEnumerable<Assistant> list) : base(list) { }
        public AssistantsList(IEnumerable<BaseEntity> list) : base(list.Cast<Assistant>().ToList()) { }
    }
}
