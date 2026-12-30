using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public abstract class BaseDB
    {
        private static string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;
                                                    AttachDbFilename={Path.Combine(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\")), "App_Data", "Database.mdf")};
                                                    Integrated Security=True;
                                                    Connect Timeout=30";

        public static string ConnectionString { get => connectionString; set => connectionString = value; }

        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;

        // רשימות סטטיות מאוחדות לעדכון מושהה וטרנזקציות מרובות טבלאות
        public static List<ChangeEntity> inserted = new List<ChangeEntity>();
        public static List<ChangeEntity> updated = new List<ChangeEntity>(); // משמשת גם לעדכונים וגם למחיקות

        // מתודות אבסטרקטיות שלב א' (Select)
        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity);

        // מתודות אבסטרקטיות שלב ב' (CUD עם פרמטרים)
        protected abstract void CreateInsertSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd);

        public BaseDB()
        {
            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }

        // --- שלב א': שליפה סינכרונית ---
        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();
            try
            {
                command.Connection = connection;
                connection.Open();
                reader = command.ExecuteReader();
                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + command.CommandText);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return list;
        }

        // --- שלב א': שליפה אסינכרונית ---
        protected async Task<List<BaseEntity>> SelectAsync()
        {
            List<BaseEntity> list = new List<BaseEntity>();
            try
            {
                command.Connection = connection;
                await connection.OpenAsync();
                reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + command.CommandText);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return list;
        }

        // --- שלב ב': הוספה, עדכון ומחיקה מושהים ---
        public virtual void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, entity, true));
        }

        public virtual void Update(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, entity, false));
        }

        public virtual void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                updated.Add(new ChangeEntity(this.CreateDeleteSQL, entity, false));
        }

        // --- שלב ב': שמירה סינכרונית בטרנזקציה אטומית ---
        public static int SaveChanges()
        {
            SqlConnection con = new SqlConnection(BaseDB.ConnectionString);
            SqlTransaction trans = null;
            SqlCommand cmd = new SqlCommand();
            int records_affected = 0;

            try
            {
                cmd.Connection = con;
                con.Open();
                trans = con.BeginTransaction();
                cmd.Transaction = trans;

                foreach (ChangeEntity item in inserted)
                {
                    cmd.Parameters.Clear();
                    item.CreateSql(item.Entity, cmd);
                    records_affected += cmd.ExecuteNonQuery();

                    if (item.ReturnsIdentity)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        object scalar = cmd.ExecuteScalar();
                        if (scalar != null && scalar != DBNull.Value)
                            item.Entity.Id = Convert.ToInt32(scalar);
                    }
                }

                foreach (ChangeEntity item in updated)
                {
                    cmd.Parameters.Clear();
                    item.CreateSql(item.Entity, cmd);
                    records_affected += cmd.ExecuteNonQuery();
                }

                trans.Commit();
            }
            catch (Exception e)
            {
                if (trans != null)
                    trans.Rollback();
                records_affected = 0;
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + cmd.CommandText);
            }
            finally
            {
                inserted.Clear();
                updated.Clear();
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            return records_affected;
        }

        // --- שלב ב': שמירה אסינכרונית בטרנזקציה אטומית ---
        public static async Task<int> SaveChangesAsync()
        {
            SqlConnection con = new SqlConnection(BaseDB.ConnectionString);
            SqlTransaction trans = null;
            SqlCommand cmd = new SqlCommand();
            int records_affected = 0;

            try
            {
                cmd.Connection = con;
                await con.OpenAsync();
                trans = con.BeginTransaction();
                cmd.Transaction = trans;

                foreach (ChangeEntity item in inserted)
                {
                    cmd.Parameters.Clear();
                    item.CreateSql(item.Entity, cmd);
                    records_affected += await cmd.ExecuteNonQueryAsync();

                    if (item.ReturnsIdentity)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        object scalar = await cmd.ExecuteScalarAsync();
                        if (scalar != null && scalar != DBNull.Value)
                            item.Entity.Id = Convert.ToInt32(scalar);
                    }
                }

                foreach (ChangeEntity item in updated)
                {
                    cmd.Parameters.Clear();
                    item.CreateSql(item.Entity, cmd);
                    records_affected += await cmd.ExecuteNonQueryAsync();
                }

                trans.Commit();
            }
            catch (Exception e)
            {
                if (trans != null)
                    trans.Rollback();
                records_affected = 0;
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + cmd.CommandText);
            }
            finally
            {
                inserted.Clear();
                updated.Clear();
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            return records_affected;
        }
    }
}
