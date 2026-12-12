using YMH219_Translator.Models;
using YMH219_Translator.Services;

namespace YMH219_Translator
{
    public partial class AnaForm : Form
    {
        // Çeviri işini yapan servis; form API ile doğrudan konuşmaz, bu nesneyi kullanır.
        private readonly CeviriServisi ceviriServisi = new CeviriServisi();

        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            // Hazır dil listesi iki ComboBox'a ayrı ayrı eklenir
            // (aynı DataSource verilseydi iki kutunun seçimi birbirine bağlanırdı).
            foreach (Dil dil in CeviriServisi.Diller)
            {
                cmbKaynakDil.Items.Add(dil);
                cmbHedefDil.Items.Add(dil);
            }
            cmbKaynakDil.SelectedIndex = 0; // Türkçe
            cmbHedefDil.SelectedIndex = 1;  // İngilizce

            txtKaynakMetin.MaxLength = CeviriServisi.MaksimumKarakter;
            KarakterSayisiniGuncelle();
            lblDurum.Text = "Hazır. Metni yazıp \"Çevir\" butonuna basın.";
        }

        private void txtKaynakMetin_TextChanged(object sender, EventArgs e)
        {
            KarakterSayisiniGuncelle();
        }

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            if (cmbKaynakDil.SelectedItem is not Dil kaynakDil || cmbHedefDil.SelectedItem is not Dil hedefDil)
            {
                MessageBox.Show(this, "Lütfen kaynak ve hedef dili seçin.", "Eksik seçim",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IstekDurumunuAyarla(true);
            try
            {
                // await: istek sürerken arayüz iş parçacığı serbest kalır, form donmaz.
                string ceviri = await ceviriServisi.CevirAsync(txtKaynakMetin.Text, kaynakDil.Kod, hedefDil.Kod);
                txtSonuc.Text = ceviri;
                lblDurum.Text = $"Çeviri tamamlandı ({kaynakDil.Ad} → {hedefDil.Ad}).";
            }
            catch (CeviriHatasi ex)
            {
                // Beklenen hatalar (girdi, ağ, servis): anlaşılır mesaj gösterilir, uygulama çalışmaya devam eder.
                HataGoster(ex.Message, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                // Öngörülmeyen bir hata olsa bile uygulama kapanmaz.
                HataGoster("Beklenmeyen bir hata oluştu:\n" + ex.Message, MessageBoxIcon.Error);
            }
            finally
            {
                IstekDurumunuAyarla(false);
            }
        }

        /// <summary>
        /// Hata mesajını kullanıcıya gösterir. Mesaj kutusu açılmadan önce ilerleme çubuğu gizlenir.
        /// </summary>
        private void HataGoster(string mesaj, MessageBoxIcon simge)
        {
            IstekDurumunuAyarla(false);
            lblDurum.Text = "Çeviri yapılamadı.";
            MessageBox.Show(this, mesaj, "Çeviri yapılamadı", MessageBoxButtons.OK, simge);
        }

        /// <summary>
        /// İstek sürerken butonu kapatır ve ilerleme çubuğunu gösterir; istek bitince eski haline döndürür.
        /// </summary>
        private void IstekDurumunuAyarla(bool istekSuruyor)
        {
            btnCevir.Enabled = !istekSuruyor;
            prgIstek.Visible = istekSuruyor;
            if (istekSuruyor)
            {
                txtSonuc.Clear();
                lblDurum.Text = "Çevriliyor, lütfen bekleyin...";
            }
        }

        private void KarakterSayisiniGuncelle()
        {
            lblKarakterSayisi.Text = $"{txtKaynakMetin.TextLength} / {CeviriServisi.MaksimumKarakter} karakter";
        }
    }
}
