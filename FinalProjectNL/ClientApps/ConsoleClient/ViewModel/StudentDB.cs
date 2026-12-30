using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class StudentDB : PeopleDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Student();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Student student = entity as Student;
            base.CreateModel(student);

            student.CurrentProgram = reader["CurrentProgramId"] != DBNull.Value
                ? ProgramTypeDB.SelectById((int)reader["CurrentProgramId"]) : null;
            student.CurrentStage = reader["CurrentStageId"] != DBNull.Value
                ? TrainingStageDB.SelectById((int)reader["CurrentStageId"]) : null;
            student.RecommendedStage = reader["RecommendedStageId"] != DBNull.Value
                ? TrainingStageDB.SelectById((int)reader["RecommendedStageId"]) : null;
            student.ProgramStartDate = (DateTime)reader["ProgramStartDate"];
            student.RemovalHoursPerDay = (int)reader["RemovalHoursPerDay"];
            student.IntervalMinutes = (int)reader["IntervalMinutes"];

            return student;
        }

        public StudentsList SelectAll()
        {
            command.CommandText = "SELECT *, PeopleTbl.Id AS Id FROM (PeopleTbl INNER JOIN StudentsTbl ON PeopleTbl.Id = StudentsTbl.Id)";
            return new StudentsList(base.Select());
        }

        public async Task<StudentsList> SelectAllAsync()
        {
            command.CommandText = "SELECT *, PeopleTbl.Id AS Id FROM (PeopleTbl INNER JOIN StudentsTbl ON PeopleTbl.Id = StudentsTbl.Id)";
            return new StudentsList(await base.SelectAsync());
        }

        public StudentsList SelectByName(string firstName, string lastName)
        {
            command.CommandText = $"SELECT *, PeopleTbl.Id AS Id FROM (PeopleTbl INNER JOIN StudentsTbl ON PeopleTbl.Id = StudentsTbl.Id) " +
                                  $"WHERE FirstName = N'{firstName}' AND LastName = N'{lastName}'";
            return new StudentsList(base.Select());
        }

        public Student SelectById(int id)
        {
            command.CommandText = $"SELECT *, PeopleTbl.Id AS Id FROM (PeopleTbl INNER JOIN StudentsTbl ON PeopleTbl.Id = StudentsTbl.Id) " +
                                  $"WHERE PeopleTbl.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Student : null;
        }

        // --- שלב ב': ירושה עם ChangeEntity ---
        public override void Insert(BaseEntity entity)
        {
            Student student = entity as Student;
            if (student != null)
            {
                inserted.Add(new ChangeEntity(base.CreateInsertSQL, student, true));
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, student, false));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Student student = entity as Student;
            if (student != null)
            {
                updated.Add(new ChangeEntity(base.CreateUpdateSQL, student, false));
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, student, false));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Student student = entity as Student;
            if (student != null)
            {
                updated.Add(new ChangeEntity(this.CreateDeleteSQL, student, false));
                updated.Add(new ChangeEntity(base.CreateDeleteSQL, student, false));
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Student s = entity as Student;
            cmd.CommandText = @"INSERT INTO StudentsTbl (Id, CurrentProgramId, CurrentStageId, RecommendedStageId, ProgramStartDate, RemovalHoursPerDay, IntervalMinutes)
                                VALUES (@Id, @CurrentProgramId, @CurrentStageId, @RecommendedStageId, @ProgramStartDate, @RemovalHoursPerDay, @IntervalMinutes)";
            cmd.Parameters.AddWithValue("@Id", s.Id);
            cmd.Parameters.AddWithValue("@CurrentProgramId", s.CurrentProgram != null ? (object)s.CurrentProgram.Id : DBNull.Value);
            cmd.Parameters.AddWithValue("@CurrentStageId", s.CurrentStage != null ? (object)s.CurrentStage.Id : DBNull.Value);
            cmd.Parameters.AddWithValue("@RecommendedStageId", s.RecommendedStage != null ? (object)s.RecommendedStage.Id : DBNull.Value);
            cmd.Parameters.AddWithValue("@ProgramStartDate", s.ProgramStartDate);
            cmd.Parameters.AddWithValue("@RemovalHoursPerDay", s.RemovalHoursPerDay);
            cmd.Parameters.AddWithValue("@IntervalMinutes", s.IntervalMinutes);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Student s = entity as Student;
            cmd.CommandText = @"UPDATE StudentsTbl SET CurrentProgramId = @CurrentProgramId, CurrentStageId = @CurrentStageId,
                                RecommendedStageId = @RecommendedStageId, ProgramStartDate = @ProgramStartDate,
                                RemovalHoursPerDay = @RemovalHoursPerDay, IntervalMinutes = @IntervalMinutes
                                WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@CurrentProgramId", s.CurrentProgram != null ? (object)s.CurrentProgram.Id : DBNull.Value);
            cmd.Parameters.AddWithValue("@CurrentStageId", s.CurrentStage != null ? (object)s.CurrentStage.Id : DBNull.Value);
            cmd.Parameters.AddWithValue("@RecommendedStageId", s.RecommendedStage != null ? (object)s.RecommendedStage.Id : DBNull.Value);
            cmd.Parameters.AddWithValue("@ProgramStartDate", s.ProgramStartDate);
            cmd.Parameters.AddWithValue("@RemovalHoursPerDay", s.RemovalHoursPerDay);
            cmd.Parameters.AddWithValue("@IntervalMinutes", s.IntervalMinutes);
            cmd.Parameters.AddWithValue("@Id", s.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Student s = entity as Student;
            cmd.CommandText = "DELETE FROM StudentsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", s.Id);
        }
    }
}
