using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace OTSKPZ1989_
{
    public partial class Form1 : Form
    {
        // Zakładka 1: Obliczenia
        private ComboBox cmbPrzewoznik;
        private TextBox txtPojazd1;
        private ComboBox cmbTrakcja1;
        private TextBox txtPojazd2;
        private ComboBox cmbRola2;
        private ComboBox cmbTrakcja2;
        private TextBox txtPojazd3;
        private ComboBox cmbRola3;
        private ComboBox cmbTrakcja3;
        private ComboBox cmbKodPociagu;
        private TextBox txtNrPociagu;
        private TextBox txtUwagiPociagu;
        private TextBox txtRozkladJazdyObliczenia;

        private TextBox txtNrPociaguM;
        private TextBox txtNazwaPociagu;
        private TextBox txtVMaxPociagu;
        private TextBox txtMasaBrutto;
        private TextBox txtDlugoscWagonow;
        private ComboBox cmbTypWagonow;
        private TextBox txtLiczbaOsi;
        private DataGridView dgvTrasaObliczenia;
        private DataGridView dgvWyniki;
        private Button btnOblicz;
        private Label lblPodsumowanie;
        private Label lblNaglowekTrasa;

        // Zakładka 2: Trasa (Generator)
        private TextBox txtRozkladJazdy;
        private TextBox txtNrLinii;
        private TextBox txtPunkt;
        private TextBox txtKm;
        private TextBox txtVmax;
        private TextBox txtPochylenie;
        private ComboBox cmbPostoj;
        private ComboBox cmbKod;
        private TextBox txtOgrLinia;
        private TextBox txtOgrOdKm;
        private TextBox txtOgrDoKm;
        private TextBox txtOgrVmax;
        private TextBox txtOgrAktualneV;
        private DataGridView dgvTrasaGenerator;

        private bool blokujSynchronizacje = false;
        private string aktualnyPlikTrasy = "trasa.txt";
        private string pelnaSciezkaAktualnejTrasy = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "trasa.txt");

        private PojazdTrakcyjny[] tablicaTaboru = Array.Empty<PojazdTrakcyjny>();
        private KategoriaPociagu[] tablicaKategorii = Array.Empty<KategoriaPociagu>();

        private string sciezkaPrzewoznicy = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "przewoznicy.txt");
        private string sciezkaTabor = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tabor.txt");
        private string sciezkaTrasa = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "trasa.txt");
        private string sciezkaRodzPoc = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rodzpoc.txt");

        private const string FiltrTxt = "Pliki tekstowe (*.txt)|*.txt";

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        public Form1()
        {
            InitializeComponent();
            ZbudujSlownikKategorii();
            UtworzDomyslnePlikiJesliBrak(false);
            ZbudujInterfejs();
            WczytajPrzewoznikowZPliku(sciezkaPrzewoznicy);
            WczytajTaborZPliku(sciezkaTabor);
            OdswiezTabeleTaboru();
            WczytajTraseZPliku(sciezkaTrasa);
            UtworzDomyslnyPlikWagonowJesliBrak();
            OdswiezKoloryPol();
        }

        private void PokazDuzyKomunikat(string tresc, string tytul, bool czyOstrzezenie = false)
        {
            using (Form okno = new Form())
            {
                okno.Text = tytul;
                okno.StartPosition = FormStartPosition.CenterParent;
                okno.FormBorderStyle = FormBorderStyle.FixedDialog;
                okno.MaximizeBox = false;
                okno.MinimizeBox = false;
                okno.BackColor = Color.FromArgb(212, 208, 200);
                okno.ClientSize = new Size(780, 270);

                Label lblTekst = new Label
                {
                    Text = tresc,
                    Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                    ForeColor = czyOstrzezenie ? Color.FromArgb(160, 20, 20) : Color.FromArgb(10, 36, 106),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(25, 20),
                    Size = new Size(730, 155)
                };

                Button btnOk = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                    BackColor = Color.FromArgb(0, 102, 204),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(190, 56),
                    Location = new Point(295, 190),
                    Cursor = Cursors.Hand
                };

                okno.Controls.Add(lblTekst);
                okno.Controls.Add(btnOk);
                okno.AcceptButton = btnOk;
                okno.ShowDialog(this);
            }
        }

        private void PrzelaczMaksymalizacje()
        {
            this.SuspendLayout();
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                Rectangle wa = Screen.FromHandle(this.Handle).WorkingArea;
                this.Size = new Size(Math.Min(1440, wa.Width - 60), Math.Min(860, wa.Height - 60));
                this.Location = new Point(wa.Left + (wa.Width - this.Width) / 2, wa.Top + (wa.Height - this.Height) / 2);
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
            this.ResumeLayout(true);
            this.Invalidate(true);
            this.Update();
        }

        private Bitmap UtworzKadrCzolaLokomotywy(Image zrodlo, int rozmiarDocelowy)
        {
            if (zrodlo == null) return null;

            int bok = (int)(zrodlo.Height * 0.72);
            int startX = (int)(zrodlo.Width * 0.35);
            int startY = (int)(zrodlo.Height * 0.04);

            if (startX + bok > zrodlo.Width) bok = zrodlo.Width - startX;
            if (startY + bok > zrodlo.Height) bok = zrodlo.Height - startY;

            Bitmap wynik = new Bitmap(rozmiarDocelowy, rozmiarDocelowy);
            using (Graphics g = Graphics.FromImage(wynik))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(
                    zrodlo,
                    new Rectangle(0, 0, rozmiarDocelowy, rozmiarDocelowy),
                    new Rectangle(startX, startY, bok, bok),
                    GraphicsUnit.Pixel
                );
            }
            return wynik;
        }

        private void ZbudujInterfejs()
        {
            Font duzaCzcionka = new Font("Tahoma", 13.5f);
            Font duzaCzcionkaPogrubiona = new Font("Tahoma", 13.5f, FontStyle.Bold);
            Color szaryWin2000 = Color.FromArgb(212, 208, 200);

            this.Text = "OTSKPZ1989+";
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(800, 500);
            this.BackColor = szaryWin2000;
            this.Padding = new Padding(3);
            this.Font = duzaCzcionka;
            this.AutoScaleMode = AutoScaleMode.None;
            this.DoubleBuffered = true;

            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            Image ostreZdjecieEp09 = null;
            string[] mozliweNazwy = { "EP09.png", "EP09.jpg", "ep09.png", "ep09.jpg" };
            string sciezkaZdjecia = mozliweNazwy
                .Select(nazwa => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nazwa))
                .FirstOrDefault(File.Exists);

            Bitmap miniIkonaPasek = null;
            if (sciezkaZdjecia != null)
            {
                ostreZdjecieEp09 = Image.FromFile(sciezkaZdjecia);
                miniIkonaPasek = UtworzKadrCzolaLokomotywy(ostreZdjecieEp09, 24);

                using (Bitmap ikonaZadania = UtworzKadrCzolaLokomotywy(ostreZdjecieEp09, 48))
                {
                    if (ikonaZadania != null)
                    {
                        IntPtr hIcon = ikonaZadania.GetHicon();
                        this.Icon = (Icon)Icon.FromHandle(hIcon).Clone();
                        DestroyIcon(hIcon);
                    }
                }
            }

            this.Paint += (s, e) => ControlPaint.DrawBorder3D(e.Graphics, this.ClientRectangle, Border3DStyle.Raised);

            Panel pnlTytulWin2000 = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(4, 3, 4, 3)
            };
            pnlTytulWin2000.Paint += (s, e) =>
            {
            if (pnlTytulWin2000.Width <= 0 || pnlTytulWin2000.Height <= 0) return;
            using (LinearGradientBrush pedzel = new LinearGradientBrush(
                pnlTytulWin2000.ClientRectangle,
                Color.FromArgb(10, 36, 106),
                Color.FromArgb(166, 202, 240),
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(pedzel, pnlTytulWin2000.ClientRectangle);
            }

            int przesuniecieTekstu = 10;
            if (miniIkonaPasek != null)
            {
                    e.Graphics.DrawImage(miniIkonaPasek, new Rectangle(8, 6, 24, 24));
                    przesuniecieTekstu = 38;
                }
                TextRenderer.DrawText(
                e.Graphics,
                this.Text,
                new Font("Segoe UI", 12.5f, FontStyle.Bold),
                new Rectangle(przesuniecieTekstu, 0, pnlTytulWin2000.Width - 160, pnlTytulWin2000.Height),
                Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                );
            };
            pnlTytulWin2000.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    if (e.Clicks == 2)
                    {
                        PrzelaczMaksymalizacje();
                    }
                    else
                    {
                        ReleaseCapture();
                        SendMessage(this.Handle, 0xA1, 0x2, 0);
                    }
                }
            };
            Button btnZamknij = UtworzPrzyciskOknaWin2000("✕", szaryWin2000);
            btnZamknij.Click += (s, e) => this.Close();
            Button btnMaksymalizuj = UtworzPrzyciskOknaWin2000("❐", szaryWin2000);
            btnMaksymalizuj.Click += (s, e) => PrzelaczMaksymalizacje();
            Button btnMinimalizuj = UtworzPrzyciskOknaWin2000("—", szaryWin2000);
            btnMinimalizuj.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            Panel pnlOdstepPrzyciskow = new Panel { Dock = DockStyle.Right, Width = 2, BackColor = Color.Transparent };
            pnlTytulWin2000.Controls.Add(btnMinimalizuj);
            pnlTytulWin2000.Controls.Add(btnMaksymalizuj);
            pnlTytulWin2000.Controls.Add(pnlOdstepPrzyciskow);
            pnlTytulWin2000.Controls.Add(btnZamknij);
            TabControl tabGlowny = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = duzaCzcionkaPogrubiona,
                DrawMode = TabDrawMode.OwnerDrawFixed,
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(165, 38)
            };
            tabGlowny.DrawItem += TabGlowny_DrawItem;
            TabPage tabObliczenia = new TabPage("Obliczenia") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            TabPage tabTrasa = new TabPage("Trasa") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            TabPage tabTabor = new TabPage("Tabor") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            ZbudujZakladkeObliczenia(tabObliczenia, duzaCzcionka, duzaCzcionkaPogrubiona);
            ZbudujZakladkeTrasa(tabTrasa, duzaCzcionka, duzaCzcionkaPogrubiona);
            ZbudujZakladkeTabor(tabTabor, duzaCzcionka, duzaCzcionkaPogrubiona);
            TabPage tabWzory = new TabPage("Wzory") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            TabPage tabPrzewoznik = new TabPage("Przewoźnik") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            TabPage tabAdministrator = new TabPage("Administrator") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            TabPage tabPomoc = new TabPage("Pomoc") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            tabGlowny.TabPages.Add(tabWzory);
            tabGlowny.TabPages.Add(tabTrasa);
            tabGlowny.TabPages.Add(tabTabor);
            tabGlowny.TabPages.Add(tabPrzewoznik);
            tabGlowny.TabPages.Add(tabObliczenia);
            tabGlowny.TabPages.Add(tabAdministrator);
            tabGlowny.TabPages.Add(tabPomoc);
            // --- ZAWARTOŚĆ ZAKŁADKI: PRZEWOŹNIK ---
            Button btnEdytujPrzewoznikow = new Button
            {
                Text = "Lista Edytuj/Zapisz",
                Location = new Point(25, 25),
                Size = new Size(250, 44),
                Cursor = Cursors.Hand
            };
            btnEdytujPrzewoznikow.Click += (s, e) =>
            {
                if (!File.Exists(sciezkaPrzewoznicy))
                {
                    File.WriteAllText(sciezkaPrzewoznicy, "PKP\r\n", Encoding.UTF8);
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = sciezkaPrzewoznicy,
                    UseShellExecute = true
                });
            };
            tabPrzewoznik.Controls.Add(btnEdytujPrzewoznikow);
            // --- ZAWARTOŚĆ ZAKŁADKI: POMOC ---
            Button btnPomocTrasa = new Button
            {
                Text = "Instrukcja trasy (.txt)",
                Location = new Point(25, 25),
                Size = new Size(250, 44),
                Cursor = Cursors.Hand
            };
            btnPomocTrasa.Click += (s, e) => OtworzPlikInstrukcji("INSTRUKCJA_TRASY.txt");
            Button btnPomocTabor = new Button
            {
                Text = "Instrukcja taboru (.txt)",
                Location = new Point(290, 25),
                Size = new Size(250, 44),
                Cursor = Cursors.Hand
            };
            btnPomocTabor.Click += (s, e) => OtworzPlikInstrukcji("INSTRUKCJA_TABORU.txt");
            Button btnPomocProgram = new Button
            {
                Text = "Instrukcja programu (.txt)",
                Location = new Point(555, 25),
                Size = new Size(250, 44),
                Cursor = Cursors.Hand
            };
            btnPomocProgram.Click += (s, e) => OtworzPlikInstrukcji("INSTRUKCJA_PROGRAMU.txt");
            tabPomoc.Controls.AddRange(new Control[] { btnPomocTrasa, btnPomocTabor, btnPomocProgram });
            // --- ZAWARTOŚĆ ZAKŁADKI: ADMINISTRATOR ---
            Button btnSprawdzPliki = new Button
            {
                Text = "Sprawdź strukturę i poprawność danych wejściowych plików Trasa i Tabor (.txt)",
                Location = new Point(25, 25),
                Size = new Size(740, 44),
                Cursor = Cursors.Hand
            };
            TextBox txtLogDiagnostyki = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                WordWrap = false,
                ScrollBars = ScrollBars.Both,
                BackColor = Color.White,
                Font = new Font("Consolas", 11f, FontStyle.Regular),
                Location = new Point(25, 82),
                Size = new Size(tabAdministrator.ClientSize.Width - 50, tabAdministrator.ClientSize.Height - 105),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Text = "Kliknij przycisk powyżej, aby zweryfikować poprawność składni wczytanych plików trasy oraz taboru (.txt)..."
            };
            btnSprawdzPliki.Click += (s, e) =>
            {
                var raport = new StringBuilder();
                raport.AppendLine($"[{DateTime.Now:HH:mm:ss}] Rozpoczęto weryfikację plików danych...");
                raport.AppendLine(new string('-', 70));
                string plikTrasyDoSprawdzenia = File.Exists(pelnaSciezkaAktualnejTrasy) ? pelnaSciezkaAktualnejTrasy : sciezkaTrasa;
                SprawdzPlikTrasy(plikTrasyDoSprawdzenia, raport);
                raport.AppendLine();
                SprawdzPlikTaboru(sciezkaTabor, raport);
                txtLogDiagnostyki.Text = raport.ToString();
            };
            tabAdministrator.Controls.AddRange(new Control[] { btnSprawdzPliki, txtLogDiagnostyki });
            tabGlowny.SelectedTab = tabObliczenia;
            tabGlowny.SelectedIndexChanged += (s, e) =>
            {
                if (tabGlowny.SelectedTab == tabWzory)
                {
                    string sciezkaDocx = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wzory.docx");
                    if (File.Exists(sciezkaDocx))
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = sciezkaDocx,
                            UseShellExecute = true
                        });
                    }
                    else
                    {
                        PokazDuzyKomunikat("Brak pliku wzory.docx w folderze aplikacji!", "Brak pliku", true);
                    }
                    tabGlowny.SelectedTab = tabObliczenia;
                }
                tabGlowny.Invalidate();
            };
            // --- EKRAN POWITALNY W STYLU OT 1999 (v6.0 ze zdjęciem / v5.0 puste szare pole na GitHub) ---
            Panel pnlPowitalny = new Panel
            {
                BackColor = szaryWin2000
            };
            Panel pnlSrodekPowitania = new Panel
            {
                Size = new Size(920, 560),
                BackColor = Color.Transparent
            };
            Label lblNaglowekSystemu = new Label
            {
                Text = "OTSKPZ1989+",
                Font = new Font("Times New Roman", 18f, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 10),
                Size = new Size(920, 36)
            };
            Panel pnlRamkaZdjecia = new Panel
            {
                Location = new Point(142, 56),
                Size = new Size(636, 305),
                BackColor = szaryWin2000,
                Padding = new Padding(0)
            };
            PictureBox picLokomotywa = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = szaryWin2000
            };
            bool czyWersjaPrywatna = ostreZdjecieEp09 != null;
            if (czyWersjaPrywatna)
            {
                picLokomotywa.Image = ostreZdjecieEp09;
                picLokomotywa.Visible = true;
            }
            else
            {
                picLokomotywa.Visible = false;
            }
            pnlRamkaZdjecia.Controls.Add(picLokomotywa);
            Label lblTytulProgramu = new Label
            {
                Text = "Obliczenia Trakcyjne",
                Font = new Font("Times New Roman", 24f, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 385),
                Size = new Size(920, 44)
            };
            Label lblWersjaProgramu = new Label
            {
                Text = czyWersjaPrywatna ? "wersja 6.0" : "wersja 5.0",
                Font = new Font("Times New Roman", 14f, FontStyle.Bold | FontStyle.Italic),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 432),
                Size = new Size(920, 28)
            };
            Button btnKoniecStart = new Button
            {
                Text = "KONIEC",
                Location = new Point(pnlRamkaZdjecia.Right, lblWersjaProgramu.Bottom + 10),
                Size = new Size(140, 42),
                Cursor = Cursors.Hand
            };
            btnKoniecStart.Click += (s, e) => this.Close();
            pnlSrodekPowitania.Controls.AddRange(new Control[] {
lblNaglowekSystemu,
pnlRamkaZdjecia,
lblTytulProgramu,
lblWersjaProgramu,
btnKoniecStart
});
            pnlPowitalny.Controls.Add(pnlSrodekPowitania);
            Action dopasujPowitanie = () =>
            {
                int goraTresci = tabGlowny.Top + tabGlowny.DisplayRectangle.Top;
                pnlPowitalny.Bounds = new Rectangle(
                3,
                goraTresci,
                this.ClientSize.Width - 6,
                this.ClientSize.Height - goraTresci - 3
                );
                pnlSrodekPowitania.Left = Math.Max(0, (pnlPowitalny.Width - pnlSrodekPowitania.Width) / 2);
                pnlSrodekPowitania.Top = Math.Max(10, (pnlPowitalny.Height - pnlSrodekPowitania.Height) / 2);
            };
            this.Resize += (s, e) =>
            {
                dopasujPowitanie();
                pnlTytulWin2000.Invalidate();
                tabGlowny.Invalidate();
                this.Invalidate();
            };
            this.Shown += (s, e) => dopasujPowitanie();
            tabGlowny.MouseDown += (s, e) =>
            {
                if (pnlPowitalny.Visible)
                {
                    pnlPowitalny.Visible = false;
                }
            };
            this.Controls.Add(tabGlowny);
            this.Controls.Add(pnlTytulWin2000);
            this.Controls.Add(pnlPowitalny);
            pnlTytulWin2000.SendToBack();
            tabGlowny.BringToFront();
            pnlPowitalny.BringToFront();
            NadajStylWin2000WszystkimPrzyciskom(this);
            btnKoniecStart.Font = new Font("Times New Roman", 13f, FontStyle.Bold);
        }
        private void SprawdzPlikTrasy(string sciezka, StringBuilder raport)
        {
            string nazwaPliku = Path.GetFileName(sciezka);
            if (!File.Exists(sciezka))
            {
                raport.AppendLine($"[BŁĄD] Nie znaleziono pliku trasy: {nazwaPliku}");
                return;
            }
            string[] linie = File.ReadAllLines(sciezka, Encoding.UTF8);
            int bledy = 0;
            double? poprzedniKm = null;
            bool wOgraniczeniu = false;
            for (int i = 0; i < linie.Length; i++)
            {
                int nrWiersza = i + 1;
                string linia = linie[i].Trim();
                if (string.IsNullOrWhiteSpace(linia) || linia.StartsWith("#") ||
                linia.StartsWith("Trasa ", StringComparison.OrdinalIgnoreCase) ||
                linia.StartsWith("NrLinii", StringComparison.OrdinalIgnoreCase) ||
                linia.StartsWith("Nr_Linii", StringComparison.OrdinalIgnoreCase))
                    continue;
                string[] kol = linia.Split(';');
                if (kol.Length != 6 && kol.Length != 7)
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} ma niepoprawną liczbę kolumn ({kol.Length} zamiast 6 lub 7).");
                    bledy++;
                    continue;
                }
                int offset = kol.Length == 7 ? 1 : 0;
                string punktTekst = kol[offset].Trim();
                string kmTekst = kol[offset + 1].Trim().Replace(',', '.');
                string vmaxTekst = kol[offset + 2].Trim().Replace(',', '.');
                string pochTekst = kol[offset + 3].Trim().Replace(',', '.');
                string postojTekst = kol[offset + 4].Trim().ToUpper();
                string kodTekst = kol[offset + 5].Trim().ToUpper();
                if (string.IsNullOrWhiteSpace(punktTekst))
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} ma pustą nazwę punktu eksploatacyjnego.");
                    bledy++;
                }
                string[] kmCzesci = kmTekst.Split('/');
                if (kmCzesci.Length > 2 ||
                !double.TryParse(kmCzesci[0], NumberStyles.Any, CultureInfo.InvariantCulture, out double kmWjazd) ||
                (kmCzesci.Length == 2 && !double.TryParse(kmCzesci[1], NumberStyles.Any, CultureInfo.InvariantCulture, out _)))
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} ma niepoprawny format kilometrażu ('{kol[offset + 1]}').");
                    bledy++;
                }
                else
                {
                    if (wOgraniczeniu && kodTekst == "OGR" && poprzedniKm.HasValue)
                    {
                        double dlugoscOgr = Math.Abs(kmWjazd - poprzedniKm.Value);
                        if (dlugoscOgr < 0.0099)
                        {
                            raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku}: ograniczenie OGR ma długość {dlugoscOgr * 1000:F0} m (minimum to 10 m = 0.010 km).");
                            bledy++;
                        }
                        wOgraniczeniu = false;
                    }
                    else if (kodTekst == "OGR")
                    {
                        wOgraniczeniu = true;
                    }
                    poprzedniKm = kmCzesci.Length == 2
                    ? double.Parse(kmCzesci[1], CultureInfo.InvariantCulture)
                    : kmWjazd;
                }
                if (!double.TryParse(vmaxTekst, NumberStyles.Any, CultureInfo.InvariantCulture, out double vmax) || vmax <= 0)
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} ma niepoprawny format prędkości Vmax ('{kol[offset + 2]}').");
                    bledy++;
                }
                if (!string.IsNullOrEmpty(pochTekst) && !double.TryParse(pochTekst, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} ma niepoprawny format pochylenia ('{kol[offset + 3]}').");
                    bledy++;
                }
                if (postojTekst != "TAK" && postojTekst != "NIE")
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} ma niepoprawną wartość postoju ('{kol[offset + 4]}' — oczekiwano TAK lub NIE).");
                    bledy++;
                }
                string[] dozwoloneKody = { "BRAK", "PRZ_CZOLO", "TKM", "ZMIANA_LINII", "ZMIANA_LINII/TORU", "ZMIANA_LINII/TORU_UKRYJ", "TKM_ZMIANA", "TKM_ZMIANA_LINII/TORU", "OGR" };
                if (!dozwoloneKody.Contains(kodTekst))
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} zawiera nierozpoznany kod ('{kol[offset + 5]}').");
                    bledy++;
                }
            }
            if (bledy == 0)
                raport.AppendLine($"[OK] Plik {nazwaPliku} zweryfikowany poprawnie (brak błędów składni).");
        }
        private void SprawdzPlikTaboru(string sciezka, StringBuilder raport)
        {
            string nazwaPliku = Path.GetFileName(sciezka);
            if (!File.Exists(sciezka))
            {
                raport.AppendLine($"[BŁĄD] Nie znaleziono pliku taboru: {nazwaPliku}");
                return;
            }
            string[] linie = File.ReadAllLines(sciezka, Encoding.UTF8);
            int bledy = 0;
            for (int i = 0; i < linie.Length; i++)
            {
                int nrWiersza = i + 1;
                string linia = linie[i].Trim();
                if (string.IsNullOrWhiteSpace(linia) || linia.StartsWith("#")) continue;
                string[] kol = linia.Split(';');
                if (kol.Length < 16)
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} ma za mało kolumn ({kol.Length} zamiast min. 16).");
                    bledy++;
                    continue;
                }
                if (string.IsNullOrWhiteSpace(kol[0]))
                {
                    raport.AppendLine($"Wiersz {nrWiersza} w pliku {nazwaPliku} ma pustą serię pojazdu (kolumna 1).");
                    bledy++;
                    continue;
                }
                string[] nazwyMocy = { "Moc parowa (P_P)", "Moc spalinowa (P_S)", "Moc 3kV (P_3kVDC)", "Moc 25kV (P_25kVAC)" };
                bool maJakakolwiekMoc = false;
                bool bladMocy = false;
                for (int idx = 4; idx <= 7; idx++)
                {
                    string wartosc = kol[idx].Trim().Replace(',', '.');
                    if (string.IsNullOrEmpty(wartosc)) continue;
                    if (!double.TryParse(wartosc, NumberStyles.Any, CultureInfo.InvariantCulture, out double moc) || moc < 0)
                    {
                        raport.AppendLine($"Wiersz {nrWiersza} ({kol[0]}) w pliku {nazwaPliku} ma niepoprawny format liczby w polu '{nazwyMocy[idx - 4]}' ('{kol[idx]}').");
                        bledy++;
                        bladMocy = true;
                        break;
                    }
                    if (moc > 0) maJakakolwiekMoc = true;
                }
                if (bladMocy) continue;
                if (!maJakakolwiekMoc)
                {
                    raport.AppendLine($"Wiersz {nrWiersza} ({kol[0]}) w pliku {nazwaPliku} nie ma podanej żadnej mocy trakcyjnej (P_P, P_S, P_3kVDC ani P_25kVAC).");
                    bledy++;
                    continue;
                }
                string[] nazwyKolumnObowiazkowych = {
"Masa próżny (Mp)", "Masa ładowny (Mł)", "Masa tendra (Tender)",
"Długość (Dł.)", "Liczba osi (Losi)", "Osie napędne (nN)", "Vmax"
};
                for (int idx = 8; idx <= 14; idx++)
                {
                    string wartosc = kol[idx].Trim().Replace(',', '.');
                    if (string.IsNullOrEmpty(wartosc) || !double.TryParse(wartosc, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                    {
                        string nazwaKol = nazwyKolumnObowiazkowych[idx - 8];
                        raport.AppendLine($"Wiersz {nrWiersza} ({kol[0]}) w pliku {nazwaPliku} ma niepoprawny format liczby w polu '{nazwaKol}' ('{kol[idx]}').");
                        bledy++;
                        break;
                    }
                }
                string psiTekst = kol[15].Trim().Replace(',', '.');
                if (!string.IsNullOrEmpty(psiTekst) && psiTekst != "-" &&
                !double.TryParse(psiTekst, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                {
                    raport.AppendLine($"Wiersz {nrWiersza} ({kol[0]}) w pliku {nazwaPliku} ma niepoprawny format liczby w polu 'PsiA' ('{kol[15]}').");
                    bledy++;
                }
            }
            if (bledy == 0)
                raport.AppendLine($"[OK] Plik {nazwaPliku} zweryfikowany poprawnie (brak błędów składni).");
        }
        private void NadajStylWin2000WszystkimPrzyciskom(Control rodzic)
        {
            Color szaryWin2000 = Color.FromArgb(212, 208, 200);
            Font czcionkaWin2000 = new Font("Tahoma", 14.5f, FontStyle.Regular);
            foreach (Control ctrl in rodzic.Controls)
            {
                if (ctrl is Button btn && btn.Width > 50)
                {
                    btn.BackColor = szaryWin2000;
                    btn.ForeColor = Color.Black;
                    btn.Font = czcionkaWin2000;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Padding = new Padding(0);
                    bool czyWcisniety = false;
                    btn.MouseDown += (s, e) => { czyWcisniety = true; btn.Invalidate(); };
                    btn.MouseUp += (s, e) => { czyWcisniety = false; btn.Invalidate(); };
                    btn.MouseLeave += (s, e) => { czyWcisniety = false; btn.Invalidate(); };
                    btn.Paint += (s, e) =>
                    {
                        ControlPaint.DrawBorder3D(
                        e.Graphics,
                        btn.ClientRectangle,
                        czyWcisniety ? Border3DStyle.Sunken : Border3DStyle.Raised
                        );
                    };
                }
                if (ctrl.HasChildren)
                {
                    NadajStylWin2000WszystkimPrzyciskom(ctrl);
                }
            }
        }
        private Button UtworzPrzyciskOknaWin2000(string znak, Color kolorTla)
        {
            Button btn = new Button
            {
                Text = znak,
                Dock = DockStyle.Right,
                Width = 34,
                BackColor = kolorTla,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Paint += (s, e) => ControlPaint.DrawBorder3D(e.Graphics, btn.ClientRectangle, Border3DStyle.Raised);
            return btn;
        }
        private void TabGlowny_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tc = sender as TabControl;
            if (tc == null) return;
            bool aktywna = (e.Index == tc.SelectedIndex);
            Color kolorTla = aktywna ? Color.FromArgb(212, 208, 200) : Color.FromArgb(182, 178, 170);
            Color kolorTekstu = aktywna ? Color.Black : Color.FromArgb(35, 35, 35);
            using (SolidBrush pedzelTla = new SolidBrush(kolorTla))
            {
                e.Graphics.FillRectangle(pedzelTla, e.Bounds);
            }
            ControlPaint.DrawBorder3D(e.Graphics, e.Bounds, aktywna ? Border3DStyle.Raised : Border3DStyle.Etched);
            string tytul = tc.TabPages[e.Index].Text;
            Font czcionkaKarty = aktywna ? tc.Font : new Font(tc.Font, FontStyle.Regular);
            TextRenderer.DrawText(
            e.Graphics,
            tytul,
            czcionkaKarty,
            e.Bounds,
            kolorTekstu,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }
        private void SynchronizujTabele(DataGridView zrodlo, DataGridView cel)
        {
            if (blokujSynchronizacje || zrodlo == null || cel == null) return;
            blokujSynchronizacje = true;
            try
            {
                cel.Rows.Clear();
                foreach (DataGridViewRow r in zrodlo.Rows)
                {
                    if (r.IsNewRow) continue;
                    string c5 = string.IsNullOrEmpty(Komorka(r, 5)) ? "NIE" : Komorka(r, 5).ToUpper();
                    string c6 = NormalizujKodTrasy(Komorka(r, 6));
                    cel.Rows.Add(
                    Komorka(r, 0),
                    Komorka(r, 1),
                    Komorka(r, 2),
                    Komorka(r, 3),
                    Komorka(r, 4),
                    c5,
                    c6
                    );
                }
                if (cel == dgvTrasaObliczenia) OdswiezKoloryPol();
            }
            finally
            {
                blokujSynchronizacje = false;
            }
        }
        private string GenerujNazwePlikuTrasy(DataGridView dgv)
        {
            string pierwszyPunkt = "";
            string ostatniPunkt = "";
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                string nazwa = Komorka(row, 1);
                if (string.IsNullOrEmpty(pierwszyPunkt)) pierwszyPunkt = nazwa;
                ostatniPunkt = nazwa;
            }
            string czystaPocz = OczyscNazwePliku(pierwszyPunkt);
            if (string.IsNullOrEmpty(czystaPocz)) czystaPocz = "Punkt";
            string czystaKon = OczyscNazwePliku(ostatniPunkt);
            if (string.IsNullOrEmpty(czystaKon)) czystaKon = "Punkt";
            string czystyRj = txtRozkladJazdy != null ? OczyscNazwePliku(txtRozkladJazdy.Text) : "";
            string czescRj = string.IsNullOrEmpty(czystyRj) ? "" : $" {czystyRj}";
            return $"trasa {czystaPocz} - {czystaKon}{czescRj}.txt";
        }
        private string OczyscNazwePliku(string tekst)
        {
            if (string.IsNullOrWhiteSpace(tekst)) return "";
            string wynik = tekst.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
            foreach (char z in Path.GetInvalidFileNameChars()) wynik = wynik.Replace(z, '-');
            while (wynik.Contains("  ")) wynik = wynik.Replace("  ", " ");
            return wynik.Trim();
        }
        private void EksportujTraseWspolna(DataGridView zrodlo)
        {
            int ile = 0;
            foreach (DataGridViewRow r in zrodlo.Rows) if (!r.IsNewRow) ile++;
            if (ile < 2)
            {
                PokazDuzyKomunikat("Trasa musi zawierać co najmniej 2 punkty przed eksportem!", "Za mało punktów", true);
                return;
            }
            if (txtRozkladJazdy != null && string.IsNullOrWhiteSpace(txtRozkladJazdy.Text))
            {
                PokazDuzyKomunikat("Wpisz rozkład jazdy [xxxx/xxxx] przed eksportem trasy!", "Brak rozkładu jazdy", true);
                txtRozkladJazdy.Focus();
                return;
            }
            string domyslnaNazwa = GenerujNazwePlikuTrasy(zrodlo);
            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = FiltrTxt,
                DefaultExt = "txt",
                AddExtension = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                FileName = domyslnaNazwa
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string pierwszyPunkt = "";
                    string ostatniPunkt = "";
                    foreach (DataGridViewRow r in zrodlo.Rows)
                    {
                        if (r.IsNewRow) continue;
                        string nazwa = Komorka(r, 1);
                        if (string.IsNullOrEmpty(pierwszyPunkt)) pierwszyPunkt = nazwa;
                        ostatniPunkt = nazwa;
                    }
                    string tekstRj = txtRozkladJazdy != null && !string.IsNullOrWhiteSpace(txtRozkladJazdy.Text)
                    ? $" RJ {txtRozkladJazdy.Text.Trim()}"
                    : "";
                    string[] linie = new string[ile + 2];
                    linie.SetValue($"Trasa {pierwszyPunkt} - {ostatniPunkt}{tekstRj}", 0);
                    linie.SetValue("NrLinii_Tor;Punkt;Km;Vmax_kmh;Pochylenie_promile;Postoj;Kod", 1);
                    int idx = 2;
                    foreach (DataGridViewRow row in zrodlo.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string c0 = Komorka(row, 0).Replace("\r", "").Replace("\n", "");
                        string c1 = Komorka(row, 1).Replace("\r", "").Replace("\n", "");
                        string c2 = Komorka(row, 2).Replace(",", ".");
                        string c3 = Komorka(row, 3).Replace(",", ".");
                        string c4 = Komorka(row, 4).Replace(",", ".");
                        string c5 = string.IsNullOrEmpty(Komorka(row, 5)) ? "NIE" : Komorka(row, 5).ToUpper();
                        string c6 = string.IsNullOrEmpty(Komorka(row, 6)) ? "BRAK" : Komorka(row, 6).ToUpper();
                        linie.SetValue($"{c0};{c1};{c2};{c3};{c4};{c5};{c6}", idx);
                        idx++;
                    }
                    File.WriteAllLines(sfd.FileName, linie, Encoding.UTF8);
                    pelnaSciezkaAktualnejTrasy = sfd.FileName;
                    aktualnyPlikTrasy = Path.GetFileName(sfd.FileName);
                    if (lblNaglowekTrasa != null) lblNaglowekTrasa.Text = "1. Trasa: " + FormatujNazweTrasy(aktualnyPlikTrasy);
                    PokazDuzyKomunikat($"Zapisano trasę w lokalizacji:\n{sfd.FileName}", "Eksport zakończony", false);
                }
            }
        }
        private void ImportujTraseWspolna()
        {
            using (OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = FiltrTxt,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    WczytajTraseZPliku(ofd.FileName);
                }
            }
        }
        private void WczytajTraseZPliku(string sciezka)
        {
            if (!File.Exists(sciezka)) return;
            pelnaSciezkaAktualnejTrasy = sciezka;
            string nazwaBezRoz = Path.GetFileNameWithoutExtension(sciezka);
            Match dopasowanieRj = Regex.Match(nazwaBezRoz, @"\s+(\d{2,4}-\d{2,4})$");
            if (dopasowanieRj.Success && txtRozkladJazdy != null)
            {
                txtRozkladJazdy.Text = dopasowanieRj.Value.Trim().Replace("-", "/");
            }
            blokujSynchronizacje = true;
            try
            {
                dgvTrasaObliczenia.Rows.Clear();
                dgvTrasaGenerator.Rows.Clear();
                string[] linie = File.ReadAllLines(sciezka, Encoding.UTF8);
                int nrOdcinka = 1;
                foreach (string surowa in linie)
                {
                    string t = surowa.Trim();
                    if (string.IsNullOrEmpty(t) || t.StartsWith("#") ||
                    t.StartsWith("Trasa ", StringComparison.OrdinalIgnoreCase) ||
                    t.StartsWith("NrLinii", StringComparison.OrdinalIgnoreCase) ||
                    t.StartsWith("Nr_Linii", StringComparison.OrdinalIgnoreCase))
                        continue;
                    string[] cz = t.Split(';');
                    if (cz.Length >= 7)
                    {
                        string postoj = PobierzElement(cz, 5).ToUpper() == "TAK" ? "TAK" : "NIE";
                        string kod = NormalizujKodTrasy(PobierzElement(cz, 6));
                        dgvTrasaObliczenia.Rows.Add(PobierzElement(cz, 0), PobierzElement(cz, 1), PobierzElement(cz, 2), PobierzElement(cz, 3), PobierzElement(cz, 4), postoj, kod);
                        dgvTrasaGenerator.Rows.Add(PobierzElement(cz, 0), PobierzElement(cz, 1), PobierzElement(cz, 2), PobierzElement(cz, 3), PobierzElement(cz, 4), postoj, kod);
                    }
                    else if (cz.Length == 6)
                    {
                        string postoj = PobierzElement(cz, 4).ToUpper() == "TAK" ? "TAK" : "NIE";
                        string kod = NormalizujKodTrasy(PobierzElement(cz, 5));
                        string nrL = "L" + nrOdcinka;
                        dgvTrasaObliczenia.Rows.Add(nrL, PobierzElement(cz, 0), PobierzElement(cz, 1), PobierzElement(cz, 2), PobierzElement(cz, 3), postoj, kod);
                        dgvTrasaGenerator.Rows.Add(nrL, PobierzElement(cz, 0), PobierzElement(cz, 1), PobierzElement(cz, 2), PobierzElement(cz, 3), postoj, kod);
                        if (kod == "ZMIANA_LINII/TORU" || kod == "TKM_ZMIANA_LINII/TORU") nrOdcinka++;
                    }
                }
            }
            finally
            {
                blokujSynchronizacje = false;
            }
            aktualnyPlikTrasy = Path.GetFileName(sciezka);
            if (lblNaglowekTrasa != null) lblNaglowekTrasa.Text = "1. Trasa: " + FormatujNazweTrasy(aktualnyPlikTrasy);
            OdswiezKoloryPol();
        }
        private string NormalizujKodTrasy(string surowyKod)
        {
            string kod = (surowyKod ?? "").Trim().ToUpper();
            if (kod == "ZMIANA_LINII") kod = "ZMIANA_LINII/TORU";
            if (kod == "TKM_ZMIANA") kod = "TKM_ZMIANA_LINII/TORU";
            if (kod != "PRZ_CZOLO" && kod != "TKM" && kod != "ZMIANA_LINII/TORU" && kod != "ZMIANA_LINII/TORU_UKRYJ" && kod != "TKM_ZMIANA_LINII/TORU" && kod != "OGR")
                kod = "BRAK";
            return kod;
        }
        private string PobierzElement(string[] tablica, int indeks)
        {
            if (tablica == null || indeks < 0 || indeks >= tablica.Length) return "";
            object val = tablica.GetValue(indeks);
            return val != null ? val.ToString().Trim() : "";
        }
        private string Komorka(DataGridViewRow row, int indeks)
        {
            if (row == null || indeks < 0 || indeks >= row.Cells.Count) return "";
            int licznik = 0;
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (licznik == indeks) return cell.Value != null ? cell.Value.ToString().Trim() : "";
                licznik++;
            }
            return "";
        }
        private double ParsujDouble(string tekst, double domyslna)
        {
            if (string.IsNullOrWhiteSpace(tekst)) return domyslna;
            if (double.TryParse(tekst.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double wynik))
                return wynik;
            return domyslna;
        }
        private void Form1_Load(object sender, EventArgs e) { }
        private void Form1_Load_1(object sender, EventArgs e) { }
        private class PunktTrasy
        {
            public string Nazwa { get; set; }
            public double KmWjazd { get; set; }
            public double KmWyjazd { get; set; }
            public double Vmax { get; set; }
            public double? Pochylenie { get; set; }
            public bool Postoj { get; set; }
            public string Kod { get; set; }
        }
        private class PojazdTrakcyjny
        {
            public string Seria { get; set; }
            public string Typ { get; set; }
            public string TrakcjaOpory { get; set; }
            public string STA { get; set; }
            public double MocParowaKw { get; set; }
            public double MocSpalinowaKw { get; set; }
            public double Moc3kVKw { get; set; }
            public double Moc25kVKw { get; set; }
            public double MasaProznyT { get; set; }
            public double MasaLadownyT { get; set; }
            public double TenderT { get; set; }
            public double DlugoscM { get; set; }
            public double LiczbaOsi { get; set; }
            public double OsieNapedne { get; set; }
            public double VmaxKmh { get; set; }
            public double? PsiA { get; set; }
            public string RodzinaTW { get; set; }
            public string Uwagi { get; set; }
        }
        private class KategoriaPociagu
        {
            public string Opis { get; set; }
            public double OpoznienieHamowania { get; set; }
            public KategoriaPociagu(string opis, double ah)
            {
                Opis = opis;
                OpoznienieHamowania = ah;
            }
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0024)
            {
                WmGetMinMaxInfo(m.HWnd, m.LParam);
                m.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref m);
        }
        private void WmGetMinMaxInfo(IntPtr hwnd, IntPtr lParam)
        {
            MINMAXINFO mmi = (MINMAXINFO)Marshal.PtrToStructure(lParam, typeof(MINMAXINFO));
            Screen s = Screen.FromHandle(hwnd);
            Rectangle workArea = s.WorkingArea;
            Rectangle monitorArea = s.Bounds;
            mmi.ptMaxPosition.x = Math.Abs(workArea.Left - monitorArea.Left);
            mmi.ptMaxPosition.y = Math.Abs(workArea.Top - monitorArea.Top);
            mmi.ptMaxSize.x = Math.Abs(workArea.Right - workArea.Left);
            mmi.ptMaxSize.y = Math.Abs(workArea.Bottom - workArea.Top);
            Marshal.StructureToPtr(mmi, lParam, true);
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int x; public int y; }
        [StructLayout(LayoutKind.Sequential)]
        public struct MINMAXINFO
        {
            public POINT ptReserved;
            public POINT ptMaxSize;
            public POINT ptMaxPosition;
            public POINT ptMinTrackSize;
            public POINT ptMaxTrackSize;
        }
    }
}