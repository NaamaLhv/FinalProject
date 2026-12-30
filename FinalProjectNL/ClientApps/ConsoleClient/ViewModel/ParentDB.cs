using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class ParentDB : UserDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Parent();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Parent parent = entity as Parent;
            base.CreateModel(parent);
            return parent;
        }

        public ParentsList SelectAll()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN ParentsTbl ON PeopleTbl.Id = ParentsTbl.PersonId)";
            return new ParentsList(base.Select());
        }

        public async Task<ParentsList> SelectAllAsync()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN ParentsTbl ON PeopleTbl.Id = ParentsTbl.PersonId)";
            return new ParentsList(await base.SelectAsync());
        }

        public Parent SelectById(int id)
        {
            command.CommandText = $@"SELECT *, PeopleTbl.Id AS Id
                                     FROM ((PeopleTbl
                                     INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                     INNER JOIN ParentsTbl ON PeopleTbl.Id = ParentsTbl.PersonId)
                                     WHERE PeopleTbl.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Parent : null;
        }

        public override void Insert(BaseEntity entity)
        {
            Parent parent = entity as Parent;
            if (parent != null)
            {
                inserted.Add(new ChangeEntity(((PeopleDB)this).CreateInsertSQL, parent, true));
                inserted.Add(new ChangeEntity(base.CreateInsertSQL, parent, false));
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, parent, false));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Parent parent = entity as Parent;
            if (parent != null)
            {
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateUpdateSQL, parent, false));
                updated.Add(new ChangeEntity(base.CreateUpdateSQL, parent, false));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Parent parent = entity as Parent;
            if (parent != null)
            {
                updated.Add(new ChangeEntity(this.CreateDeleteSQL, parent, false));
                updated.Add(new ChangeEntity(base.CreateDeleteSQL, parent, false));
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateDeleteSQL, parent, false));
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Parent p = entity as Parent;
            // תואם לעמודה PersonId ב-ParentsTbl מתוך Create.sql
            cmd.CommandText = "INSERT INTO ParentsTbl (PersonId) VALUES (@PersonId)";
            cmd.Parameters.AddWithValue("@PersonId", p.Id);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd) { }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Parent p = entity as Parent;
            cmd.CommandText = "DELETE FROM ParentsTbl WHERE PersonId = @PersonId";
            cmd.Parameters.AddWithValue("@PersonId", p.Id);
        }
    }
}
