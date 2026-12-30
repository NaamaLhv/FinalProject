using System;
using System.Data.SqlClient;
using Model;

namespace ViewModel
{
    public abstract class UserDB : PeopleDB
    {
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User user = entity as User;
            base.CreateModel(user);

            user.Username = reader["Username"].ToString();
            user.Password = reader["Pasword"].ToString(); // תואם ל-Create.sql
            user.Phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : null;
            return user;
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            User u = entity as User;
            cmd.CommandText = "INSERT INTO UsersTbl (PersonId, Username, Pasword, Phone) VALUES (@PersonId, @Username, @Pasword, @Phone)";
            cmd.Parameters.AddWithValue("@PersonId", u.Id);
            cmd.Parameters.AddWithValue("@Username", u.Username);
            cmd.Parameters.AddWithValue("@Pasword", u.Password);
            cmd.Parameters.AddWithValue("@Phone", (object)u.Phone ?? DBNull.Value);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            User u = entity as User;
            cmd.CommandText = "UPDATE UsersTbl SET Username = @Username, Pasword = @Pasword, Phone = @Phone WHERE PersonId = @PersonId";
            cmd.Parameters.AddWithValue("@Username", u.Username);
            cmd.Parameters.AddWithValue("@Pasword", u.Password);
            cmd.Parameters.AddWithValue("@Phone", (object)u.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PersonId", u.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            User u = entity as User;
            cmd.CommandText = "DELETE FROM UsersTbl WHERE PersonId = @PersonId";
            cmd.Parameters.AddWithValue("@PersonId", u.Id);
        }
    }
}
