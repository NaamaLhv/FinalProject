// Student.cs
using System;
using System.Linq;

namespace Model
{
    /// <summary>
    /// מייצגת סטודנט בקמפוס (טבלת StudentTBL).
    /// יורשת מ-Person, מכילה אובייקטים עבור התואר והסטטוס האקדמי,
    /// וכן אוסף פנימי של השיעורים בהם הסטודנט רשום (יחס יחיד-רבים).
    /// </summary>
    public class Student : Person
    {
        
        private StudentStatus studentStatus; // יחס הכלה במקום StudentStatusId
        private DateTime registrationDate = DateTime.Today;

        public StudentStatus StudentStatus
        {
            get { return studentStatus; }
            set { studentStatus = value; }
        }

        public DateTime RegistrationDate
        {
            get { return registrationDate; }
            set { registrationDate = value; }
        }

        // --- שדות מחושבים (אינם נשמרים במסד הנתונים) ---

        // שדה מחושב: ותק לימודים בשנים
        public int StudyYears
        {
            get
            {
                int years = DateTime.Today.Year - RegistrationDate.Year;
                if (RegistrationDate.Date > DateTime.Today.AddYears(-years))
                {
                    years--;
                }
                return years < 0 ? 0 : years;
            }
        }

        public Student() { }
    }
}
