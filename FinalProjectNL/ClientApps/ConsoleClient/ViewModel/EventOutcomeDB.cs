using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class EventOutcomeDB : BaseDB
    {
        private static EventOutcomesList list = null;

        protected override BaseEntity NewEntity()
        {
            return new EventOutcome();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            EventOutcome outcome = entity as EventOutcome;
            outcome.Id = (int)reader["Id"];
            outcome.OutcomeName = reader["OutcomeName"].ToString();
            return outcome;
        }

        public EventOutcomesList SelectAll()
        {
            command.CommandText = "SELECT * FROM EventOutcomesTbl";
            list = new EventOutcomesList(base.Select());
            return list;
        }

        public async Task<EventOutcomesList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM EventOutcomesTbl";
            list = new EventOutcomesList(await base.SelectAsync());
            return list;
        }

        public static EventOutcome SelectById(int id)
        {
            if (list == null)
            {
                EventOutcomeDB db = new EventOutcomeDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(o => o.Id == id);
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            EventOutcome o = entity as EventOutcome;
            cmd.CommandText = "INSERT INTO EventOutcomesTbl (OutcomeName) VALUES (@OutcomeName)";
            cmd.Parameters.AddWithValue("@OutcomeName", o.OutcomeName);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            EventOutcome o = entity as EventOutcome;
            cmd.CommandText = "UPDATE EventOutcomesTbl SET OutcomeName = @OutcomeName WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@OutcomeName", o.OutcomeName);
            cmd.Parameters.AddWithValue("@Id", o.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            EventOutcome o = entity as EventOutcome;
            cmd.CommandText = "DELETE FROM EventOutcomesTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", o.Id);
        }
    }
}
