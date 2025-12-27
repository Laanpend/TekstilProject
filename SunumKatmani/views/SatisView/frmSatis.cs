using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VarlikKatmani;
using VeriTabaniKatmani.DbAcces;

namespace SunumKatmani.views.SatisView
{
    public partial class frmSatis : Form
    {
        DatabaseContext db;

        public frmSatis()
        {
            InitializeComponent();
            db = new DatabaseContext();
        }

        void UrunleriGetir()
        {
            SqlCommand cmd = db.CreateCommand("sp_Urunler_List");
            var urunler = db.ToList<Urunler>(cmd);

            lstUrun.DisplayMember = "UrunAdi";
            lstUrun.ValueMember = "Id";
            lstUrun.DataSource = urunler;
        }

        void PersonelGetir()
        {
            SqlCommand cmd = db.CreateCommand("sp_Personel_List");
            var personeller = db.ToList<Personel>(cmd);

            cmbPersonel.DisplayMember = "AdSoyad";
            cmbPersonel.ValueMember = "Id";
            cmbPersonel.DataSource = personeller;
        }

        private void frmSatis_Load(object sender, EventArgs e)
        {
            UrunleriGetir();
            PersonelGetir();

            cmbBeden.Enabled = false;
            nudAdet.Minimum = 1;
            lblStok.Text = "Stok: -";
        }

        private void lstUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstUrun.SelectedValue == null)
                return;

            cmbBeden.Enabled = true;

            SqlParameter[] prm =
            {
                new SqlParameter("@urunID", lstUrun.SelectedValue)
            };

            SqlCommand cmd = db.CreateCommand("sp_Urun_Beden_Stok", prm);
            var bedenler = db.ToList<UrunBedenStok>(cmd);

            cmbBeden.DisplayMember = "Beden";
            cmbBeden.ValueMember = "StokAdedi";
            cmbBeden.DataSource = bedenler;

            lblStok.Text = "Stok: -";
        }

        private void cmbBeden_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBeden.SelectedItem == null)
                return;

            var secilen = (UrunBedenStok)cmbBeden.SelectedItem;
            lblStok.Text = "Stok: " + secilen.StokAdedi;
        }

        private void btnSatisYap_Click(object sender, EventArgs e)
        {
            if (lstUrun.SelectedValue == null ||
        cmbBeden.SelectedItem == null ||
        cmbPersonel.SelectedValue == null)
            {
                MessageBox.Show("Tüm alanları doldurun");
                return;
            }

            SqlCommand cmd = db.CreateCommand("sp_Satis_Yap");

            cmd.Parameters.AddWithValue("@urunID", lstUrun.SelectedValue);
            cmd.Parameters.AddWithValue("@adet", nudAdet.Value);
            cmd.Parameters.AddWithValue("@tarih", DateTime.Now);

            SqlParameter sonucParam = new SqlParameter("@Sonuc", SqlDbType.Int);
            sonucParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(sonucParam);

            db.ExeucteNonQuery(cmd);

            int sonuc = Convert.ToInt32(sonucParam.Value);

            if (sonuc == 0)
            {
                MessageBox.Show("❌ Yetersiz stok!");
                return;
            }

            MessageBox.Show("✅ Satış başarılı");

            lstUrun_SelectedIndexChanged(null, null);
        }
    }
}
