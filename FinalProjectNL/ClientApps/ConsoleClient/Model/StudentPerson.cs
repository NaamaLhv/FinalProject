using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    // מחלקת קישור המקשרת בין תלמיד (Student) לבין גורם מלווה (Person - הורה, מורה, סייעת או מטפלת)
    public class StudentPerson : BaseEntity
    {
        private Student student;
        private Person person;
        private string relationType; // אופציונלי: תיאור הקשר (למשל: "הורה", "מחנכת", "מרפאה בעיסוק")

        public Student Student { get => student; set => student = value; }
        public Person Person { get => person; set => person = value; }
        public string RelationType { get => relationType; set => relationType = value; }
    }

    // מחלקת האוסף התואמת עם 3 הבנאים הקבועים
    public class StudentPersonsList : List<StudentPerson>
    {
        public StudentPersonsList() { }
        public StudentPersonsList(IEnumerable<StudentPerson> list) : base(list) { }
        public StudentPersonsList(IEnumerable<BaseEntity> list) : base(list.Cast<StudentPerson>().ToList()) { }

        // שליפת כל אנשי הקשר והצוות של תלמיד מסוים
        public StudentPersonsList GetPeopleByStudent(int studentId)
        {
            return new StudentPersonsList(this.Where(sp => sp.Student.Id == studentId));
        }

        // שליפת כל התלמידים המשויכים לאדם מסוים (למשל כל התלמידים של מורה או הילדים של הורה)
        public StudentPersonsList GetStudentsByPerson(int personId)
        {
            return new StudentPersonsList(this.Where(sp => sp.Person.Id == personId));
        }
    }
}
