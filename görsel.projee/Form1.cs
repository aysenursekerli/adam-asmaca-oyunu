using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace görsel.projee
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, List<string>> kategoriKelimeleri = new Dictionary<string, List<string>>
        {
            { "Şehirler", new List<string> { "İSTANBUL", "ANKARA", "İZMİR", "BURSA", "ANTALYA" } },
            { "Hayvanlar", new List<string> { "KEDİ", "KÖPEK", "TAVŞAN", "ZÜRAFA", "KAPLUMBAĞA" } },
            { "Meyveler", new List<string> { "ELMA", "ARMUT", "ÇİLEK", "KİRAZ", "KARPUZ" } },
            { "Teknoloji", new List<string> { "BİLGİSAYAR", "TELEFON", "YAZILIM", "İNTERNET", "KLAVYE" } },
            { "Meslekler", new List<string> { "ÖĞRETMEN", "MÜHENDİS", "DOKTOR", "AŞÇI", "GAZETECİ" } },
            { "Doğa", new List<string> { "ORMAN", "DAĞ", "DENİZ", "GÖKKUŞAĞI", "ŞELALE" } }
        };

        private readonly Random rastgele = new Random();
        private readonly HashSet<char> bilinenHarfler = new HashSet<char>();
        private readonly HashSet<char> yanlisHarfler = new HashSet<char>();
        private string secilenKategori;
        private string secilenKelime;
        private int kalanHak;
        private int toplamSkor;
        private int kalanSure;
        private bool oyunBitti;

        public Form1()
        {
            InitializeComponent();
            btnTahmin.MouseEnter += btnTahmin_MouseEnter;
            btnTahmin.MouseLeave += btnTahmin_MouseLeave;
            btnYeniOyun.MouseEnter += btnYeniOyun_MouseEnter;
            btnYeniOyun.MouseLeave += btnYeniOyun_MouseLeave;
            YeniOyunBaslat();
        }

        private void btnTahmin_MouseEnter(object sender, EventArgs e)
        {
            btnTahmin.BackColor = Color.FromArgb(59, 130, 246);
        }

        private void btnTahmin_MouseLeave(object sender, EventArgs e)
        {
            btnTahmin.BackColor = Color.FromArgb(37, 99, 235);
        }

        private void btnYeniOyun_MouseEnter(object sender, EventArgs e)
        {
            btnYeniOyun.BackColor = Color.FromArgb(45, 205, 149);
        }

        private void btnYeniOyun_MouseLeave(object sender, EventArgs e)
        {
            btnYeniOyun.BackColor = Color.FromArgb(16, 185, 129);
        }

        private void YeniOyunBaslat()
        {
            toplamSkor = 0;
            lblSkor.Text = "Toplam Puan: 0";
            YeniTurBaslat(true);
        }

        private void YeniTurBaslat(bool sureyiSifirla)
        {
            var kategoriler = new List<string>(kategoriKelimeleri.Keys);
            secilenKategori = kategoriler[rastgele.Next(kategoriler.Count)];
            var kelimeler = kategoriKelimeleri[secilenKategori];
            secilenKelime = kelimeler[rastgele.Next(kelimeler.Count)];
            if (sureyiSifirla)
            {
                kalanSure = 60;
            }

            lblKategori.Text = "Kategori: " + secilenKategori;
            lblSure.Text = "Kalan Süre: " + kalanSure + " sn";
            kalanHak = 6;
            oyunBitti = false;
            bilinenHarfler.Clear();
            yanlisHarfler.Clear();
            txtHarf.Clear();
            txtHarf.Enabled = true;
            btnTahmin.Enabled = true;
            lblHak.Text = "Kalan hak: " + kalanHak;
            lblYanlisHarfler.Text = "Yanlış harfler: -";
            KelimeyiGoster();
            pnlCizim.Invalidate();
            txtHarf.Focus();
            oyunTimer.Start();
        }

        private void KelimeyiGoster()
        {
            var gorunenHarfler = new List<string>();

            foreach (char harf in secilenKelime)
            {
                gorunenHarfler.Add(bilinenHarfler.Contains(harf) ? harf.ToString() : "_");
            }

            lblKelime.Text = string.Join(" ", gorunenHarfler);
        }

        private void TahminYap()
        {
            if (oyunBitti)
            {
                return;
            }

            string giris = txtHarf.Text.Trim();
            if (giris.Length != 1 || !char.IsLetter(giris[0]))
            {
                MessageBox.Show("Lütfen tek bir harf girin.", "Geçersiz giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHarf.SelectAll();
                txtHarf.Focus();
                return;
            }

            char harf = char.ToUpper(giris[0], new CultureInfo("tr-TR"));
            if (bilinenHarfler.Contains(harf) || yanlisHarfler.Contains(harf))
            {
                MessageBox.Show("Bu harfi daha önce denediniz.", "Tekrar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHarf.SelectAll();
                txtHarf.Focus();
                return;
            }

            if (secilenKelime.IndexOf(harf) >= 0)
            {
                bilinenHarfler.Add(harf);
                KelimeyiGoster();

                if (TumHarflerBilindi())
                {
                    OyunuBitir("Tebrikler! " + (kalanHak * 100) + " puanla kazandınız!", true, true);
                    return;
                }
            }
            else
            {
                yanlisHarfler.Add(harf);
                kalanHak--;
                lblHak.Text = "Kalan hak: " + kalanHak;
                lblYanlisHarfler.Text = "Yanlış harfler: " + string.Join(", ", yanlisHarfler);
                pnlCizim.Invalidate();

                if (kalanHak == 0)
                {
                    OyunuBitir("Bilemediniz! Kelime: " + secilenKelime, false, true);
                    return;
                }
            }

            txtHarf.Clear();
            txtHarf.Focus();
        }

        private bool TumHarflerBilindi()
        {
            foreach (char harf in secilenKelime)
            {
                if (!bilinenHarfler.Contains(harf))
                {
                    return false;
                }
            }

            return true;
        }

        private void OyunuBitir(string mesaj, bool kazandi, bool sonrakiTuraDevamEt)
        {
            oyunBitti = true;
            oyunTimer.Stop();
            txtHarf.Enabled = false;
            btnTahmin.Enabled = false;

            int kazanilanPuan = kazandi ? kalanHak * 100 : 0;
            toplamSkor += kazanilanPuan;
            lblSkor.Text = "Toplam Puan: " + toplamSkor;

            MessageBox.Show(mesaj, "Adam Asmaca", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (sonrakiTuraDevamEt && kalanSure > 0)
            {
                YeniTurBaslat(false);
            }
        }

        private void btnTahmin_Click(object sender, EventArgs e)
        {
            TahminYap();
        }

        private void txtHarf_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TahminYap();
            }
        }

        private void btnYeniOyun_Click(object sender, EventArgs e)
        {
            YeniOyunBaslat();
        }

        private void oyunTimer_Tick(object sender, EventArgs e)
        {
            if (kalanSure > 0)
            {
                kalanSure--;
                lblSure.Text = "Kalan Süre: " + kalanSure + " sn";
            }

            if (kalanSure == 0)
            {
                SureDoldu();
            }
        }

        private void SureDoldu()
        {
            oyunTimer.Stop();
            oyunBitti = true;
            txtHarf.Enabled = false;
            btnTahmin.Enabled = false;
            MessageBox.Show("Süre Doldu! Toplam Puanınız: " + toplamSkor, "Adam Asmaca", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pnlCizim_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var darağaciKalemi = new Pen(Color.FromArgb(180, 130, 75), 7))
            using (var figürKalemi = new Pen(Color.FromArgb(248, 113, 113), 5))
            using (var ipKalemi = new Pen(Color.FromArgb(203, 213, 225), 4))
            {
                darağaciKalemi.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                darağaciKalemi.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                figürKalemi.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                figürKalemi.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                ipKalemi.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                ipKalemi.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                if (yanlisHarfler.Count >= 1)
                {
                    e.Graphics.DrawLine(darağaciKalemi, 45, 355, 245, 355);
                    e.Graphics.DrawLine(darağaciKalemi, 85, 355, 85, 55);
                    e.Graphics.DrawLine(darağaciKalemi, 85, 55, 205, 55);
                    e.Graphics.DrawLine(ipKalemi, 205, 55, 205, 90);
                }
                if (yanlisHarfler.Count >= 2)
                {
                    e.Graphics.DrawEllipse(figürKalemi, 180, 90, 50, 50);
                }
                if (yanlisHarfler.Count >= 3)
                {
                    e.Graphics.DrawLine(figürKalemi, 205, 140, 205, 245);
                }
                if (yanlisHarfler.Count >= 4)
                {
                    e.Graphics.DrawLine(figürKalemi, 205, 165, 160, 215);
                    e.Graphics.DrawLine(figürKalemi, 205, 165, 250, 215);
                }
                if (yanlisHarfler.Count >= 5)
                {
                    e.Graphics.DrawLine(figürKalemi, 205, 245, 165, 315);
                    e.Graphics.DrawLine(figürKalemi, 205, 245, 245, 315);
                }
            }
        }
    }
}
