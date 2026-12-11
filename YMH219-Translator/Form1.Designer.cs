namespace YMH219_Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbKaynakDil;
        private System.Windows.Forms.ComboBox cmbHedefDil;
        private System.Windows.Forms.Button btnDegistir;
        private System.Windows.Forms.TextBox txtKaynakMetin;
        private System.Windows.Forms.TextBox txtCeviriSonuc;
        private System.Windows.Forms.Button btnCevir;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.ListBox lstGecmis;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblGecmisBaslik;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbKaynakDil = new System.Windows.Forms.ComboBox();
            this.cmbHedefDil = new System.Windows.Forms.ComboBox();
            this.btnDegistir = new System.Windows.Forms.Button();
            this.txtKaynakMetin = new System.Windows.Forms.TextBox();
            this.txtCeviriSonuc = new System.Windows.Forms.TextBox();
            this.btnCevir = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lstGecmis = new System.Windows.Forms.ListBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblGecmisBaslik = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.cmbKaynakDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKaynakDil.Location = new System.Drawing.Point(20, 20);
            this.cmbKaynakDil.Size = new System.Drawing.Size(220, 28);

            this.btnDegistir.Location = new System.Drawing.Point(255, 19);
            this.btnDegistir.Size = new System.Drawing.Size(50, 30);
            this.btnDegistir.Text = "⇄";
            this.btnDegistir.Click += new System.EventHandler(this.btnDegistir_Click);

            this.cmbHedefDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHedefDil.Location = new System.Drawing.Point(320, 20);
            this.cmbHedefDil.Size = new System.Drawing.Size(220, 28);

            this.txtKaynakMetin.Location = new System.Drawing.Point(20, 60);
            this.txtKaynakMetin.Multiline = true;
            this.txtKaynakMetin.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKaynakMetin.Size = new System.Drawing.Size(250, 140);

            this.txtCeviriSonuc.Location = new System.Drawing.Point(290, 60);
            this.txtCeviriSonuc.Multiline = true;
            this.txtCeviriSonuc.ReadOnly = true;
            this.txtCeviriSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCeviriSonuc.Size = new System.Drawing.Size(250, 140);

            this.btnCevir.Location = new System.Drawing.Point(20, 215);
            this.btnCevir.Size = new System.Drawing.Size(120, 35);
            this.btnCevir.Text = "Çevir";
            this.btnCevir.Click += new System.EventHandler(this.btnCevir_Click);

            this.btnTemizle.Location = new System.Drawing.Point(150, 215);
            this.btnTemizle.Size = new System.Drawing.Size(120, 35);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(290, 224);
            this.lblDurum.Text = "Hazır";

            this.lblGecmisBaslik.AutoSize = true;
            this.lblGecmisBaslik.Location = new System.Drawing.Point(20, 265);
            this.lblGecmisBaslik.Text = "Çeviri Geçmişi:";

            this.lstGecmis.Location = new System.Drawing.Point(20, 288);
            this.lstGecmis.Size = new System.Drawing.Size(520, 110);

            this.ClientSize = new System.Drawing.Size(560, 420);
            this.Controls.Add(this.cmbKaynakDil);
            this.Controls.Add(this.btnDegistir);
            this.Controls.Add(this.cmbHedefDil);
            this.Controls.Add(this.txtKaynakMetin);
            this.Controls.Add(this.txtCeviriSonuc);
            this.Controls.Add(this.btnCevir);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblGecmisBaslik);
            this.Controls.Add(this.lstGecmis);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Çok Dilli Sözlük ve Çeviri Uygulaması - YMH219";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
