using System;
using System.Data.SqlClient;
using Model;

namespace ViewModel
{
    public abstract class PeopleDB : BaseDB
    {
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Person person = entity as Person;
            person.Id = (int)reader["Id"];
            person.FirstName = reader["FirstName"].ToString();
            person.LastName = reader["LastName"].ToString();
            person.BirthDate = (DateTime)reader["BirthDate"];
            return person;
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Person p = entity as Person;
            cmd.CommandText = "INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (@FirstName, @LastName, @BirthDate)";
            cmd.Parameters.AddWithValue("@FirstName", p.FirstName);
            cmd.Parameters.AddWithValue("@LastName", p.LastName);
            cmd.Parameters.AddWithValue("@BirthDate", p.BirthDate);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Person p = entity as Person;
            cmd.CommandText = "UPDATE PeopleTbl SET FirstName = @FirstName, LastName = @LastName, BirthDate = @BirthDate WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@FirstName", p.FirstName);
            cmd.Parameters.AddWithValue("@LastName", p.LastName);
            cmd.Parameters.AddWithValue("@BirthDate", p.BirthDate);
            cmd.Parameters.AddWithValue("@Id", p.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Person p = entity as Person;
            cmd.CommandText = "DELETE FROM PeopleTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", p.Id);
        }
    }
}
