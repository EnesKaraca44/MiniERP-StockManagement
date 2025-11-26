namespace MiniERP_Odev
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgwKategoriler = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbxKategoriAd = new System.Windows.Forms.TextBox();
            this.tbxAciklama = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnUrunEkle = new System.Windows.Forms.Button();
            this.tbxUrunAd = new System.Windows.Forms.TextBox();
            this.tbxFiyat = new System.Windows.Forms.TextBox();
            this.tbxStok = new System.Windows.Forms.TextBox();
            this.cbxKategoriler = new System.Windows.Forms.ComboBox();
            this.cbxUrunTuru = new System.Windows.Forms.ComboBox();
            this.dgwUrunler = new System.Windows.Forms.DataGridView();
            this.btnUrunSil = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnTumu = new System.Windows.Forms.Button();
            this.btnPahali = new System.Windows.Forms.Button();
            this.btnStokKritik = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.tbxAra = new System.Windows.Forms.TextBox();
            this.btnExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgwKategoriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwUrunler)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgwKategoriler
            // 
            this.dgwKategoriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwKategoriler.BackgroundColor = System.Drawing.Color.White;
            this.dgwKategoriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwKategoriler.Location = new System.Drawing.Point(24, 24);
            this.dgwKategoriler.Name = "dgwKategoriler";
            this.dgwKategoriler.RowHeadersWidth = 51;
            this.dgwKategoriler.RowTemplate.Height = 24;
            this.dgwKategoriler.Size = new System.Drawing.Size(392, 180);
            this.dgwKategoriler.TabIndex = 0;
            this.dgwKategoriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgwKategoriler_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(446, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kategori Adı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(446, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Açıklama";
            // 
            // tbxKategoriAd
            // 
            this.tbxKategoriAd.BackColor = System.Drawing.Color.White;
            this.tbxKategoriAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxKategoriAd.ForeColor = System.Drawing.Color.Black;
            this.tbxKategoriAd.Location = new System.Drawing.Point(548, 24);
            this.tbxKategoriAd.Name = "tbxKategoriAd";
            this.tbxKategoriAd.Size = new System.Drawing.Size(100, 22);
            this.tbxKategoriAd.TabIndex = 3;
            // 
            // tbxAciklama
            // 
            this.tbxAciklama.BackColor = System.Drawing.Color.White;
            this.tbxAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxAciklama.ForeColor = System.Drawing.Color.Black;
            this.tbxAciklama.Location = new System.Drawing.Point(548, 69);
            this.tbxAciklama.Name = "tbxAciklama";
            this.tbxAciklama.Size = new System.Drawing.Size(100, 22);
            this.tbxAciklama.TabIndex = 4;
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnEkle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(449, 115);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(90, 30);
            this.btnEkle.TabIndex = 5;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnGuncelle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(553, 115);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(90, 30);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnSil.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(501, 156);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(140, 32);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "Kategori Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(1040, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Ürün Adı";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(1040, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 20);
            this.label4.TabIndex = 9;
            this.label4.Text = "Fiyat";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(1042, 116);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Stok";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(1040, 158);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 20);
            this.label6.TabIndex = 11;
            this.label6.Text = "Kategori";
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnUrunEkle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnUrunEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunEkle.ForeColor = System.Drawing.Color.White;
            this.btnUrunEkle.Location = new System.Drawing.Point(1184, 240);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(140, 78);
            this.btnUrunEkle.TabIndex = 12;
            this.btnUrunEkle.Text = "Ürün Ekle";
            this.btnUrunEkle.UseVisualStyleBackColor = true;
            this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);
            // 
            // tbxUrunAd
            // 
            this.tbxUrunAd.BackColor = System.Drawing.Color.White;
            this.tbxUrunAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxUrunAd.ForeColor = System.Drawing.Color.Black;
            this.tbxUrunAd.Location = new System.Drawing.Point(1127, 29);
            this.tbxUrunAd.Name = "tbxUrunAd";
            this.tbxUrunAd.Size = new System.Drawing.Size(100, 22);
            this.tbxUrunAd.TabIndex = 13;
            // 
            // tbxFiyat
            // 
            this.tbxFiyat.BackColor = System.Drawing.Color.White;
            this.tbxFiyat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxFiyat.ForeColor = System.Drawing.Color.Black;
            this.tbxFiyat.Location = new System.Drawing.Point(1127, 71);
            this.tbxFiyat.Name = "tbxFiyat";
            this.tbxFiyat.Size = new System.Drawing.Size(100, 22);
            this.tbxFiyat.TabIndex = 14;
            // 
            // tbxStok
            // 
            this.tbxStok.BackColor = System.Drawing.Color.White;
            this.tbxStok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxStok.ForeColor = System.Drawing.Color.Black;
            this.tbxStok.Location = new System.Drawing.Point(1127, 113);
            this.tbxStok.Name = "tbxStok";
            this.tbxStok.Size = new System.Drawing.Size(100, 22);
            this.tbxStok.TabIndex = 15;
            // 
            // cbxKategoriler
            // 
            this.cbxKategoriler.BackColor = System.Drawing.Color.White;
            this.cbxKategoriler.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxKategoriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxKategoriler.ForeColor = System.Drawing.Color.Black;
            this.cbxKategoriler.FormattingEnabled = true;
            this.cbxKategoriler.Location = new System.Drawing.Point(1127, 155);
            this.cbxKategoriler.Name = "cbxKategoriler";
            this.cbxKategoriler.Size = new System.Drawing.Size(121, 24);
            this.cbxKategoriler.TabIndex = 16;
            // 
            // cbxUrunTuru
            // 
            this.cbxUrunTuru.BackColor = System.Drawing.Color.White;
            this.cbxUrunTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxUrunTuru.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxUrunTuru.ForeColor = System.Drawing.Color.Black;
            this.cbxUrunTuru.FormattingEnabled = true;
            this.cbxUrunTuru.Items.AddRange(new object[] {
            "Elektronik",
            "Giyim"});
            this.cbxUrunTuru.Location = new System.Drawing.Point(1127, 197);
            this.cbxUrunTuru.Name = "cbxUrunTuru";
            this.cbxUrunTuru.Size = new System.Drawing.Size(121, 24);
            this.cbxUrunTuru.TabIndex = 17;
            // 
            // dgwUrunler
            // 
            this.dgwUrunler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwUrunler.BackgroundColor = System.Drawing.Color.White;
            this.dgwUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwUrunler.Location = new System.Drawing.Point(705, 24);
            this.dgwUrunler.Name = "dgwUrunler";
            this.dgwUrunler.RowHeadersWidth = 51;
            this.dgwUrunler.RowTemplate.Height = 24;
            this.dgwUrunler.Size = new System.Drawing.Size(310, 215);
            this.dgwUrunler.TabIndex = 18;
            this.dgwUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgwUrunler_CellClick);
            // 
            // btnUrunSil
            // 
            this.btnUrunSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnUrunSil.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.btnUrunSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunSil.ForeColor = System.Drawing.Color.White;
            this.btnUrunSil.Location = new System.Drawing.Point(999, 247);
            this.btnUrunSil.Name = "btnUrunSil";
            this.btnUrunSil.Size = new System.Drawing.Size(140, 46);
            this.btnUrunSil.TabIndex = 19;
            this.btnUrunSil.Text = "Ürün sil";
            this.btnUrunSil.UseVisualStyleBackColor = true;
            this.btnUrunSil.Click += new System.EventHandler(this.btnUrunSil_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnExcel);
            this.groupBox1.Controls.Add(this.btnTumu);
            this.groupBox1.Controls.Add(this.btnPahali);
            this.groupBox1.Controls.Add(this.btnStokKritik);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Location = new System.Drawing.Point(24, 230);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(586, 334);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Raporlar";
            // 
            // btnTumu
            // 
            this.btnTumu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.btnTumu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnTumu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTumu.ForeColor = System.Drawing.Color.White;
            this.btnTumu.Location = new System.Drawing.Point(376, 38);
            this.btnTumu.Name = "btnTumu";
            this.btnTumu.Size = new System.Drawing.Size(160, 53);
            this.btnTumu.TabIndex = 2;
            this.btnTumu.Text = "Tümünü Göster";
            this.btnTumu.UseVisualStyleBackColor = true;
            this.btnTumu.Click += new System.EventHandler(this.btnTumu_Click);
            // 
            // btnPahali
            // 
            this.btnPahali.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnPahali.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.btnPahali.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPahali.ForeColor = System.Drawing.Color.White;
            this.btnPahali.Location = new System.Drawing.Point(180, 38);
            this.btnPahali.Name = "btnPahali";
            this.btnPahali.Size = new System.Drawing.Size(160, 48);
            this.btnPahali.TabIndex = 1;
            this.btnPahali.Text = "Pahalıdan Ucuza Sırala";
            this.btnPahali.UseVisualStyleBackColor = true;
            this.btnPahali.Click += new System.EventHandler(this.btnPahali_Click);
            // 
            // btnStokKritik
            // 
            this.btnStokKritik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(155)))), ((int)(((byte)(229)))));
            this.btnStokKritik.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(119)))), ((int)(((byte)(189)))));
            this.btnStokKritik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokKritik.ForeColor = System.Drawing.Color.White;
            this.btnStokKritik.Location = new System.Drawing.Point(29, 38);
            this.btnStokKritik.Name = "btnStokKritik";
            this.btnStokKritik.Size = new System.Drawing.Size(130, 43);
            this.btnStokKritik.TabIndex = 0;
            this.btnStokKritik.Text = "\"Stok Kritik (< 20)";
            this.btnStokKritik.UseVisualStyleBackColor = true;
            this.btnStokKritik.Click += new System.EventHandler(this.btnStokKritik_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(1031, 325);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 20);
            this.label7.TabIndex = 21;
            this.label7.Text = "Ürün Ara";
            // 
            // tbxAra
            // 
            this.tbxAra.BackColor = System.Drawing.Color.White;
            this.tbxAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxAra.ForeColor = System.Drawing.Color.Black;
            this.tbxAra.Location = new System.Drawing.Point(1127, 322);
            this.tbxAra.Name = "tbxAra";
            this.tbxAra.Size = new System.Drawing.Size(100, 22);
            this.tbxAra.TabIndex = 22;
            this.tbxAra.TextChanged += new System.EventHandler(this.tbxAra_TextChanged);
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(156, 169);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(98, 51);
            this.btnExcel.TabIndex = 3;
            this.btnExcel.Text = "Excele aktar";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1330, 563);
            this.Controls.Add(this.tbxAra);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnUrunSil);
            this.Controls.Add(this.dgwUrunler);
            this.Controls.Add(this.cbxUrunTuru);
            this.Controls.Add(this.cbxKategoriler);
            this.Controls.Add(this.tbxStok);
            this.Controls.Add(this.tbxFiyat);
            this.Controls.Add(this.tbxUrunAd);
            this.Controls.Add(this.btnUrunEkle);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.tbxAciklama);
            this.Controls.Add(this.tbxKategoriAd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgwKategoriler);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwKategoriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwUrunler)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgwKategoriler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbxKategoriAd;
        private System.Windows.Forms.TextBox tbxAciklama;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnUrunEkle;
        private System.Windows.Forms.TextBox tbxUrunAd;
        private System.Windows.Forms.TextBox tbxFiyat;
        private System.Windows.Forms.TextBox tbxStok;
        private System.Windows.Forms.ComboBox cbxKategoriler;
        private System.Windows.Forms.ComboBox cbxUrunTuru;
        private System.Windows.Forms.DataGridView dgwUrunler;
        private System.Windows.Forms.Button btnUrunSil;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnTumu;
        private System.Windows.Forms.Button btnPahali;
        private System.Windows.Forms.Button btnStokKritik;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbxAra;
        private System.Windows.Forms.Button btnExcel;
    }
}

