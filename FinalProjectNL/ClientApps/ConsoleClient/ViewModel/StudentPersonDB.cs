using System.Data.SqlClient;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class StudentPersonDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new StudentPerson();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            StudentPerson sp = entity as StudentPerson;
            sp.Id = (int)reader["Id"];

            StudentDB studentDB = new StudentDB();
            sp.Student = studentDB.SelectById((int)reader["StudentId"]);

            sp.PersonId = (int)reader["PersonId"];
            sp.RelationType = reader["RelationType"].ToString();

            return sp;
        }

        public StudentPersonsList SelectAll()
        {
            command.CommandText = "SELECT * FROM StudentPersonsTbl";
            return new StudentPersonsList(base.Select());
        }

        public async Task<StudentPersonsList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM StudentPersonsTbl";
            return new StudentPersonsList(await base.SelectAsync());
        }

        public StudentPersonsList SelectByStudentId(int studentId)
        {
            command.CommandText = $"SELECT * FROM StudentPersonsTbl WHERE StudentId = {studentId}";
            return new StudentPersonsList(base.Select());
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            StudentPerson sp = entity as StudentPerson;
            cmd.CommandText = "INSERT INTO StudentPersonsTbl (StudentId, PersonId, RelationType) VALUES (@StudentId, @PersonId, @RelationType)";
            cmd.Parameters.AddWithValue("@StudentId", sp.Student.Id);
            cmd.Parameters.AddWithValue("@PersonId", sp.PersonId);
            cmd.Parameters.AddWithValue("@RelationType", sp.RelationType);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            StudentPerson sp = entity as StudentPerson;
            cmd.CommandText = "UPDATE StudentPersonsTbl SET StudentId = @StudentId, PersonId = @PersonId, RelationType = @RelationType WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@StudentId", sp.Student.Id);
            cmd.Parameters.AddWithValue("@PersonId", sp.PersonId);
            cmd.Parameters.AddWithValue("@RelationType", sp.RelationType);
            cmd.Parameters.AddWithValue("@Id", sp.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            StudentPerson sp = entity as StudentPerson;
            cmd.CommandText = "DELETE FROM StudentPersonsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", sp.Id);
        }
    }
}
