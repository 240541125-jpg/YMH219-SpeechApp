using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SesYoneticisi _sesYoneticisi;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _sesYoneticisi = new SesYoneticisi();
            _sesYoneticisi.DurumDegisti += SesYoneticisi_DurumDegisti;
            _sesYoneticisi.MetinAlindi += SesYoneticisi_MetinAlindi;
            _sesYoneticisi.HataOlustu += SesYoneticisi_HataOlustu;

            IList<string> sesler = _sesYoneticisi.YukluSesleriGetir();
            foreach (string ses in sesler)
            {
                cmbSesler.Items.Add(ses);
            }

            if (cmbSesler.Items.Count > 0)
            {
                cmbSesler.SelectedIndex = 0;
            }

            if (!_sesYoneticisi.TanimaHazir && !string.IsNullOrWhiteSpace(_sesYoneticisi.TanimaBaslatmaHatasi))
            {
                MessageBox.Show(
                    _sesYoneticisi.TanimaBaslatmaHatasi,
                    "Konuşma Tanıma Bilgilendirme",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            SesYoneticisi_DurumDegisti(AktifIslem.Bosta, "Aktif İşlem: Boşta");
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            _sesYoneticisi.OkumayaBasla(rtbTtsMetin.Text);
        }

        private void btnDuraklatDurdur_Click(object sender, EventArgs e)
        {
            _sesYoneticisi.OkumayiDuraklatVeyaDurdur();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            rtbTtsMetin.Clear();
            rtbTtsMetin.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string birlesikMetin = string.IsNullOrWhiteSpace(rtbSttSonuc.Text)
                ? rtbTtsMetin.Text
                : rtbSttSonuc.Text;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = "konusma-kaydi.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _sesYoneticisi.MetniKaydet(sfd.FileName, birlesikMetin);
                    MessageBox.Show(
                        "Metin başarıyla kaydedildi.",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void cmbSesler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSesler.SelectedItem != null)
            {
                _sesYoneticisi.SesSec(cmbSesler.SelectedItem.ToString());
            }
        }

        private void trkHiz_ValueChanged(object sender, EventArgs e)
        {
            _sesYoneticisi.HizAyarla(trkHiz.Value);
        }

        private void btnDinleBaslat_Click(object sender, EventArgs e)
        {
            _sesYoneticisi.DinlemeyiBaslat();
        }

        private void btnDinleDurdur_Click(object sender, EventArgs e)
        {
            _sesYoneticisi.DinlemeyiDurdur();
        }

        private void btnSttTemizle_Click(object sender, EventArgs e)
        {
            rtbSttSonuc.Clear();
        }

        private void SesYoneticisi_DurumDegisti(AktifIslem islem, string durumMetni)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SesYoneticisi_DurumDegisti(islem, durumMetni)));
                return;
            }

            lblAktifIslem.Text = durumMetni;

            switch (islem)
            {
                case AktifIslem.Seslendiriliyor:
                    lblAktifIslem.BackColor = Color.FromArgb(212, 237, 218);
                    break;
                case AktifIslem.Dinleniyor:
                    lblAktifIslem.BackColor = Color.FromArgb(209, 236, 241);
                    break;
                case AktifIslem.Duraklatildi:
                    lblAktifIslem.BackColor = Color.FromArgb(255, 243, 205);
                    break;
                default:
                    lblAktifIslem.BackColor = Color.FromArgb(230, 240, 250);
                    break;
            }
        }

        private void SesYoneticisi_MetinAlindi(string zamanDamgaliMetin)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SesYoneticisi_MetinAlindi(zamanDamgaliMetin)));
                return;
            }

            if (rtbSttSonuc.TextLength > 0)
            {
                rtbSttSonuc.AppendText(Environment.NewLine);
            }
            rtbSttSonuc.AppendText(zamanDamgaliMetin);
        }

        private void SesYoneticisi_HataOlustu(string mesaj)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SesYoneticisi_HataOlustu(mesaj)));
                return;
            }

            MessageBox.Show(
                mesaj,
                "Uyarı / Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_sesYoneticisi != null)
            {
                _sesYoneticisi.DurumDegisti -= SesYoneticisi_DurumDegisti;
                _sesYoneticisi.MetinAlindi -= SesYoneticisi_MetinAlindi;
                _sesYoneticisi.HataOlustu -= SesYoneticisi_HataOlustu;
                _sesYoneticisi.Dispose();
                _sesYoneticisi = null;
            }
        }
    }
}