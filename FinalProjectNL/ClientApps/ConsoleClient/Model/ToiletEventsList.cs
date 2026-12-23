using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class ToiletEventsList : List<ToiletingEvent>
    {
        public ToiletEventsList() { }
        public ToiletEventsList(IEnumerable<ToiletingEvent> list) : base(list) { }
        public ToiletEventsList(IEnumerable<BaseEntity> list) : base(list.Cast<ToiletingEvent>().ToList()) { }

        // שליפת היסטוריית אירועים של תלמיד ספציפי ממוינת מהחדש לישן
        public ToiletEventsList GetEventsByStudent(int studentId)
        {
            return new ToiletEventsList(
                this.Where(e => e.Student != null && e.Student.Id == studentId)
                    .OrderByDescending(e => e.EventTime)
            );
        }

        // סינון לפי מיקום (בית הספר / בית)
        public ToiletEventsList FilterByLocation(bool isAtSchool)
        {
            return new ToiletEventsList(this.Where(e => e.IsAtSchool == isAtSchool));
        }

        // סינון לפי טווח תאריכים
        public ToiletEventsList FilterByDateRange(DateTime fromDate, DateTime toDate)
        {
            return new ToiletEventsList(this.Where(e => e.EventTime >= fromDate && e.EventTime <= toDate));
        }

        // סינון אירועים שיזם הילד בעצמו
        public ToiletEventsList FilterChildInitiated()
        {
            return new ToiletEventsList(this.Where(e => e.IsInitiatedByChild));
        }

        // חישוב אחוז היוזמה העצמית של תלמיד בטווח ימים
        public double GetChildInitiationRate(int studentId, int daysBack)
        {
            DateTime fromDate = DateTime.Now.AddDays(-daysBack);
            var relevantEvents = this.Where(e => e.Student != null && e.Student.Id == studentId && e.EventTime >= fromDate).ToList();

            if (relevantEvents.Count == 0)
                return 0;

            int initiatedCount = relevantEvents.Count(e => e.IsInitiatedByChild);
            return (double)initiatedCount / relevantEvents.Count * 100;
        }

        // מיון מהחדש לישן
        public ToiletEventsList SortByDateDescending()
        {
            return new ToiletEventsList(this.OrderByDescending(e => e.EventTime));
        }

        // מיון מהישן לחדש
        public ToiletEventsList SortByDateAscending()
        {
            return new ToiletEventsList(this.OrderBy(e => e.EventTime));
        }
    }
}
