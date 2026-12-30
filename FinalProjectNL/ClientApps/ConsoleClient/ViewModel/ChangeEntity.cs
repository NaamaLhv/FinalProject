using System.Data.SqlClient;
using Model;

namespace ViewModel
{
    public delegate void CreateSql(BaseEntity entity, SqlCommand command);

    public class ChangeEntity
    {
        private BaseEntity entity;
        private CreateSql createSql;
        private bool returnsIdentity;

        // ברירת המחדל true כי רוב הטבלאות וטבלאות האב מייצרות IDENTITY אוטומטי
        public ChangeEntity(CreateSql createSql, BaseEntity entity, bool returnsIdentity = true)
        {
            this.createSql = createSql;
            this.entity = entity;
            this.returnsIdentity = returnsIdentity;
        }

        public BaseEntity Entity { get => entity; set => entity = value; }
        public CreateSql CreateSql { get => createSql; set => createSql = value; }
        public bool ReturnsIdentity { get => returnsIdentity; set => returnsIdentity = value; }
    }
}
