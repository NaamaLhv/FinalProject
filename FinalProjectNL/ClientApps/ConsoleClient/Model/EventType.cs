using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EventType : BaseEntity
    {
        private string typeName; // "n1", "n2", "none"
        public string TypeName { get => typeName; set => typeName = value; }
    }
}
