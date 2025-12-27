using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VarlikKatmani.Base;

namespace VarlikKatmani
{
    public class Departman : IModel 
    {
        public int Id { get; set; }
        public string DepartmanAdi { get; set; }

        public SqlParameter[] GetDeleteParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@DepartmanID", this.Id)
            };
        }

        public SqlParameter[] GetInsertParameters()
        {
            return new SqlParameter[]
             {
                new SqlParameter("@DepartmanAdi", this.DepartmanAdi)
             };
        }

        public SqlParameter[] GetUpdateParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@DepartmanID", this.Id),
                new SqlParameter("@DepartmanAdi", this.DepartmanAdi),
            };
        }

        public void Read(SqlDataReader reader)
        {
            this.Id = Convert.ToInt32(reader["DepartmanID"]);
            this.DepartmanAdi = reader["DepartmanAdi"].ToString();
        }
    }
}
