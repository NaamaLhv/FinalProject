using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class ToiletEventDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new ToiletEvent();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ToiletEvent ev = entity as ToiletEvent;
            ev.Id = (int)reader["Id"];

            StudentDB studentDB = new StudentDB();
            ev.Student = studentDB.SelectById((int)reader["StudentId"]);

            ev.Outcome = EventOutcomeDB.SelectById((int)reader["OutcomeId"]);
            ev.EventType = EventTypeDB.SelectById((int)reader["EventTypeId"]);

            ev.EventTime = (DateTime)reader["EventTime"];
            ev.IsInitiatedByChild = (bool)reader["IsInitiatedByChild"];
            ev.IsAtSchool = (bool)reader["IsAtSchool"];

            return ev;
        }

        public ToiletEventsList SelectAll()
        {
            command.CommandText = "SELECT * FROM ToiletEventsTbl ORDER BY EventTime DESC";
            return new ToiletEventsList(base.Select());
        }

        public async Task<ToiletEventsList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM ToiletEventsTbl ORDER BY EventTime DESC";
            return new ToiletEventsList(await base.SelectAsync());
        }

        public ToiletEventsList SelectByStudentId(int studentId)
        {
            command.CommandText = $"SELECT * FROM ToiletEventsTbl WHERE StudentId = {studentId} ORDER BY EventTime DESC";
            return new ToiletEventsList(base.Select());
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            ToiletEvent ev = entity as ToiletEvent;
            cmd.CommandText = @"INSERT INTO ToiletEventsTbl (StudentId, ReportedById, OutcomeId, EventTypeId, EventTime, IsInitiatedByChild, IsAtSchool)
                                VALUES (@StudentId, @ReportedById, @OutcomeId, @EventTypeId, @EventTime, @IsInitiatedByChild, @IsAtSchool)";
            cmd.Parameters.AddWithValue("@StudentId", ev.Student.Id);
            cmd.Parameters.AddWithValue("@ReportedById", ev.ReportedBy != null ? ev.ReportedBy.Id : 0);
            cmd.Parameters.AddWithValue("@OutcomeId", ev.Outcome.Id);
            cmd.Parameters.AddWithValue("@EventTypeId", ev.EventType.Id);
            cmd.Parameters.AddWithValue("@EventTime", ev.EventTime);
            cmd.Parameters.AddWithValue("@IsInitiatedByChild", ev.IsInitiatedByChild);
            cmd.Parameters.AddWithValue("@IsAtSchool", ev.IsAtSchool);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            ToiletEvent ev = entity as ToiletEvent;
            cmd.CommandText = @"UPDATE ToiletEventsTbl SET StudentId = @StudentId, ReportedById = @ReportedById,
                                OutcomeId = @OutcomeId, EventTypeId = @EventTypeId, EventTime = @EventTime,
                                IsInitiatedByChild = @IsInitiatedByChild, IsAtSchool = @IsAtSchool
                                WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@StudentId", ev.Student.Id);
            cmd.Parameters.AddWithValue("@ReportedById", ev.ReportedBy != null ? ev.ReportedBy.Id : 0);
            cmd.Parameters.AddWithValue("@OutcomeId", ev.Outcome.Id);
            cmd.Parameters.AddWithValue("@EventTypeId", ev.EventType.Id);
            cmd.Parameters.AddWithValue("@EventTime", ev.EventTime);
            cmd.Parameters.AddWithValue("@IsInitiatedByChild", ev.IsInitiatedByChild);
            cmd.Parameters.AddWithValue("@IsAtSchool", ev.IsAtSchool);
            cmd.Parameters.AddWithValue("@Id", ev.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            ToiletEvent ev = entity as ToiletEvent;
            cmd.CommandText = "DELETE FROM ToiletEventsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", ev.Id);
        }
    }
}
