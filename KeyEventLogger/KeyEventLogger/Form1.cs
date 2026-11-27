using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KeyEventLogger
{
    public partial class Form1 : Form
    {
        private readonly Button btnBaslat = new Button { Text = "Başlat", AutoSize = true };
        private readonly Button btnDurdur = new Button { Text = "Durdur", AutoSize = true };
        private readonly Button btnTemizle = new Button { Text = "Temizle", AutoSize = true };
        private readonly Button btnKaydet = new Button { Text = "TXT Kaydet", AutoSize = true };
        private readonly Label lblDurum = new Label { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        private readonly TextBox txtYazi = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Buraya yazın..." };
        private readonly ListBox lstKayitlar = new ListBox { Dock = DockStyle.Fill };
        private bool kayitAcik;

        public Form1()
        {
            InitializeComponent();
            Text = "Key Event Logger";
            ClientSize = new Size(800, 500);

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            panel.Controls.AddRange(new Control[] { btnBaslat, btnDurdur, btnTemizle, btnKaydet });

            // Dock sırası: en son eklenen en üstte görünür
            Controls.Add(lstKayitlar);
            Controls.Add(txtYazi);
            Controls.Add(lblDurum);
            Controls.Add(panel);

            // Sadece bu pencere aktifken tuşlar yakalanır
            KeyPreview = true;
            KeyDown += Form1_KeyDown;

            btnBaslat.Click += (s, e) => DurumAyarla(true);
            btnDurdur.Click += (s, e) => DurumAyarla(false);
            btnTemizle.Click += btnTemizle_Click;
            btnKaydet.Click += btnKaydet_Click;

            DurumAyarla(false);
        }

        private void DurumAyarla(bool acik)
        {
            kayitAcik = acik;
            btnBaslat.Enabled = !acik;
            btnDurdur.Enabled = acik;
            lblDurum.Text = acik ? "● KAYIT AÇIK" : "● KAYIT KAPALI";
            lblDurum.ForeColor = acik ? Color.Green : Color.Red;
            if (acik)
                txtYazi.Focus();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!kayitAcik)
                return;

            lstKayitlar.Items.Add(new TusKaydi(e.KeyData.ToString()));
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();
            txtYazi.Clear();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (lstKayitlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.");
                return;
            }

            using var pencere = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = "kayitlar.txt"
            };

            if (pencere.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                File.WriteAllLines(pencere.FileName,
                    lstKayitlar.Items.Cast<TusKaydi>().Select(k => k.ToString()));
                MessageBox.Show("Kayıtlar kaydedildi.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Kaydedilemedi: " + ex.Message);
            }
        }
    }
}