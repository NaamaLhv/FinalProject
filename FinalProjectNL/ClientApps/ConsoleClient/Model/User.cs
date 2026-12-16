using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public abstract class User
    {
        private string username;
        private string password;
        private Person person;

        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
        public Person Person { get => person; set => person = value; }

    }
    public class Coordinator : User { } // רכזת - הרשאת על ואישור מעבר שלב
    public class Teacher : User { } // מחנכת כיתה (Case Manager)
    public class Assistant : User { } // סייעת כיתתית (מתעדת שוטפת בשטח)
    public class Therapist : User { } // צוות מקצועות הבריאות (ריפוי בעיסוק, קלינאית, פיזיו, עו"ס)
    public class Parent : User { } // הורה (מתעד בבית וצופה בילד שלו)
}
