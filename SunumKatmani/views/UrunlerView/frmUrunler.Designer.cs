namespace SunumKatmani.views
{
    partial class frmUrunler
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.UrunlerListBox = new System.Windows.Forms.ListBox();
            this.lblUrunler = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // UrunlerListBox
            // 
            this.UrunlerListBox.FormattingEnabled = true;
            this.UrunlerListBox.ItemHeight = 16;
            this.UrunlerListBox.Location = new System.Drawing.Point(12, 52);
            this.UrunlerListBox.Name = "UrunlerListBox";
            this.UrunlerListBox.Size = new System.Drawing.Size(274, 420);
            this.UrunlerListBox.TabIndex = 0;
            this.UrunlerListBox.SelectedIndexChanged += new System.EventHandler(this.UrunlerListBox_SelectedIndexChanged);
            // 
            // lblUrunler
            // 
            this.lblUrunler.AutoSize = true;
            this.lblUrunler.Location = new System.Drawing.Point(111, 33);
            this.lblUrunler.Name = "lblUrunler";
            this.lblUrunler.Size = new System.Drawing.Size(50, 16);
            this.lblUrunler.TabIndex = 1;
            this.lblUrunler.Text = "Ürünler";
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(292, 52);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(107, 39);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "Yeni Ürün Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(292, 97);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(107, 37);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Ürünü Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(292, 140);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(107, 37);
            this.btnGuncelle.TabIndex = 2;
            this.btnGuncelle.Text = "Ürünü Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // frmUrunler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1104, 493);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.lblUrunler);
            this.Controls.Add(this.UrunlerListBox);
            this.Name = "frmUrunler";
            this.Text = "frmUrunler";
            this.Load += new System.EventHandler(this.frmUrunler_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox UrunlerListBox;
        private System.Windows.Forms.Label lblUrunler;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
    }
}