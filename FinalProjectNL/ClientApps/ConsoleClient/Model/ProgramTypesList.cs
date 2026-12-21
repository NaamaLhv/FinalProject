using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class ProgramTypesList : List<ProgramType>
    {
        public ProgramTypesList() { }
        public ProgramTypesList(IEnumerable<ProgramType> list) : base(list) { }
        public ProgramTypesList(IEnumerable<BaseEntity> list) : base(list.Cast<ProgramType>().ToList()) { }
    }
}
