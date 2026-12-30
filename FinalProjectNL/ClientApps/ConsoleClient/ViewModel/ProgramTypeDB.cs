using System;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class ProgramTypeDB : BaseDB
    {
        private static ProgramTypesList list = null;

        protected override BaseEntity NewEntity()
        {
            return new ProgramType();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ProgramType pt = entity as ProgramType;
            pt.Id = (int)reader["Id"];
            pt.ProgramName = reader["ProgramName"].ToString();
            pt.Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : null;
            return pt;
        }

        public ProgramTypesList SelectAll()
        {
            command.CommandText = "SELECT * FROM ProgramTypesTbl";
            list = new ProgramTypesList(base.Select());
            return list;
        }

        public async Task<ProgramTypesList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM ProgramTypesTbl";
            list = new ProgramTypesList(await base.SelectAsync());
            return list;
        }

        public static ProgramType SelectById(int id)
        {
            if (list == null)
            {
                ProgramTypeDB db = new ProgramTypeDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(p => p.Id == id);
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            ProgramType pt = entity as ProgramType;
            cmd.CommandText = "INSERT INTO ProgramTypesTbl (ProgramName, Description) VALUES (@ProgramName, @Description)";
            cmd.Parameters.AddWithValue("@ProgramName", pt.ProgramName);
            cmd.Parameters.AddWithValue("@Description", (object)pt.Description ?? DBNull.Value);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            ProgramType pt = entity as ProgramType;
            cmd.CommandText = "UPDATE ProgramTypesTbl SET ProgramName = @ProgramName, Description = @Description WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@ProgramName", pt.ProgramName);
            cmd.Parameters.AddWithValue("@Description", (object)pt.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Id", pt.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            ProgramType pt = entity as ProgramType;
            cmd.CommandText = "DELETE FROM ProgramTypesTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", pt.Id);
        }
    }
}
