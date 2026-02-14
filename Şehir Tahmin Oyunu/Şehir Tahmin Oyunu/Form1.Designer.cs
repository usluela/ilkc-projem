namespace Şehir_Tahmin_Oyunu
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
            this.GrpOyunAlani = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.LblKalanHak = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LblGirilenHarfler = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.BtnTahminEt = new System.Windows.Forms.Button();
            this.TxtKelime = new System.Windows.Forms.TextBox();
            this.BtnHarfGir = new System.Windows.Forms.Button();
            this.TxtHarf = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // GrpOyunAlani
            // 
            this.GrpOyunAlani.Location = new System.Drawing.Point(121, 45);
            this.GrpOyunAlani.Name = "GrpOyunAlani";
            this.GrpOyunAlani.Size = new System.Drawing.Size(584, 169);
            this.GrpOyunAlani.TabIndex = 0;
            this.GrpOyunAlani.TabStop = false;
            this.GrpOyunAlani.Text = "Soru Alanı";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.LblKalanHak);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.LblGirilenHarfler);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.BtnTahminEt);
            this.groupBox1.Controls.Add(this.TxtKelime);
            this.groupBox1.Controls.Add(this.BtnHarfGir);
            this.groupBox1.Controls.Add(this.TxtHarf);
            this.groupBox1.Location = new System.Drawing.Point(121, 220);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(584, 179);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cevap Alanı";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(139, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 16);
            this.label3.TabIndex = 8;
            // 
            // LblKalanHak
            // 
            this.LblKalanHak.AutoSize = true;
            this.LblKalanHak.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblKalanHak.Location = new System.Drawing.Point(114, 128);
            this.LblKalanHak.Name = "LblKalanHak";
            this.LblKalanHak.Size = new System.Drawing.Size(18, 20);
            this.LblKalanHak.TabIndex = 7;
            this.LblKalanHak.Text = "5";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(21, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Kalan Hak:";
            // 
            // LblGirilenHarfler
            // 
            this.LblGirilenHarfler.AutoSize = true;
            this.LblGirilenHarfler.Location = new System.Drawing.Point(148, 86);
            this.LblGirilenHarfler.Name = "LblGirilenHarfler";
            this.LblGirilenHarfler.Size = new System.Drawing.Size(0, 16);
            this.LblGirilenHarfler.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(21, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Girilen Harfler";
            // 
            // BtnTahminEt
            // 
            this.BtnTahminEt.Location = new System.Drawing.Point(429, 35);
            this.BtnTahminEt.Name = "BtnTahminEt";
            this.BtnTahminEt.Size = new System.Drawing.Size(108, 23);
            this.BtnTahminEt.TabIndex = 3;
            this.BtnTahminEt.Text = "Tahmin Et";
            this.BtnTahminEt.UseVisualStyleBackColor = true;
            this.BtnTahminEt.Click += new System.EventHandler(this.BtnTahminEt_Click);
            // 
            // TxtKelime
            // 
            this.TxtKelime.Location = new System.Drawing.Point(296, 36);
            this.TxtKelime.Name = "TxtKelime";
            this.TxtKelime.Size = new System.Drawing.Size(100, 22);
            this.TxtKelime.TabIndex = 2;
            // 
            // BtnHarfGir
            // 
            this.BtnHarfGir.Location = new System.Drawing.Point(142, 35);
            this.BtnHarfGir.Name = "BtnHarfGir";
            this.BtnHarfGir.Size = new System.Drawing.Size(122, 23);
            this.BtnHarfGir.TabIndex = 1;
            this.BtnHarfGir.Text = "Harf Gir";
            this.BtnHarfGir.UseVisualStyleBackColor = true;
            this.BtnHarfGir.Click += new System.EventHandler(this.BtnHarfGir_Click);
            // 
            // TxtHarf
            // 
            this.TxtHarf.Location = new System.Drawing.Point(20, 35);
            this.TxtHarf.Name = "TxtHarf";
            this.TxtHarf.Size = new System.Drawing.Size(100, 22);
            this.TxtHarf.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(121, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(584, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Yeni Oyun Başlat";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.GrpOyunAlani);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GrpOyunAlani;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BtnHarfGir;
        private System.Windows.Forms.TextBox TxtHarf;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnTahminEt;
        private System.Windows.Forms.TextBox TxtKelime;
        private System.Windows.Forms.Label LblKalanHak;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LblGirilenHarfler;
        private System.Windows.Forms.Label label3;
    }
}

