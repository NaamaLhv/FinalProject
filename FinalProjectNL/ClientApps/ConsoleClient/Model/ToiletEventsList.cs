using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ToiletingEventsList : List<ToiletingEvent>
    {
        public ToiletingEventsList() { }
        public ToiletingEventsList(IEnumerable<ToiletingEvent> list) : base(list) { }
        public ToiletingEventsList(IEnumerable<BaseEntity> list) : base(list.Cast<ToiletingEvent>().ToList()) { }

        // נוסחה 1 (עמ' 27): חישוב אחוזי הצלחה (שתן וצואה בנפרד!)
        // הצלחות בשירותים חלקי סך כל ההתרוקנויות (הצלחות + פספוסים) כפול 100
        public double CalculateSuccessRate(int studentId, int excretionTypeId, int daysBack)
        {
            DateTime fromDate = DateTime.Now.AddDays(-daysBack);
            var events = this.Where(e => e.Student.Id == studentId
                                      && e.ExcretionType.Id == excretionTypeId
                                      && e.EventTime >= fromDate).ToList();

            int successes = events.Count(e => e.Outcome.OutcomeName == "הצלחה בשירותים");
            int accidents = events.Count(e => e.Outcome.OutcomeName == "פספוס");
            int totalExcretions = successes + accidents;

            if (totalExcretions == 0) return 0;
            return ((double)successes / totalExcretions) * 100;
        }

        // נוסחה 2 (עמ' 27): חישוב אחוזי שימוש בלקיחות לשירותים (זיהוי "לקיחות מיותרות")
        // הצלחות בשירותים חלקי סך הפעמים שהילד נלקח לשירותים (ללא פספוסים) כפול 100
        public double CalculateBathroomUsageRate(int studentId, int daysBack)
        {
            DateTime fromDate = DateTime.Now.AddDays(-daysBack);
            var bathroomVisits = this.Where(e => e.Student.Id == studentId
                                              && e.Outcome.OutcomeName != "פספוס"
                                              && e.EventTime >= fromDate).ToList();

            if (bathroomVisits.Count == 0) return 0;

            int successes = bathroomVisits.Count(e => e.Outcome.OutcomeName == "הצלחה בשירותים");
            return ((double)successes / bathroomVisits.Count) * 100;
        }

        // בדיקת יוזמה עצמית (למעבר משלב "מאומן" לשלב "בתהליכי מעבר" / "גמול")
        public double CalculateInitiationRate(int studentId, int daysBack)
        {
            DateTime fromDate = DateTime.Now.AddDays(-daysBack);
            var successes = this.Where(e => e.Student.Id == studentId
                                         && e.Outcome.OutcomeName == "הצלחה בשירותים"
                                         && e.EventTime >= fromDate).ToList();

            if (successes.Count == 0) return 0;
            int initiated = successes.Count(e => e.IsInitiatedByChild);
            return ((double)initiated / successes.Count) * 100;
        }
    }
}
