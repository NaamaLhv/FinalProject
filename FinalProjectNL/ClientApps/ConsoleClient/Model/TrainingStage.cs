using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TrainingStage : BaseEntity
    {
        private string stageName;        // למשל: "ילד מאומן", "ילד בתהליכי מעבר"
        private int stageOrder;          // 1 עד 7
        private double requiredSuccessRate; // אחוז הצלחה נדרש למעבר (למשל 85% למאומן, 95% לגמול)

        public string StageName { get => stageName; set => stageName = value; }
        public int StageOrder { get => stageOrder; set => stageOrder = value; }
        public double RequiredSuccessRate { get => requiredSuccessRate; set => requiredSuccessRate = value; }
    }
}
