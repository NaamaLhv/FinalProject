using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class EventOutcomesList : List<EventOutcome>
    {
        public EventOutcomesList() { }
        public EventOutcomesList(IEnumerable<EventOutcome> list) : base(list) { }
        public EventOutcomesList(IEnumerable<BaseEntity> list) : base(list.Cast<EventOutcome>().ToList()) { }
    }
}
