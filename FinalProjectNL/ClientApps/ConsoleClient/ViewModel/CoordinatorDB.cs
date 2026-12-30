using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class CoordinatorDB : UserDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Coordinator();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Coordinator coordinator = entity as Coordinator;
            base.CreateModel(coordinator);
            return coordinator;
        }

        public CoordinatorsList SelectAll()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN CoordinatorsTbl ON PeopleTbl.Id = CoordinatorsTbl.Id)";
            return new CoordinatorsList(base.Select());
        }

        public async Task<CoordinatorsList> SelectAllAsync()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN CoordinatorsTbl ON PeopleTbl.Id = CoordinatorsTbl.Id)";
            return new CoordinatorsList(await base.SelectAsync());
        }

        public Coordinator SelectById(int id)
        {
            command.CommandText = $@"SELECT *, PeopleTbl.Id AS Id
                                     FROM ((PeopleTbl
                                     INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                     INNER JOIN CoordinatorsTbl ON PeopleTbl.Id = CoordinatorsTbl.Id)
                                     WHERE PeopleTbl.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Coordinator : null;
        }

        public override void Insert(BaseEntity entity)
        {
            Coordinator coordinator = entity as Coordinator;
            if (coordinator != null)
            {
                inserted.Add(new ChangeEntity(((PeopleDB)this).CreateInsertSQL, coordinator, true));
                inserted.Add(new ChangeEntity(base.CreateInsertSQL, coordinator, false));
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, coordinator, false));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Coordinator coordinator = entity as Coordinator;
            if (coordinator != null)
            {
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateUpdateSQL, coordinator, false));
                updated.Add(new ChangeEntity(base.CreateUpdateSQL, coordinator, false));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Coordinator coordinator = entity as Coordinator;
            if (coordinator != null)
            {
                updated.Add(new ChangeEntity(this.CreateDeleteSQL, coordinator, false));
                updated.Add(new ChangeEntity(base.CreateDeleteSQL, coordinator, false));
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateDeleteSQL, coordinator, false));
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Coordinator c = entity as Coordinator;
            cmd.CommandText = "INSERT INTO CoordinatorsTbl (Id) VALUES (@Id)";
            cmd.Parameters.AddWithValue("@Id", c.Id);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd) { }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Coordinator c = entity as Coordinator;
            cmd.CommandText = "DELETE FROM CoordinatorsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", c.Id);
        }
    }
}
