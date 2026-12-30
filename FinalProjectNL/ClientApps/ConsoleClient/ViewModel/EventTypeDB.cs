using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class EventTypeDB : BaseDB
    {
        private static EventTypesList list = null;

        protected override BaseEntity NewEntity()
        {
            return new EventType();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            EventType et = entity as EventType;
            et.Id = (int)reader["Id"];
            et.TypeName = reader["TypeName"].ToString();
            return et;
        }

        public EventTypesList SelectAll()
        {
            command.CommandText = "SELECT * FROM EventTypesTbl";
            list = new EventTypesList(base.Select());
            return list;
        }

        public async Task<EventTypesList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM EventTypesTbl";
            list = new EventTypesList(await base.SelectAsync());
            return list;
        }

        public static EventType SelectById(int id)
        {
            if (list == null)
            {
                EventTypeDB db = new EventTypeDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(t => t.Id == id);
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            EventType t = entity as EventType;
            cmd.CommandText = "INSERT INTO EventTypesTbl (TypeName) VALUES (@TypeName)";
            cmd.Parameters.AddWithValue("@TypeName", t.TypeName);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            EventType t = entity as EventType;
            cmd.CommandText = "UPDATE EventTypesTbl SET TypeName = @TypeName WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@TypeName", t.TypeName);
            cmd.Parameters.AddWithValue("@Id", t.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            EventType t = entity as EventType;
            cmd.CommandText = "DELETE FROM EventTypesTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", t.Id);
        }
    }
}
