using System;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class TrainingStageDB : BaseDB
    {
        private static TrainingStagesList list = null;

        protected override BaseEntity NewEntity()
        {
            return new TrainingStage();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            TrainingStage stage = entity as TrainingStage;
            stage.Id = (int)reader["Id"];
            stage.StageName = reader["StageName"].ToString();
            stage.StageOrder = (int)reader["StageOrder"];
            stage.RequiredSuccessRate = Convert.ToDouble(reader["RequiredSuccessRate"]);
            return stage;
        }

        public TrainingStagesList SelectAll()
        {
            command.CommandText = "SELECT * FROM TrainingStagesTbl ORDER BY StageOrder";
            list = new TrainingStagesList(base.Select());
            return list;
        }

        public async Task<TrainingStagesList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM TrainingStagesTbl ORDER BY StageOrder";
            list = new TrainingStagesList(await base.SelectAsync());
            return list;
        }

        public static TrainingStage SelectById(int id)
        {
            if (list == null)
            {
                TrainingStageDB db = new TrainingStageDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(s => s.Id == id);
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainingStage s = entity as TrainingStage;
            cmd.CommandText = "INSERT INTO TrainingStagesTbl (StageName, StageOrder, RequiredSuccessRate) VALUES (@StageName, @StageOrder, @RequiredSuccessRate)";
            cmd.Parameters.AddWithValue("@StageName", s.StageName);
            cmd.Parameters.AddWithValue("@StageOrder", s.StageOrder);
            cmd.Parameters.AddWithValue("@RequiredSuccessRate", s.RequiredSuccessRate);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainingStage s = entity as TrainingStage;
            cmd.CommandText = "UPDATE TrainingStagesTbl SET StageName = @StageName, StageOrder = @StageOrder, RequiredSuccessRate = @RequiredSuccessRate WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@StageName", s.StageName);
            cmd.Parameters.AddWithValue("@StageOrder", s.StageOrder);
            cmd.Parameters.AddWithValue("@RequiredSuccessRate", s.RequiredSuccessRate);
            cmd.Parameters.AddWithValue("@Id", s.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainingStage s = entity as TrainingStage;
            cmd.CommandText = "DELETE FROM TrainingStagesTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", s.Id);
        }
    }
}
