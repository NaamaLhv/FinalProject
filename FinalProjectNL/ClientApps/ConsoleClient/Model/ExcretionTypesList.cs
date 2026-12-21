using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class ExcretionTypesList : List<ExcretionType>
    {
        public ExcretionTypesList() { }
        public ExcretionTypesList(IEnumerable<ExcretionType> list) : base(list) { }
        public ExcretionTypesList(IEnumerable<BaseEntity> list) : base(list.Cast<ExcretionType>().ToList()) { }
    }
}
