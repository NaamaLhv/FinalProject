using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    // רשומה בטבלת התיעוד השבועית (נספח 6)
    public class ToiletingEvent : BaseEntity
    {
        private Student student;
        private User reportedBy;
        private EventOutcome outcome;       // הצלחה בשירותים / פספוס / לקיחה ללא עשייה
        private EventType excretionType; // שתן / צואה / ללא
        private DateTime eventTime;
        private bool isInitiatedByChild;     // טור היוזמה (האם הילד ביקש/הלך לבד)
        private bool isAtSchool;             // הפרדה בין דיווח בבית הספר לדיווח בבית

        public Student Student { get => student; set => student = value; }
        public User ReportedBy { get => reportedBy; set => reportedBy = value; }
        public EventOutcome Outcome { get => outcome; set => outcome = value; }
        public EventType ExcretionType { get => excretionType; set => excretionType = value; }
        public DateTime EventTime { get => eventTime; set => eventTime = value; }
        public bool IsInitiatedByChild { get => isInitiatedByChild; set => isInitiatedByChild = value; }
        public bool IsAtSchool { get => isAtSchool; set => isAtSchool = value; }
    }
}
