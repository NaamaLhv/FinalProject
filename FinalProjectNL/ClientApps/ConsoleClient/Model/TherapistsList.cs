using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class TherapistsList : List<Therapist>
    {
        public TherapistsList() { }
        public TherapistsList(IEnumerable<Therapist> list) : base(list) { }
        public TherapistsList(IEnumerable<BaseEntity> list) : base(list.Cast<Therapist>().ToList()) { }
    }
}
