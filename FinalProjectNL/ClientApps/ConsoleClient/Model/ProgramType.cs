using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    // סוג התוכנית: "תוכנית גמילה" (הורדת חיתול) מול "תוכנית שירותים" (עם חיתול)
    public class ProgramType : BaseEntity
    {
        private string programName;
        private string description;

        public string ProgramName { get => programName; set => programName = value; }
        public string Description { get => description; set => description = value; }
    }
}
