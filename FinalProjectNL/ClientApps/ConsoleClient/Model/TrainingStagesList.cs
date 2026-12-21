using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class TrainingStagesList : List<TrainingStage>
    {
        public TrainingStagesList() { }
        public TrainingStagesList(IEnumerable<TrainingStage> list) : base(list) { }
        public TrainingStagesList(IEnumerable<BaseEntity> list) : base(list.Cast<TrainingStage>().ToList()) { }
    }
}
