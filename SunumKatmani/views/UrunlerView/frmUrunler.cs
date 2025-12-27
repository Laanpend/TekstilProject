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
using VarlikKatmani;
using VeriTabaniKatmani;
using VeriTabaniKatmani.DbAcces;

namespace SunumKatmani.views
{
    public partial class frmUrunler : Form
    {
        UnitOfWork uow;
        DatabaseContext db;
        public frmUrunler()
        {
            InitializeComponent();
            db = new DatabaseContext();
            uow = new UnitOfWork();
        }

        void UrunleriGetir()
        {
            SqlCommand cmd = db.CreateCommand("sp_Urunler_List");
            var urunler = db.ToList<Urunler>(cmd);

            UrunlerListBox.DisplayMember = "UrunAdi";
            UrunlerListBox.DataSource = urunler;
        }

        //void UrunBilgileri()
        //{
        //    SqlCommand cmd = db.CreateCommand("sp_Urunler_List");
        //    var urunler = db.ToList<Urunler>(cmd);

        //    UrunBilgilerListBox.ValueMember = "UrunID";
        //    UrunBilgilerListBox.ValueMember = "UrunFiyati";
        //    UrunBilgilerListBox.DisplayMember = "KategoriAdi";
        //    UrunBilgilerListBox.DisplayMember = "Beden";
        //    UrunBilgilerListBox.DataSource = urunler;
        //}

        private void frmUrunler_Load(object sender, EventArgs e)
        {
            UrunleriGetir();
            //UrunBilgileri();
        }

        private void UrunlerListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //UrunleriGetir();
            uow.UrunlerRepository.ToList();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            
        }
    }
}
