using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Student : Person
    {
        private ProgramType currentProgram;   // תוכנית גמילה / תוכנית שירותים
        private TrainingStage currentStage;   // השלב הנוכחי מתוך ה-7
        private TrainingStage recommendedStage; // המלצת המערכת האוטומטית (ממתינה לאישור מורשה)
        private DateTime programStartDate;    // תאריך תחילת התוכנית (למעקב של 3-4 חודשים)
        private int removalHoursPerDay;       // שעות הסרת חיתול ביום (למשל מינימום 3 שעות)
        private int intervalMinutes;          // מרווח לקיחה לשירותים בדקות (למשל 60-75 דקות)

        public ProgramType CurrentProgram { get => currentProgram; set => currentProgram = value; }
        public TrainingStage CurrentStage { get => currentStage; set => currentStage = value; }
        public TrainingStage RecommendedStage { get => recommendedStage; set => recommendedStage = value; }
        public DateTime ProgramStartDate { get => programStartDate; set => programStartDate = value; }
        public int RemovalHoursPerDay { get => removalHoursPerDay; set => removalHoursPerDay = value; }
        public int IntervalMinutes { get => intervalMinutes; set => intervalMinutes = value; }
    }
}
