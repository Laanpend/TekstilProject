using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VarlikKatmani.Base;

namespace VarlikKatmani
{
    public class Satislar : IModel
    {
        public int Id { get; set; }
        public int UrunId { get; set; }
        public DateTime SatisTarihi { get; set; }
        public string UrunAdi { get; set; }
        public decimal SatisFiyati { get; set; }

        public SqlParameter[] GetDeleteParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@SatislarID", this.Id)
            };
        }

        public SqlParameter[] GetInsertParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@UrunId", this.UrunId),
                new SqlParameter("@SatisTarihi", this.SatisTarihi),
                new SqlParameter("@UrunAdi",this.UrunAdi),
                new SqlParameter("@SatisFiyati",this.SatisFiyati)
            };
        }

        public SqlParameter[] GetUpdateParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@SatislarID", this.Id),
                new SqlParameter("@UrunId", this.UrunId),
                new SqlParameter("@SatisTarihi", this.SatisTarihi),
                new SqlParameter("@UrunAdi",this.UrunAdi),
                new SqlParameter("@SatisFiyati",this.SatisFiyati)
            };
        }

        public void Read(SqlDataReader reader)
        {
            this.Id = Convert.ToInt32(reader["SatislarID"]);
            this.UrunId = Convert.ToInt32(reader["UrunId"]);
            this.SatisTarihi = Convert.ToDateTime(reader["SatisTarihi"]);
            this.UrunAdi = reader["UrunAdi"].ToString();
            this.SatisFiyati = Convert.ToDecimal(reader["SatisFiyati"]);
        }
    }
}
