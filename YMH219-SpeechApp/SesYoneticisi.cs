using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;

namespace YMH219_SpeechApp
{
    public enum AktifIslem
    {
        Bosta,
        Seslendiriliyor,
        Duraklatildi,
        Dinleniyor
    }

    public class SesYoneticisi : IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private SpeechRecognitionEngine _recognizer;
        private bool _dinlemeAktif;
        private bool _disposed;

        public AktifIslem MevcutIslem { get; private set; } = AktifIslem.Bosta;
        public bool TanimaHazir { get; private set; }
        public string TanimaBaslatmaHatasi { get; private set; }

        public event Action<AktifIslem, string> DurumDegisti;
        public event Action<string> MetinAlindi;
        public event Action<string> HataOlustu;

        public SesYoneticisi()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SpeakCompleted += Synthesizer_SpeakCompleted;
            _synthesizer.StateChanged += Synthesizer_StateChanged;

            KonusmaTanimaHazirla();
        }

        private void KonusmaTanimaHazirla()
        {
            try
            {
                var taninicilar = SpeechRecognitionEngine.InstalledRecognizers();
                if (taninicilar.Count == 0)
                {
                    TanimaHazir = false;
                    TanimaBaslatmaHatasi =
                        "System.Speech.Recognition için sistemde kayıtlı konuşma tanıma motoru bulunamadı. " +
                        "Text-to-Speech (metin seslendirme) çalışmaya devam eder; mikrofon izinlerini kontrol edin " +
                        "ve bu durumu README'deki Bilinen Sınırlamalar bölümüne not düşün.";
                    return;
                }

                CultureInfo uygunDil = SeciliKulturBul();
                _recognizer = new SpeechRecognitionEngine(uygunDil);
                _recognizer.SetInputToDefaultAudioDevice();
                _recognizer.LoadGrammar(new DictationGrammar());
                _recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
                _recognizer.RecognizeCompleted += Recognizer_RecognizeCompleted;

                TanimaHazir = true;
                TanimaBaslatmaHatasi = null;
            }
            catch (Exception ex)
            {
                TanimaHazir = false;
                TanimaBaslatmaHatasi =
                    "Mikrofon veya konuşma tanıma servisine erişilemedi. " +
                    "Mikrofon bağlantısını ve izinlerini kontrol edin. " +
                    $"(Detay: {ex.Message})";
            }
        }

        private CultureInfo SeciliKulturBul()
        {
            foreach (var recognizerInfo in SpeechRecognitionEngine.InstalledRecognizers())
            {
                if (recognizerInfo.Culture.Name.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                {
                    return recognizerInfo.Culture;
                }
            }

            foreach (var recognizerInfo in SpeechRecognitionEngine.InstalledRecognizers())
            {
                if (recognizerInfo.Culture.Name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
                {
                    return recognizerInfo.Culture;
                }
            }

            return CultureInfo.CurrentCulture;
        }

        public IList<string> YukluSesleriGetir()
        {
            List<string> sesler = new List<string>();
            foreach (InstalledVoice voice in _synthesizer.GetInstalledVoices())
            {
                if (voice.Enabled)
                {
                    sesler.Add(voice.VoiceInfo.Name);
                }
            }
            return sesler;
        }

        public void SesSec(string sesAdi)
        {
            if (string.IsNullOrWhiteSpace(sesAdi)) return;

            try
            {
                _synthesizer.SelectVoice(sesAdi);
            }
            catch (Exception ex)
            {
                HataOlustu?.Invoke($"Ses seçilemedi: {ex.Message}");
            }
        }

        public void HizAyarla(int hiz)
        {
            _synthesizer.Rate = Math.Max(-10, Math.Min(10, hiz));
        }

        public void OkumayaBasla(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                HataOlustu?.Invoke("Seslendirilecek metin boş olamaz.");
                return;
            }

            try
            {
                if (_dinlemeAktif)
                {
                    DinlemeyiDurdur();
                }

                if (_synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.Resume();
                    MevcutIslem = AktifIslem.Seslendiriliyor;
                    DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Metin Seslendiriliyor (Devam)");
                    return;
                }

                _synthesizer.SpeakAsyncCancelAll();
                _synthesizer.SpeakAsync(metin);
                MevcutIslem = AktifIslem.Seslendiriliyor;
                DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Metin Seslendiriliyor");
            }
            catch (Exception ex)
            {
                MevcutIslem = AktifIslem.Bosta;
                DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Boşta");
                HataOlustu?.Invoke($"Seslendirme sırasında hata oluştu: {ex.Message}");
            }
        }

        public void OkumayiDuraklatVeyaDurdur()
        {
            try
            {
                if (_synthesizer.State == SynthesizerState.Speaking)
                {
                    _synthesizer.Pause();
                    MevcutIslem = AktifIslem.Duraklatildi;
                    DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Seslendirme Duraklatıldı");
                }
                else if (_synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.SpeakAsyncCancelAll();
                    MevcutIslem = AktifIslem.Bosta;
                    DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Seslendirme Durduruldu");
                }
            }
            catch (Exception ex)
            {
                HataOlustu?.Invoke($"Duraklatma/durdurma işlemi başarısız: {ex.Message}");
            }
        }

        public void DinlemeyiBaslat()
        {
            if (!TanimaHazir || _recognizer == null)
            {
                HataOlustu?.Invoke(TanimaBaslatmaHatasi ?? "Konuşma tanıma servisi kullanılamıyor.");
                return;
            }

            try
            {
                if (_synthesizer.State == SynthesizerState.Speaking || _synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.SpeakAsyncCancelAll();
                }

                if (!_dinlemeAktif)
                {
                    _recognizer.RecognizeAsync(RecognizeMode.Multiple);
                    _dinlemeAktif = true;
                    MevcutIslem = AktifIslem.Dinleniyor;
                    DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Mikrofon Dinleniyor (Konuşma Tanıma)");
                }
            }
            catch (Exception ex)
            {
                _dinlemeAktif = false;
                MevcutIslem = AktifIslem.Bosta;
                DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Boşta");
                HataOlustu?.Invoke(
                    "Mikrofon dinlemesi başlatılamadı. Mikrofonun bağlı ve erişilebilir olduğundan emin olun. " +
                    $"(Detay: {ex.Message})");
            }
        }

        public void DinlemeyiDurdur()
        {
            try
            {
                if (_recognizer != null && _dinlemeAktif)
                {
                    _recognizer.RecognizeAsyncStop();
                    _dinlemeAktif = false;
                }

                if (MevcutIslem == AktifIslem.Dinleniyor)
                {
                    MevcutIslem = AktifIslem.Bosta;
                    DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Boşta");
                }
            }
            catch (Exception ex)
            {
                _dinlemeAktif = false;
                HataOlustu?.Invoke($"Dinleme durdurulurken hata oluştu: {ex.Message}");
            }
        }

        public void MetniKaydet(string dosyaYolu, string icerik)
        {
            if (string.IsNullOrWhiteSpace(icerik))
            {
                HataOlustu?.Invoke("Kaydedilecek metin bulunamadı.");
                return;
            }

            try
            {
                File.WriteAllText(dosyaYolu, icerik, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                HataOlustu?.Invoke($"Dosya kaydedilemedi: {ex.Message}");
            }
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
            {
                string zamanDamgaliSatir = $"[{DateTime.Now:HH:mm:ss}] {e.Result.Text}";
                MetinAlindi?.Invoke(zamanDamgaliSatir);
            }
        }

        private void Recognizer_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            _dinlemeAktif = false;

            if (e.Error != null)
            {
                MevcutIslem = AktifIslem.Bosta;
                DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Boşta (Hata)");
                HataOlustu?.Invoke($"Konuşma tanıma tamamlanamadı: {e.Error.Message}");
                return;
            }

            if (MevcutIslem == AktifIslem.Dinleniyor)
            {
                MevcutIslem = AktifIslem.Bosta;
                DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Boşta");
            }
        }

        private void Synthesizer_StateChanged(object? sender, System.Speech.Synthesis.StateChangedEventArgs e)
        {
            if (e.State == SynthesizerState.Speaking)
            {
                MevcutIslem = AktifIslem.Seslendiriliyor;
                DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Metin Seslendiriliyor");
            }
            else if (e.State == SynthesizerState.Paused)
            {
                MevcutIslem = AktifIslem.Duraklatildi;
                DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Seslendirme Duraklatıldı");
            }
        }

        private void Synthesizer_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                HataOlustu?.Invoke($"Seslendirme hatası: {e.Error.Message}");
            }

            if (!_dinlemeAktif)
            {
                MevcutIslem = AktifIslem.Bosta;
                DurumDegisti?.Invoke(MevcutIslem, "Aktif İşlem: Boşta");
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            try
            {
                if (_recognizer != null)
                {
                    _recognizer.SpeechRecognized -= Recognizer_SpeechRecognized;
                    _recognizer.RecognizeCompleted -= Recognizer_RecognizeCompleted;
                    if (_dinlemeAktif)
                    {
                        _recognizer.RecognizeAsyncStop();
                    }
                    _recognizer.Dispose();
                }
            }
            catch
            {
                // Kapanış sırasında temizleme hatası yutulur.
            }

            try
            {
                _synthesizer.SpeakCompleted -= Synthesizer_SpeakCompleted;
                _synthesizer.StateChanged -= Synthesizer_StateChanged;
                _synthesizer.SpeakAsyncCancelAll();
                _synthesizer.Dispose();
            }
            catch
            {
                // Kapanış sırasında temizleme hatası yutulur.
            }
        }
    }
}
