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


}
