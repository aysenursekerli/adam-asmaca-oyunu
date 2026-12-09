namespace görsel.projee
{
    partial class Form1
    {
        private System.Windows.Forms.Label lblKelime;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblSkor;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.TextBox txtHarf;
        private System.Windows.Forms.Button btnTahmin;
        private System.Windows.Forms.Label lblHak;
        private System.Windows.Forms.Label lblYanlisHarfler;
        private System.Windows.Forms.Panel pnlCizim;
        private System.Windows.Forms.Button btnYeniOyun;
        private System.Windows.Forms.Timer oyunTimer;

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
            this.components = new System.ComponentModel.Container();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKategori = new System.Windows.Forms.Label();
            this.lblSkor = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblKelime = new System.Windows.Forms.Label();
            this.txtHarf = new System.Windows.Forms.TextBox();
            this.btnTahmin = new System.Windows.Forms.Button();
            this.lblHak = new System.Windows.Forms.Label();
            this.lblYanlisHarfler = new System.Windows.Forms.Label();
            this.pnlCizim = new System.Windows.Forms.Panel();
            this.btnYeniOyun = new System.Windows.Forms.Button();
            this.oyunTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlCizim.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblBaslik.Location = new System.Drawing.Point(35, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(825, 52);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "ADAM ASMACA";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSkor
            // 
            this.lblSkor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(36)))), ((int)(((byte)(54)))));
            this.lblSkor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSkor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(191)))), ((int)(((byte)(36)))));
            this.lblSkor.Location = new System.Drawing.Point(650, 28);
            this.lblSkor.Name = "lblSkor";
            this.lblSkor.Size = new System.Drawing.Size(210, 32);
            this.lblSkor.TabIndex = 1;
            this.lblSkor.Text = "Toplam Puan: 0";
            this.lblSkor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSure
            // 
            this.lblSure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(36)))), ((int)(((byte)(54)))));
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblSure.Location = new System.Drawing.Point(325, 250);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(200, 30);
            this.lblSure.TabIndex = 2;
            this.lblSure.Text = "Kalan Süre: 60 sn";
            this.lblSure.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKategori
            // 
            this.lblKategori.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKategori.ForeColor = System.Drawing.Color.White;
            this.lblKategori.Location = new System.Drawing.Point(155, 66);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(250, 24);
            this.lblKategori.TabIndex = 1;
            this.lblKategori.Text = "Kategori: -";
            this.lblKategori.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKelime
            // 
            this.lblKelime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(36)))), ((int)(((byte)(54)))));
            this.lblKelime.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKelime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.lblKelime.Location = new System.Drawing.Point(35, 90);
            this.lblKelime.Name = "lblKelime";
            this.lblKelime.Size = new System.Drawing.Size(490, 60);
            this.lblKelime.TabIndex = 0;
            this.lblKelime.Text = "_ _ _ _";
            this.lblKelime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtHarf
            // 
            this.txtHarf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(36)))), ((int)(((byte)(54)))));
            this.txtHarf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHarf.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtHarf.ForeColor = System.Drawing.Color.White;
            this.txtHarf.Location = new System.Drawing.Point(115, 185);
            this.txtHarf.MaxLength = 1;
            this.txtHarf.Name = "txtHarf";
            this.txtHarf.Size = new System.Drawing.Size(55, 39);
            this.txtHarf.TabIndex = 1;
            this.txtHarf.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHarf.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtHarf_KeyDown);
            // 
            // btnTahmin
            // 
            this.btnTahmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnTahmin.FlatAppearance.BorderSize = 0;
            this.btnTahmin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnTahmin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnTahmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTahmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTahmin.ForeColor = System.Drawing.Color.White;
            this.btnTahmin.Location = new System.Drawing.Point(185, 185);
            this.btnTahmin.Name = "btnTahmin";
            this.btnTahmin.Size = new System.Drawing.Size(120, 39);
            this.btnTahmin.TabIndex = 2;
            this.btnTahmin.Text = "Tahmin Et";
            this.btnTahmin.UseVisualStyleBackColor = true;
            this.btnTahmin.Click += new System.EventHandler(this.btnTahmin_Click);
            // 
            // lblHak
            // 
            this.lblHak.AutoSize = true;
            this.lblHak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(191)))), ((int)(((byte)(36)))));
            this.lblHak.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHak.Location = new System.Drawing.Point(110, 255);
            this.lblHak.Name = "lblHak";
            this.lblHak.Size = new System.Drawing.Size(120, 20);
            this.lblHak.TabIndex = 3;
            this.lblHak.Text = "Kalan hak: 6";
            // 
            // lblYanlisHarfler
            // 
            this.lblYanlisHarfler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblYanlisHarfler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYanlisHarfler.Location = new System.Drawing.Point(110, 290);
            this.lblYanlisHarfler.Name = "lblYanlisHarfler";
            this.lblYanlisHarfler.Size = new System.Drawing.Size(485, 55);
            this.lblYanlisHarfler.TabIndex = 4;
            this.lblYanlisHarfler.Text = "Yanlış harfler: -";
            // 
            // pnlCizim
            // 
            this.pnlCizim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(36)))), ((int)(((byte)(54)))));
            this.pnlCizim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCizim.Controls.Add(this.btnYeniOyun);
            this.pnlCizim.Location = new System.Drawing.Point(560, 90);
            this.pnlCizim.Name = "pnlCizim";
            this.pnlCizim.Size = new System.Drawing.Size(300, 450);
            this.pnlCizim.TabIndex = 5;
            this.pnlCizim.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCizim_Paint);
            // 
            // btnYeniOyun
            // 
            this.btnYeniOyun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnYeniOyun.FlatAppearance.BorderSize = 0;
            this.btnYeniOyun.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnYeniOyun.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(205)))), ((int)(((byte)(149)))));
            this.btnYeniOyun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniOyun.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeniOyun.ForeColor = System.Drawing.Color.White;
            this.btnYeniOyun.Location = new System.Drawing.Point(78, 390);
            this.btnYeniOyun.Name = "btnYeniOyun";
            this.btnYeniOyun.Size = new System.Drawing.Size(140, 38);
            this.btnYeniOyun.TabIndex = 0;
            this.btnYeniOyun.Text = "Yeni Oyun";
            this.btnYeniOyun.UseVisualStyleBackColor = true;
            this.btnYeniOyun.Click += new System.EventHandler(this.btnYeniOyun_Click);
            // 
            // oyunTimer
            // 
            this.oyunTimer.Interval = 1000;
            this.oyunTimer.Tick += new System.EventHandler(this.oyunTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblSkor);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.pnlCizim);
            this.Controls.Add(this.lblYanlisHarfler);
            this.Controls.Add(this.lblHak);
            this.Controls.Add(this.btnTahmin);
            this.Controls.Add(this.txtHarf);
            this.Controls.Add(this.lblKelime);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Adam Asmaca";
            this.pnlCizim.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

