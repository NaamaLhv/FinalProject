using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class TeacherDB : UserDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Teacher();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            base.CreateModel(teacher);
            return teacher;
        }

        public TeachersList SelectAll()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN TeachersTbl ON PeopleTbl.Id = TeachersTbl.Id)";
            return new TeachersList(base.Select());
        }

        public async Task<TeachersList> SelectAllAsync()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN TeachersTbl ON PeopleTbl.Id = TeachersTbl.Id)";
            return new TeachersList(await base.SelectAsync());
        }

        public Teacher SelectById(int id)
        {
            command.CommandText = $@"SELECT *, PeopleTbl.Id AS Id
                                     FROM ((PeopleTbl
                                     INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                     INNER JOIN TeachersTbl ON PeopleTbl.Id = TeachersTbl.Id)
                                     WHERE PeopleTbl.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Teacher : null;
        }

        public override void Insert(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            if (teacher != null)
            {
                inserted.Add(new ChangeEntity(((PeopleDB)this).CreateInsertSQL, teacher, true));
                inserted.Add(new ChangeEntity(base.CreateInsertSQL, teacher, false));
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, teacher, false));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            if (teacher != null)
            {
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateUpdateSQL, teacher, false));
                updated.Add(new ChangeEntity(base.CreateUpdateSQL, teacher, false));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            if (teacher != null)
            {
                updated.Add(new ChangeEntity(this.CreateDeleteSQL, teacher, false));
                updated.Add(new ChangeEntity(base.CreateDeleteSQL, teacher, false));
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateDeleteSQL, teacher, false));
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Teacher t = entity as Teacher;
            cmd.CommandText = "INSERT INTO TeachersTbl (Id) VALUES (@Id)";
            cmd.Parameters.AddWithValue("@Id", t.Id);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            // אין עמודות נוספות לעדכון ב-TeachersTbl
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Teacher t = entity as Teacher;
            cmd.CommandText = "DELETE FROM TeachersTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", t.Id);
        }
    }
}
