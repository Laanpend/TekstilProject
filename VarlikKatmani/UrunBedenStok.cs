using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VarlikKatmani.Base;

namespace VarlikKatmani
{
    public class UrunBedenStok : IModel
    {
        public string Beden { get; set; }
        public int StokAdedi { get; set; }
        public int Id { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public SqlParameter[] GetDeleteParameters()
        {
            throw new NotImplementedException();
        }

        public SqlParameter[] GetInsertParameters()
        {
            throw new NotImplementedException();
        }

        public SqlParameter[] GetUpdateParameters()
        {
            throw new NotImplementedException();
        }

        public void Read(SqlDataReader reader)
        {
            Beden = reader["beden"].ToString();
            StokAdedi = Convert.ToInt32(reader["stokAdedi"]);
        }
    }

}
