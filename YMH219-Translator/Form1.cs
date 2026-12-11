using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi;

        public Form1()
        {
            InitializeComponent();
            _ceviriServisi = new CeviriServisi();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var diller = new List<DilSecenegi>
            {
                new DilSecenegi("Türkçe", "tr"),
                new DilSecenegi("İngilizce", "en"),
                new DilSecenegi("Almanca", "de"),
                new DilSecenegi("Fransızca", "fr"),
                new DilSecenegi("İspanyolca", "es"),
                new DilSecenegi("İtalyanca", "it"),
                new DilSecenegi("Rusça", "ru"),
                new DilSecenegi("Arapça", "ar"),
                new DilSecenegi("Japonca", "ja")
            };

            foreach (var dil in diller)
            {
                cmbKaynakDil.Items.Add(dil);
                cmbHedefDil.Items.Add(dil);
            }
            cmbKaynakDil.SelectedIndex = 0;
            cmbHedefDil.SelectedIndex = 1;
            lblDurum.Text = "Çeviri için hazır.";
            lblDurum.ForeColor = Color.DarkGreen;
        }

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            string girilenMetin = txtKaynakMetin.Text.Trim();
            if (string.IsNullOrEmpty(girilenMetin))
            {
                MessageBox.Show("Lütfen çevirmek istediğiniz metni giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKaynakMetin.Focus();
                return;
            }

            if (cmbKaynakDil.SelectedItem is not DilSecenegi kaynakDil || cmbHedefDil.SelectedItem is not DilSecenegi hedefDil)
                return;

            btnCevir.Enabled = false;
            lblDurum.Text = "Çevriliyor, lütfen bekleyin...";
            lblDurum.ForeColor = Color.DarkBlue;

            try
            {
                string cevrilenMetin = await _ceviriServisi.CevirAsync(girilenMetin, kaynakDil.DilKodu, hedefDil.DilKodu);
                txtCeviriSonuc.Text = cevrilenMetin;
                lstGecmis.Items.Insert(0, $"[{kaynakDil.DilKodu.ToUpper()} -> {hedefDil.DilKodu.ToUpper()}] {girilenMetin} = {cevrilenMetin}");
                lblDurum.Text = "Çeviri başarıyla tamamlandı.";
                lblDurum.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Bağlantı / Servis hatası!";
                lblDurum.ForeColor = Color.Red;
                MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }

        private void btnDegistir_Click(object sender, EventArgs e)
        {
            int geciciIndex = cmbKaynakDil.SelectedIndex;
            cmbKaynakDil.SelectedIndex = cmbHedefDil.SelectedIndex;
            cmbHedefDil.SelectedIndex = geciciIndex;

            if (!string.IsNullOrWhiteSpace(txtCeviriSonuc.Text))
            {
                string geciciMetin = txtKaynakMetin.Text;
                txtKaynakMetin.Text = txtCeviriSonuc.Text;
                txtCeviriSonuc.Text = geciciMetin;
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKaynakMetin.Clear();
            txtCeviriSonuc.Clear();
            lblDurum.Text = "Temizlendi.";
            lblDurum.ForeColor = Color.Black;
            txtKaynakMetin.Focus();
        }
    }
}
