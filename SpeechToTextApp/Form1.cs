using System;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Windows.Forms;

namespace SpeechToTextApp
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine recognizer;

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;

            try
            {
                InitializeSpeechRecognition();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başlatma sırasında beklenmeyen hata:\n" + ex.ToString(),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Hata (başlangıç) ❌";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                btnStart.Enabled = false;
                btnStop.Enabled = false;
            }
        }

        private void InitializeSpeechRecognition()
        {
            try
            {
                var installed = SpeechRecognitionEngine.InstalledRecognizers();
                int count = installed?.Count ?? 0;

                string installedList = $"Yüklü tanıyıcı sayısı: {count}\n";
                if (count > 0)
                {
                    installedList += string.Join("\n", installed.Select((r, i) => $"{i}: {r.Culture.Name} - {r.Culture.DisplayName}"));
                }
                else
                {
                    installedList += "(hiç tanıyıcı yok)";
                }

                if (count == 0)
                {
                    lblStatus.Text = "Hata: Sistem tanıyıcı bulamıyor";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    btnStart.Enabled = false;
                    btnStop.Enabled = false;
                    throw new InvalidOperationException("Sistemde yüklü konuşma tanıma motoru bulunamadı.");
                }

                // Öncelikle Türkçe tanıyıcıyı bulmaya çalış
                RecognizerInfo selectedRecognizer = installed.FirstOrDefault(r =>
                    r.Culture.Name.Equals("tr-TR", StringComparison.InvariantCultureIgnoreCase));

                // Türkçe yoksa İngilizce dene
                if (selectedRecognizer == null)
                {
                    selectedRecognizer = installed.FirstOrDefault(r =>
                        r.Culture.Name.Equals("en-US", StringComparison.InvariantCultureIgnoreCase));
                }

                // Hepsi yoksa ilk tanıyıcıyı kullan
                if (selectedRecognizer == null)
                {
                    selectedRecognizer = installed.First();
                }

                recognizer = new SpeechRecognitionEngine(selectedRecognizer);

                // DictationGrammar yükle, başarısızsa fallback grammar kullan
                try
                {
                    recognizer.LoadGrammar(new DictationGrammar());
                }
                catch
                {
                    GrammarBuilder gb = new GrammarBuilder();
                    gb.AppendWildcard();
                    recognizer.LoadGrammar(new Grammar(gb));
                }

                recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
                recognizer.SpeechDetected += Recognizer_SpeechDetected;
                recognizer.SpeechRecognitionRejected += Recognizer_SpeechRecognitionRejected;

                try
                {
                    recognizer.SetInputToDefaultAudioDevice();
                }
                catch (Exception exInput)
                {
                    recognizer = null;
                    lblStatus.Text = "Mikrofon bulunamadı veya erişim yok";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    btnStart.Enabled = false;
                    btnStop.Enabled = false;
                    throw new InvalidOperationException("Mikrofon girişine bağlanılamadı: " + exInput.Message, exInput);
                }

                lblStatus.Text = $"Hazır - {selectedRecognizer.Culture.DisplayName}";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Konuşma tanıma başlatılamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

                lblStatus.Text = "Hata: Tanıyıcı başlatılamadı";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                btnStart.Enabled = false;
                btnStop.Enabled = false;
            }
        }

        private void Recognizer_SpeechDetected(object sender, SpeechDetectedEventArgs e)
        {
            lblStatus.Text = "Dinleniyor...";
            lblStatus.ForeColor = System.Drawing.Color.Blue;
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            try
            {
                if (e.Result != null && e.Result.Confidence > 0.45)
                {
                    txtResult.AppendText(e.Result.Text + " ");
                    txtResult.SelectionStart = txtResult.Text.Length;
                    txtResult.ScrollToCaret();
                    lblStatus.Text = "Tanındı ✅";
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblStatus.Text = "Anlaşılamadı 🔁";
                    lblStatus.ForeColor = System.Drawing.Color.Orange;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Recognition handler hatası:\n" + ex.ToString(), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Recognizer_SpeechRecognitionRejected(object sender, SpeechRecognitionRejectedEventArgs e)
        {
            lblStatus.Text = "Reddedildi (anlaşılamadı)";
            lblStatus.ForeColor = System.Drawing.Color.Orange;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (recognizer == null)
            {
                MessageBox.Show("Tanıyıcı hazır değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                recognizer.RecognizeAsync(RecognizeMode.Multiple);
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                lblStatus.Text = "Dinleniyor... Konuşabilirsiniz 🎤";
                lblStatus.ForeColor = System.Drawing.Color.Blue;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dinleme başlatılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (recognizer == null)
            {
                btnStart.Enabled = false;
                btnStop.Enabled = false;
                lblStatus.Text = "Tanıyıcı yok";
                return;
            }

            try
            {
                recognizer.RecognizeAsyncStop();
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                lblStatus.Text = "Durduruldu ⏹️";
                lblStatus.ForeColor = System.Drawing.Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durdurma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (recognizer != null)
            {
                try
                {
                    recognizer.RecognizeAsyncStop();
                    recognizer.Dispose();
                }
                catch { }
            }
        }
    }
}