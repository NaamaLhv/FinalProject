using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class TeachersList : List<Teacher>
    {
        public TeachersList() { }
        public TeachersList(IEnumerable<Teacher> list) : base(list) { }
        public TeachersList(IEnumerable<BaseEntity> list) : base(list.Cast<Teacher>().ToList()) { }
    }
}
