using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class AssistantDB : UserDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Assistant();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Assistant assistant = entity as Assistant;
            base.CreateModel(assistant);
            return assistant;
        }

        public AssistantsList SelectAll()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN AssistantsTbl ON PeopleTbl.Id = AssistantsTbl.Id)";
            return new AssistantsList(base.Select());
        }

        public async Task<AssistantsList> SelectAllAsync()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN AssistantsTbl ON PeopleTbl.Id = AssistantsTbl.Id)";
            return new AssistantsList(await base.SelectAsync());
        }

        public Assistant SelectById(int id)
        {
            command.CommandText = $@"SELECT *, PeopleTbl.Id AS Id
                                     FROM ((PeopleTbl
                                     INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                     INNER JOIN AssistantsTbl ON PeopleTbl.Id = AssistantsTbl.Id)
                                     WHERE PeopleTbl.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Assistant : null;
        }

        public override void Insert(BaseEntity entity)
        {
            Assistant assistant = entity as Assistant;
            if (assistant != null)
            {
                inserted.Add(new ChangeEntity(((PeopleDB)this).CreateInsertSQL, assistant, true));
                inserted.Add(new ChangeEntity(base.CreateInsertSQL, assistant, false));
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, assistant, false));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Assistant assistant = entity as Assistant;
            if (assistant != null)
            {
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateUpdateSQL, assistant, false));
                updated.Add(new ChangeEntity(base.CreateUpdateSQL, assistant, false));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Assistant assistant = entity as Assistant;
            if (assistant != null)
            {
                updated.Add(new ChangeEntity(this.CreateDeleteSQL, assistant, false));
                updated.Add(new ChangeEntity(base.CreateDeleteSQL, assistant, false));
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateDeleteSQL, assistant, false));
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Assistant a = entity as Assistant;
            cmd.CommandText = "INSERT INTO AssistantsTbl (Id) VALUES (@Id)";
            cmd.Parameters.AddWithValue("@Id", a.Id);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd) { }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Assistant a = entity as Assistant;
            cmd.CommandText = "DELETE FROM AssistantsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", a.Id);
        }
    }
}
