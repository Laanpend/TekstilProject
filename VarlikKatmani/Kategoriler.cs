using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VarlikKatmani.Base;

namespace VarlikKatmani
{
    public class Kategoriler : IModel
    {
        public int Id { get; set; }
        public String KategoriAdi { get; set; }

        public SqlParameter[] GetDeleteParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@KategoriID", this.Id)
            };
        }

        public SqlParameter[] GetInsertParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@KategoriAdi", this.KategoriAdi)
            };
        }

        public SqlParameter[] GetUpdateParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@KategoriID",this.Id),
                new SqlParameter("@KategoriAdi", this.KategoriAdi)
            };
        }

        public void Read(SqlDataReader reader)
        {
            this.Id = Convert.ToInt32(reader["KategoriID"]);
            this.KategoriAdi = Convert.ToString(reader["KategoriAdi"]);
        }
    }
}
