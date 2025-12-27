using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VarlikKatmani.Base;

namespace VarlikKatmani
{
    public class Urunler : IModel
    {
        public int Id { get; set; }
        public string UrunAdi { get; set; }
        public decimal fiyat { get; set; }
        public int stokAdedi { get; set; }
        public int KategoriID { get; set; }
        public string KategoriAdi { get; set; }
        public string beden { get; set; }
        public string urunAciklamasi { get; set; }

        public SqlParameter[] GetDeleteParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@urunID", this.Id)
            };
        }
        public SqlParameter[] GetInsertParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@urunAdi", this.UrunAdi),
                new SqlParameter("@fiyat", this.fiyat),
                new SqlParameter("@stokAdedi", this.stokAdedi),
                new SqlParameter("@kategoriID", this.KategoriID),
                new SqlParameter("@kategoriAdi", this.KategoriAdi),
                new SqlParameter("@beden", this.beden),
                new SqlParameter("@urunAciklamasi", this.urunAciklamasi)
            };
        }
        public SqlParameter[] GetUpdateParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@urunID", this.Id),
                new SqlParameter("@urunAdi", this.UrunAdi),
                new SqlParameter("@fiyat", this.fiyat),
                new SqlParameter("@stokAdedi", this.stokAdedi),
                new SqlParameter("@kategoriID", this.KategoriID),
                new SqlParameter("@kategoriAdi", this.KategoriAdi),
                new SqlParameter("@beden", this.beden),
                new SqlParameter("@urunAciklamasi", this.urunAciklamasi)

            };
        }

        public void Read(SqlDataReader reader)
        {
            Id = Convert.ToInt32(reader["urunID"]);
            UrunAdi = reader["urunAdi"].ToString();
            fiyat = Convert.ToDecimal(reader["fiyat"]);
            stokAdedi = Convert.ToInt32(reader["stokAdedi"]);

            KategoriID = reader["kategoriID"] == DBNull.Value
                ? 0
                : Convert.ToInt32(reader["kategoriID"]);

            KategoriAdi = reader["kategoriAdi"] == DBNull.Value
                ? ""
                : reader["kategoriAdi"].ToString();

            beden = reader["beden"] == DBNull.Value
                ? ""
                : reader["beden"].ToString();

            urunAciklamasi = reader["urunAciklamasi"] == DBNull.Value
                ? ""
                : reader["urunAciklamasi"].ToString();
        }

    }
}

