using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class StudentPersonsList : List<StudentPerson>
    {
        public StudentPersonsList() { }
        public StudentPersonsList(IEnumerable<StudentPerson> list) : base(list) { }
        public StudentPersonsList(IEnumerable<BaseEntity> list) : base(list.Cast<StudentPerson>().ToList()) { }

        // סינון כל הקשרים של תלמיד ספציפי
        public StudentPersonsList GetByStudentId(int studentId)
        {
            return new StudentPersonsList(Enumerable.Where<StudentPerson>(this, (System.Func<StudentPerson, bool>)(r => r.Student != null && r.Student.Id == studentId)));
        }

        // סינון כל התלמידים המשויכים למלווה/הורה/איש צוות ספציפי
        public StudentPersonsList GetBySupporterId(int PersonId)
        {
            return new StudentPersonsList(Enumerable.Where<StudentPerson>(this, (System.Func<StudentPerson, bool>)(r => r.Person != null && r.Person.Id == PersonId)));
        }

        // סינון לפי סוג קשר (למשל: "אמא", "מחנכת")
        public StudentPersonsList FilterByRelationType(string relationType)
        {
            if (string.IsNullOrWhiteSpace(relationType))
                return new StudentPersonsList((IEnumerable<StudentPerson>)this);
            return new StudentPersonsList(Enumerable.Where<StudentPerson>(this, (System.Func<StudentPerson, bool>)(r => r.RelationType != null && r.RelationType.Contains(relationType))));
        }

        // מיון לפי סוג קשר
        public StudentPersonsList SortByRelationType()
        {
            //return new StudentPersonsList(Enumerable.OrderBy<StudentPerson,>(this, r => r.RelationType));

            return new StudentPersonsList(this.OrderBy(r => r.RelationType));
        }
    }
}
