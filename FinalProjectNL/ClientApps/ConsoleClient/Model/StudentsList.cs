using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class StudentsList : List<Student>
    {
        public StudentsList() { }
        public StudentsList(IEnumerable<Student> list) : base(list) { }
        public StudentsList(IEnumerable<BaseEntity> list) : base(list.Cast<Student>().ToList()) { }

        // סינון תלמידים לפי שלב גמילה נוכחי
        public StudentsList GetStudentsByStage(int stageId)
        {
            return new StudentsList(this.Where(s => s.CurrentStage != null && s.CurrentStage.Id == stageId));
        }

        // סינון תלמידים לפי סוג תוכנית
        public StudentsList GetStudentsByProgram(int programId)
        {
            return new StudentsList(this.Where(s => s.CurrentProgram != null && s.CurrentProgram.Id == programId));
        }

        // סינון תלמידים הממתינים לאישור המלצת מעבר שלב
        public StudentsList GetStudentsWithPendingRecommendation()
        {
            return new StudentsList(this.Where(s => s.RecommendedStage != null));
        }

        // מיון לפי שם משפחה ואז שם פרטי
        public StudentsList SortByName()
        {
            return new StudentsList(this.OrderBy(s => s.LastName).ThenBy(s => s.FirstName));
        }

        // מיון לפי סדר השלב הנוכחי
        public StudentsList SortByStageOrder()
        {
            return new StudentsList(this.OrderBy(s => s.CurrentStage != null ? s.CurrentStage.StageOrder : int.MaxValue));
        }

        // מיון לפי תאריך תחילת התוכנית
        public StudentsList SortByProgramStartDate()
        {
            return new StudentsList(this.OrderBy(s => s.ProgramStartDate));
        }
    }
}
