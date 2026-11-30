using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblAktifIslem;
        private GroupBox grpTts;
        private RichTextBox rtbTtsMetin;
        private Button btnBaslat;
        private Button btnDuraklatDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
        private ComboBox cmbSesler;
        private TrackBar trkHiz;
        private Label lblSes;
        private Label lblHiz;
        private GroupBox grpStt;
        private Button btnDinleBaslat;
        private Button btnDinleDurdur;
        private Button btnSttTemizle;
        private RichTextBox rtbSttSonuc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAktifIslem = new Label();
            this.grpTts = new GroupBox();
            this.lblSes = new Label();
            this.cmbSesler = new ComboBox();
            this.lblHiz = new Label();
            this.trkHiz = new TrackBar();
            this.rtbTtsMetin = new RichTextBox();
            this.btnBaslat = new Button();
            this.btnDuraklatDurdur = new Button();
            this.btnTemizle = new Button();
            this.btnKaydet = new Button();
            this.grpStt = new GroupBox();
            this.btnDinleBaslat = new Button();
            this.btnDinleDurdur = new Button();
            this.btnSttTemizle = new Button();
            this.rtbSttSonuc = new RichTextBox();

            this.grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkHiz)).BeginInit();
            this.grpStt.SuspendLayout();
            this.SuspendLayout();

            // lblAktifIslem
            this.lblAktifIslem.AutoSize = false;
            this.lblAktifIslem.BackColor = Color.FromArgb(230, 240, 250);
            this.lblAktifIslem.BorderStyle = BorderStyle.FixedSingle;
            this.lblAktifIslem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAktifIslem.Location = new Point(16, 14);
            this.lblAktifIslem.Size = new Size(748, 34);
            this.lblAktifIslem.Text = "Aktif İşlem: Boşta";
            this.lblAktifIslem.TextAlign = ContentAlignment.MiddleLeft;

            // grpTts
            this.grpTts.Location = new Point(16, 58);
            this.grpTts.Size = new Size(748, 250);
            this.grpTts.Text = "Metinden Sese (Text-to-Speech)";

            this.lblSes.Location = new Point(16, 28);
            this.lblSes.Size = new Size(60, 22);
            this.lblSes.Text = "Ses:";

            this.cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSesler.Location = new Point(80, 25);
            this.cmbSesler.Size = new Size(260, 25);
            this.cmbSesler.SelectedIndexChanged += new EventHandler(this.cmbSesler_SelectedIndexChanged);

            this.lblHiz.Location = new Point(360, 28);
            this.lblHiz.Size = new Size(85, 22);
            this.lblHiz.Text = "Konuşma Hızı:";

            this.trkHiz.Location = new Point(450, 22);
            this.trkHiz.Maximum = 10;
            this.trkHiz.Minimum = -10;
            this.trkHiz.Size = new Size(275, 45);
            this.trkHiz.TickFrequency = 2;
            this.trkHiz.ValueChanged += new EventHandler(this.trkHiz_ValueChanged);

            this.rtbTtsMetin.Location = new Point(16, 70);
            this.rtbTtsMetin.Size = new Size(710, 120);
            this.rtbTtsMetin.Text = "Merhaba, bu metin nesne yönelimli Windows Forms uygulaması ile seslendirilmektedir.";

            this.btnBaslat.Location = new Point(16, 200);
            this.btnBaslat.Size = new Size(130, 34);
            this.btnBaslat.Text = "Başlat";
            this.btnBaslat.Click += new EventHandler(this.btnBaslat_Click);

            this.btnDuraklatDurdur.Location = new Point(156, 200);
            this.btnDuraklatDurdur.Size = new Size(165, 34);
            this.btnDuraklatDurdur.Text = "Duraklat / Durdur";
            this.btnDuraklatDurdur.Click += new EventHandler(this.btnDuraklatDurdur_Click);

            this.btnTemizle.Location = new Point(331, 200);
            this.btnTemizle.Size = new Size(120, 34);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            this.btnKaydet.Location = new Point(461, 200);
            this.btnKaydet.Size = new Size(150, 34);
            this.btnKaydet.Text = ".txt Kaydet";
            this.btnKaydet.Click += new EventHandler(this.btnKaydet_Click);

            this.grpTts.Controls.Add(this.lblSes);
            this.grpTts.Controls.Add(this.cmbSesler);
            this.grpTts.Controls.Add(this.lblHiz);
            this.grpTts.Controls.Add(this.trkHiz);
            this.grpTts.Controls.Add(this.rtbTtsMetin);
            this.grpTts.Controls.Add(this.btnBaslat);
            this.grpTts.Controls.Add(this.btnDuraklatDurdur);
            this.grpTts.Controls.Add(this.btnTemizle);
            this.grpTts.Controls.Add(this.btnKaydet);

            // grpStt
            this.grpStt.Location = new Point(16, 320);
            this.grpStt.Size = new Size(748, 240);
            this.grpStt.Text = "Sesten Metne (Speech-to-Text)";

            this.btnDinleBaslat.Location = new Point(16, 28);
            this.btnDinleBaslat.Size = new Size(150, 34);
            this.btnDinleBaslat.Text = "Mikrofonu Başlat";
            this.btnDinleBaslat.Click += new EventHandler(this.btnDinleBaslat_Click);

            this.btnDinleDurdur.Location = new Point(176, 28);
            this.btnDinleDurdur.Size = new Size(150, 34);
            this.btnDinleDurdur.Text = "Dinlemeyi Durdur";
            this.btnDinleDurdur.Click += new EventHandler(this.btnDinleDurdur_Click);

            this.btnSttTemizle.Location = new Point(336, 28);
            this.btnSttTemizle.Size = new Size(130, 34);
            this.btnSttTemizle.Text = "Metni Temizle";
            this.btnSttTemizle.Click += new EventHandler(this.btnSttTemizle_Click);

            this.rtbSttSonuc.Location = new Point(16, 72);
            this.rtbSttSonuc.ReadOnly = true;
            this.rtbSttSonuc.Size = new Size(710, 150);

            this.grpStt.Controls.Add(this.btnDinleBaslat);
            this.grpStt.Controls.Add(this.btnDinleDurdur);
            this.grpStt.Controls.Add(this.btnSttTemizle);
            this.grpStt.Controls.Add(this.rtbSttSonuc);

            // Form1
            this.ClientSize = new Size(780, 576);
            this.Controls.Add(this.lblAktifIslem);
            this.Controls.Add(this.grpTts);
            this.Controls.Add(this.grpStt);
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new EventHandler(this.Form1_Load);
            this.Name = "Form1";
            this.Text = "YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması";

            this.grpTts.ResumeLayout(false);
            this.grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkHiz)).EndInit();
            this.grpStt.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}