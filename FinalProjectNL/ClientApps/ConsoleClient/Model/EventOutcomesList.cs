using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class EventOutcomesList : List<EventOutcome>
    {
        public EventOutcomesList() { }
        public EventOutcomesList(IEnumerable<EventOutcome> list) : base(list) { }
        public EventOutcomesList(IEnumerable<BaseEntity> list) : base(list.Cast<EventOutcome>().ToList()) { }

        // סינון לפי שם תוצאה
        public EventOutcomesList FilterByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return new EventOutcomesList(this);
            return new EventOutcomesList(this.Where(o => o.OutcomeName != null && o.OutcomeName.Contains(namePart)));
        }

        // שליפה לפי מזהה
        public EventOutcome GetById(int id)
        {
            return this.FirstOrDefault(o => o.Id == id);
        }

        // מיון לפי שם תוצאה
        public EventOutcomesList SortByName()
        {
            return new EventOutcomesList(this.OrderBy(o => o.OutcomeName));
        }
    }
}
