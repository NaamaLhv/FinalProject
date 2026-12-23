using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class EventTypesList : List<EventType>
    {
        public EventTypesList() { }
        public EventTypesList(IEnumerable<EventType> list) : base(list) { }
        public EventTypesList(IEnumerable<BaseEntity> list) : base(list.Cast<EventType>().ToList()) { }

        // סינון לפי שם סוג יציאה
        public EventTypesList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new EventTypesList(this);
            return new EventTypesList(this.Where(e => e.TypeName != null && e.TypeName.Contains(namePart)));
        }

        // שליפה לפי מזהה
        public EventType GetById(int id)
        {
            return this.FirstOrDefault(e => e.Id == id);
        }

        // מיון לפי שם סוג יציאה
        public EventTypesList SortByName()
        {
            return new EventTypesList(this.OrderBy(e => e.TypeName));
        }
    }
}
