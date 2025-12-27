using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VeriTabaniKatmani.DbAcces;

namespace SunumKatmani.views.UrunlerView
{
    public partial class frmEkle : Form
    {
        DatabaseContext db = new DatabaseContext();
        public string UrunAdi { get; set; }
        public int Fiyat { get; set; }
        public int Stok { get; set; }
        public int KategoriID { get; set; }
        public string Beden { get; set; }
        public string Aciklama { get; set; }
                
        public frmEkle()
        {
            InitializeComponent();
        }

        private void frmEkle_Load(object sender, EventArgs e)
        {
            UrunAdTxtBox.Text = UrunAdi;
            FİyatTxtBox.Text = Fiyat.ToString();
            StokTxtBox.Text = Stok.ToString();
            var KategoriAd = db.ExecuteScalar("Select kategoriAdi from Kategoriler where kategoriID = @KategoriID");
            
        }

        private void btnTamam_Click(object sender, EventArgs e)
        {

        }
    }
}
