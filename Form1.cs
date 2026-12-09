using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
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

        private void ZbudujInterfejs()
        {
            Font duzaCzcionka = new Font("Tahoma", 13.5f);
            Font duzaCzcionkaPogrubiona = new Font("Tahoma", 13.5f, FontStyle.Bold);
            Color szaryWin2000 = Color.FromArgb(212, 208, 200);


            this.Text = "OTSKPZ1989+ - Obliczenia Trakcyjne i Generator Tras";
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1280, 650);
            this.BackColor = szaryWin2000;
            this.Padding = new Padding(3);
            this.Font = duzaCzcionka;
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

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
                if (this.Icon != null)
                {
                    e.Graphics.DrawIcon(this.Icon, new Rectangle(8, 6, 24, 24));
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
                        this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
                        this.WindowState = (this.WindowState == FormWindowState.Maximized) ? FormWindowState.Normal : FormWindowState.Maximized;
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
            btnMaksymalizuj.Click += (s, e) =>
            {
                this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
                this.WindowState = (this.WindowState == FormWindowState.Maximized) ? FormWindowState.Normal : FormWindowState.Maximized;
            };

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
                ItemSize = new Size(210, 38)
            };
            tabGlowny.DrawItem += TabGlowny_DrawItem;

            TabPage tabObliczenia = new TabPage("Obliczenia") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            TabPage tabTrasa = new TabPage("Trasa") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            TabPage tabTabor = new TabPage("Tabor") { Font = duzaCzcionka, BackColor = szaryWin2000 };

            ZbudujZakladkeObliczenia(tabObliczenia, duzaCzcionka, duzaCzcionkaPogrubiona);
            ZbudujZakladkeTrasa(tabTrasa, duzaCzcionka, duzaCzcionkaPogrubiona);
            ZbudujZakladkeTabor(tabTabor, duzaCzcionka, duzaCzcionkaPogrubiona);

            tabGlowny.TabPages.Add(tabObliczenia);
            tabGlowny.TabPages.Add(tabTrasa);
            tabGlowny.TabPages.Add(tabTabor);
            TabPage tabWzory = new TabPage("Wzory") { Font = duzaCzcionka, BackColor = szaryWin2000 };
            tabGlowny.TabPages.Add(tabWzory);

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
                    tabGlowny.SelectedIndex = 0;
                }
            };


            this.Controls.Add(tabGlowny);
            this.Controls.Add(pnlTytulWin2000);
            NadajStylWin2000WszystkimPrzyciskom(this);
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
            Color kolorTla = aktywna ? Color.FromArgb(212, 208, 200) : Color.FromArgb(155, 155, 155);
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
                    string[] linie = new string[ile + 1];
                    linie.SetValue("# Nr_Linii;Punkt;Km;Vmax_kmh;Pochylenie_promile;Postoj;Kod", 0);
                    int idx = 1;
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
                    if (string.IsNullOrEmpty(t) || t.StartsWith("#")) continue;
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

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

    }
}