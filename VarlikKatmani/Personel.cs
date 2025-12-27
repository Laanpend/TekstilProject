using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using VarlikKatmani.Base;

namespace VarlikKatmani
{
    public class Personel : IModel
    {
        public int Id { get; set; }
        public string PersonelAdi { get; set; }
        public string PersonelSoyadi { get; set; }
        public int DepartmanID { get; set; }
        public string DepartmanAdi { get; set; }
        public string Telefon { get; set; }


        public string AdSoyad => PersonelAdi + " " + PersonelSoyadi;

        public override string ToString()
        {
            return AdSoyad;
        }

        public SqlParameter[] GetDeleteParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@personelID", this.Id)
            };
        }
        public SqlParameter[] GetInsertParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@personelAdi", this.PersonelAdi), 
                new SqlParameter("@personelSoyadi", this.PersonelSoyadi),
                new SqlParameter("@departmanID", this.DepartmanID),
                new SqlParameter("@departmanAdi", this.DepartmanAdi),
                new SqlParameter("@telefon", this.Telefon)
            };
        }

        public SqlParameter[] GetUpdateParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@personelID", this.Id), 
                new SqlParameter("@personelAdi", this.PersonelAdi),
                new SqlParameter("@personelSoyadi", this.PersonelSoyadi),
                new SqlParameter("@departmanID", this.DepartmanID), 
                new SqlParameter("@departmanAdi", this.DepartmanAdi), 
                new SqlParameter("@telefon", this.Telefon)
            };
        }

        public void Read(SqlDataReader reader)
        {
            this.Id = Convert.ToInt32(reader["personelID"]);
            this.PersonelAdi = reader["personelAdi"].ToString();
            this.PersonelSoyadi = reader["personelSoyadi"].ToString();
            this.DepartmanID = Convert.ToInt32(reader["departmanID"]);
            this.DepartmanAdi = reader["departmanAdi"].ToString();
            this.Telefon = reader["telefon"].ToString();
        }



    }
}
