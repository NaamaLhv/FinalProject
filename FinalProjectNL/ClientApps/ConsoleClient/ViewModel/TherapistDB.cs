using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class TherapistDB : UserDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Therapist();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Therapist therapist = entity as Therapist;
            base.CreateModel(therapist);
            return therapist;
        }

        public TherapistsList SelectAll()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN TherapistsTbl ON PeopleTbl.Id = TherapistsTbl.Id)";
            return new TherapistsList(base.Select());
        }

        public async Task<TherapistsList> SelectAllAsync()
        {
            command.CommandText = @"SELECT *, PeopleTbl.Id AS Id
                                    FROM ((PeopleTbl
                                    INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                    INNER JOIN TherapistsTbl ON PeopleTbl.Id = TherapistsTbl.Id)";
            return new TherapistsList(await base.SelectAsync());
        }

        public Therapist SelectById(int id)
        {
            command.CommandText = $@"SELECT *, PeopleTbl.Id AS Id
                                     FROM ((PeopleTbl
                                     INNER JOIN UsersTbl ON PeopleTbl.Id = UsersTbl.PersonId)
                                     INNER JOIN TherapistsTbl ON PeopleTbl.Id = TherapistsTbl.Id)
                                     WHERE PeopleTbl.Id = {id}";
            List<BaseEntity> list = base.Select();
            return list.Count == 1 ? list[0] as Therapist : null;
        }

        public override void Insert(BaseEntity entity)
        {
            Therapist therapist = entity as Therapist;
            if (therapist != null)
            {
                inserted.Add(new ChangeEntity(((PeopleDB)this).CreateInsertSQL, therapist, true));
                inserted.Add(new ChangeEntity(base.CreateInsertSQL, therapist, false));
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, therapist, false));
            }
        }

        public override void Update(BaseEntity entity)
        {
            Therapist therapist = entity as Therapist;
            if (therapist != null)
            {
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateUpdateSQL, therapist, false));
                updated.Add(new ChangeEntity(base.CreateUpdateSQL, therapist, false));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            Therapist therapist = entity as Therapist;
            if (therapist != null)
            {
                updated.Add(new ChangeEntity(this.CreateDeleteSQL, therapist, false));
                updated.Add(new ChangeEntity(base.CreateDeleteSQL, therapist, false));
                updated.Add(new ChangeEntity(((PeopleDB)this).CreateDeleteSQL, therapist, false));
            }
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Therapist t = entity as Therapist;
            cmd.CommandText = "INSERT INTO TherapistsTbl (Id) VALUES (@Id)";
            cmd.Parameters.AddWithValue("@Id", t.Id);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd) { }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Therapist t = entity as Therapist;
            cmd.CommandText = "DELETE FROM TherapistsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", t.Id);
        }
    }
}
