using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EventOutcome : BaseEntity
    {
        private string outcomeName; // "הצלחה בשירותים", "פספוס", "לקיחה ללא עשייה"
        public string OutcomeName { get => outcomeName; set => outcomeName = value; }
    }
}
