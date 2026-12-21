using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class ToiletingEventsList : List<ToiletingEvent>
    {
        public ToiletingEventsList() { }
        public ToiletingEventsList(IEnumerable<ToiletingEvent> list) : base(list) { }
        public ToiletingEventsList(IEnumerable<BaseEntity> list) : base(list.Cast<ToiletingEvent>().ToList()) { }
    }
}
