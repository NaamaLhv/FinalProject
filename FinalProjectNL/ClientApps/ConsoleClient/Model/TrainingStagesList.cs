using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class TrainingStagesList : List<TrainingStage>
    {
        public TrainingStagesList() { }
        public TrainingStagesList(IEnumerable<TrainingStage> list) : base(list) { }
        public TrainingStagesList(IEnumerable<BaseEntity> list) : base(list.Cast<TrainingStage>().ToList()) { }

        // סינון שלבים לפי אחוז הצלחה נדרש מינימלי
        public TrainingStagesList FilterByMinSuccessRate(double minRate)
        {
            return new TrainingStagesList(this.Where(s => s.RequiredSuccessRate >= minRate));
        }

        // שליפת השלב הבא לפי סדר השלבים
        public TrainingStage GetNextStage(int currentStageOrder)
        {
            return this.Where(s => s.StageOrder > currentStageOrder)
                       .OrderBy(s => s.StageOrder)
                       .FirstOrDefault();
        }

        // מיון לפי סדר השלבים (1..7)
        public TrainingStagesList SortByOrder()
        {
            return new TrainingStagesList(this.OrderBy(s => s.StageOrder));
        }
    }
}
