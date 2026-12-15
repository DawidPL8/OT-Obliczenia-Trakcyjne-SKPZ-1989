using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace OTSKPZ1989_
{
    public partial class Form1 : Form
    {
        private void ZbudujSlownikKategorii()
        {
            WczytajKategorieZPliku(sciezkaRodzPoc);
        }

        private void WczytajKategorieZPliku(string sciezka)
        {
            if (!File.Exists(sciezka))
            {
                File.WriteAllLines(sciezka, new string[] {
            "skrot_rodz.poc;a_h[m/s2]",
            "E;0,50",
            "EE;1,00",
            "EJ;1,00",
            "ES;1,00",
            "EM;1,00",
            "P;0,50",
            "TKMS;0,45"
        }, Encoding.UTF8);
            }

            string[] linie = File.ReadAllLines(sciezka, Encoding.UTF8);
            KategoriaPociagu[] tymczasowa = new KategoriaPociagu[linie.Length];
            int licznik = 0;

            for (int i = 0; i < linie.Length; i++)
            {
                string linia = PobierzElement(linie, i);
                if (string.IsNullOrWhiteSpace(linia) || linia.StartsWith("#") || linia.StartsWith("skrot_rodz", StringComparison.OrdinalIgnoreCase))
                    continue;

                string[] cz = linia.Split(';');
                if (cz.Length < 2) continue;

                string skrot = PobierzElement(cz, 0);
                double ah = ParsujDouble(PobierzElement(cz, 1), 0.50);

                tymczasowa[licznik++] = new KategoriaPociagu(skrot, ah);
            }

            tablicaKategorii = new KategoriaPociagu[licznik];
            for (int i = 0; i < licznik; i++)
            {
                tablicaKategorii[i] = tymczasowa[i];
            }

            if (cmbKodPociagu != null)
            {
                string poprzedniWybor = cmbKodPociagu.SelectedItem?.ToString();
                cmbKodPociagu.Items.Clear();
                for (int i = 0; i < tablicaKategorii.Length; i++)
                {
                    cmbKodPociagu.Items.Add(tablicaKategorii[i].Opis);
                }

                if (cmbKodPociagu.Items.Count > 0)
                {
                    int idx = (poprzedniWybor != null) ? cmbKodPociagu.Items.IndexOf(poprzedniWybor) : -1;
                    cmbKodPociagu.SelectedIndex = (idx >= 0) ? idx : 0;
                }
            }
        }


        private PojazdTrakcyjny ZnajdzPojazdPoSerii(string seria)
        {
            if (string.IsNullOrWhiteSpace(seria) || tablicaTaboru == null || tablicaTaboru.Length == 0) return null;
            string szukana = seria.Trim();
            for (int i = 0; i < tablicaTaboru.Length; i++)
            {
                PojazdTrakcyjny p = (PojazdTrakcyjny)tablicaTaboru.GetValue(i);
                if (string.Equals(p.Seria, szukana, StringComparison.OrdinalIgnoreCase))
                    return p;
            }
            return null;
        }

        private void PodepnijZdarzeniaPolaPojazdu(TextBox txt, ComboBox cmbTrakcja, int numerPojazdu)
        {
            txt.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txt.AutoCompleteSource = AutoCompleteSource.CustomSource;

            Action zatwierdzPojazd = () =>
            {
            PojazdTrakcyjny p = ZnajdzPojazdPoSerii(txt.Text);
            if (p != null)
            {
                txt.Text = p.Seria;
            }
            AktualizujListeTrakcji(txt, cmbTrakcja);
            if (numerPojazdu == 1 || numerPojazdu == 2)
                    AktualizujDostepneRolePojazdow();
                else
                    AktualizujRolePojazdu3();
                OdswiezKoloryPol();
            };
            txt.TextChanged += (s, e) => OdswiezKoloryPol();
            txt.Leave += (s, e) => zatwierdzPojazd();
            txt.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    zatwierdzPojazd();
                    this.SelectNextControl(txt, true, true, true, true);
                }
            };
        }
        private void ZbudujZakladkeObliczenia(TabPage tab, Font duzaCzcionka, Font duzaCzcionkaPogrubiona)
        {
            Panel pnlGora = new Panel { Dock = DockStyle.Top, Height = 310, Padding = new Padding(8), BackColor = Color.FromArgb(212, 208, 200), AutoScroll = true };
            Label lblPrzew = new Label { Text = "Przewoźnik:", Location = new Point(12, 12), AutoSize = true, Font = duzaCzcionkaPogrubiona };
            cmbPrzewoznik = new ComboBox { Location = new Point(150, 8), Width = 380, DropDownStyle = ComboBoxStyle.DropDownList };
            Button btnOdswiezSlowniki = new Button { Text = "Odśwież tabor/przewoźnicy (.txt)", Location = new Point(550, 6), Size = new Size(320, 36), Cursor = Cursors.Hand };
            btnOdswiezSlowniki.Click += (s, e) =>
            {
                WczytajPrzewoznikowZPliku(sciezkaPrzewoznicy);
                WczytajTaborZPliku(sciezkaTabor);
                OdswiezKoloryPol();
                PokazDuzyKomunikat("Odświeżono listy z plików przewoznicy.txt oraz tabor.txt!", "Słowniki", false);
            };
            Label lblRjObliczenia = new Label
            {
                Text = "Rozkład jazdy [xxxx/xxxx]:",
                Font = duzaCzcionkaPogrubiona,
                Location = new Point(btnOdswiezSlowniki.Right + 20, btnOdswiezSlowniki.Top + 7),
                AutoSize = true
            };

            txtRozkladJazdyObliczenia = new TextBox
            {
                Font = duzaCzcionka,
                BackColor = Color.White,
                Location = new Point(1210, btnOdswiezSlowniki.Top + 3),
                Size = new Size(115, 32)
            };

            txtRozkladJazdyObliczenia.TextChanged += (s, e) =>
            {
                if (txtRozkladJazdy != null && txtRozkladJazdy.Text != txtRozkladJazdyObliczenia.Text)
                    txtRozkladJazdy.Text = txtRozkladJazdyObliczenia.Text;
            };

            

            Label lblTr1 = new Label { Text = "Trakcja:", Location = new Point(95, 102), AutoSize = true, ForeColor = Color.FromArgb(40, 70, 110) };
            cmbTrakcja1 = new ComboBox { Location = new Point(175, 98), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
            Label lblTr2 = new Label { Text = "Trakcja:", Location = new Point(375, 102), AutoSize = true, ForeColor = Color.FromArgb(40, 70, 110) };
            cmbTrakcja2 = new ComboBox { Location = new Point(455, 98), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            Label lblTr3 = new Label { Text = "Trakcja:", Location = new Point(880, 102), AutoSize = true, ForeColor = Color.FromArgb(40, 70, 110) };
            cmbTrakcja3 = new ComboBox { Location = new Point(960, 98), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            Label lblP1 = new Label { Text = "Pojazd I (Czoło):", Location = new Point(12, 58), AutoSize = true, Font = duzaCzcionkaPogrubiona };
            txtPojazd1 = new TextBox { Location = new Point(175, 54), Width = 175 };
            PodepnijZdarzeniaPolaPojazdu(txtPojazd1, cmbTrakcja1, 1);
            Label lblP2 = new Label { Text = "Pojazd II:", Location = new Point(365, 58), AutoSize = true };
            txtPojazd2 = new TextBox { Location = new Point(455, 54), Width = 165 };
            PodepnijZdarzeniaPolaPojazdu(txtPojazd2, cmbTrakcja2, 2);
            cmbRola2 = new ComboBox { Location = new Point(628, 54), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbRola2.SelectedIndexChanged += (s, e) => { AktualizujRolePojazdu3(); OdswiezKoloryPol(); };
            Label lblP3 = new Label { Text = "Pojazd III:", Location = new Point(865, 58), AutoSize = true };
            txtPojazd3 = new TextBox { Location = new Point(960, 54), Width = 165 };
            PodepnijZdarzeniaPolaPojazdu(txtPojazd3, cmbTrakcja3, 3);
            cmbRola3 = new ComboBox { Location = new Point(1133, 54), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbRola3.SelectedIndexChanged += (s, e) => OdswiezKoloryPol();
            Label lblKat = new Label { Text = "Rodz. poc.:", Location = new Point(12, 148), AutoSize = true };
            cmbKodPociagu = new ComboBox { Location = new Point(125, 144), Width = 135, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (KategoriaPociagu kp in tablicaKategorii) cmbKodPociagu.Items.Add(kp.Opis);
            if (cmbKodPociagu.Items.Count > 0) cmbKodPociagu.SelectedIndex = 0;

            Button btnImportRodzPoc = new Button
            {
                Text = "Import",
                Location = new Point(268, 142),
                Size = new Size(110, 36),
                Cursor = Cursors.Hand
            };
            btnImportRodzPoc.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = FiltrTxt, InitialDirectory = AppDomain.CurrentDomain.BaseDirectory })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string docelowyPlik = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rodzpoc.txt");
                        if (!string.Equals(Path.GetFullPath(ofd.FileName), Path.GetFullPath(docelowyPlik), StringComparison.OrdinalIgnoreCase))
                        {
                            File.Copy(ofd.FileName, docelowyPlik, true);
                        }
                        sciezkaRodzPoc = docelowyPlik;
                        WczytajKategorieZPliku(sciezkaRodzPoc);
                        PokazDuzyKomunikat($"Zaimportowano i zapamiętano rodzaje pociągów z pliku:\n{Path.GetFileName(ofd.FileName)}", "Import", false);
                    }
                }
            };

            Label lblMasa = new Label { Text = "Brutto:", Location = new Point(525, 148), AutoSize = true };
            txtMasaBrutto = new TextBox { Location = new Point(600, 144), Width = 85, Text = "" };
            txtMasaBrutto.TextChanged += (s, e) => OdswiezKoloryPol();
            Label lblDlugosc = new Label { Text = "Dług.:", Location = new Point(700, 148), AutoSize = true };
            txtDlugoscWagonow = new TextBox { Location = new Point(765, 144), Width = 85, Text = "" };
            txtDlugoscWagonow.TextChanged += (s, e) => OdswiezKoloryPol();
            Label lblTypWagonow = new Label { Text = "Wagony:", Location = new Point(865, 148), AutoSize = true };
            cmbTypWagonow = new ComboBox { Location = new Point(955, 144), Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTypWagonow.Items.AddRange(new string[] { "Pasażerskie", "Towarowe" });
            cmbTypWagonow.SelectedIndex = 0;
            cmbTypWagonow.SelectedIndexChanged += (s, e) => OdswiezKoloryPol();
            Label lblOsie = new Label { Text = "Ilość osi:", Location = new Point(1115, 148), AutoSize = true };
            txtLiczbaOsi = new TextBox { Location = new Point(1210, 144), Width = 75, Text = "" };
            txtLiczbaOsi.TextChanged += (s, e) => OdswiezKoloryPol();
            // Wiersz 4: Nr pociągu, Nr międzynarodowy, Nazwa pociągu, V Max
            Label lblNrPoc = new Label { Text = "Nr poc.:", Location = new Point(12, 193), AutoSize = true };
            txtNrPociagu = new TextBox { Location = new Point(125, 189), Width = 160, Text = "" };
            Label lblNrPocM = new Label { Text = "Nr poc. międz.:", Location = new Point(305, 193), AutoSize = true };
            txtNrPociaguM = new TextBox { Location = new Point(455, 189), Width = 165, Text = "" };
            Label lblNazwaPoc = new Label { Text = "Nazwa poc.:", Location = new Point(640, 193), AutoSize = true };
            txtNazwaPociagu = new TextBox { Location = new Point(765, 189), Width = 335, Text = "" };
            Label lblVMaxPoc = new Label { Text = "V Max:", Location = new Point(1115, 193), AutoSize = true };
            txtVMaxPociagu = new TextBox { Location = new Point(1210, 189), Width = 75, Text = "" };
            txtVMaxPociagu.TextChanged += (s, e) => OdswiezKoloryPol();
            // Wiersz 5: Uwagi (wieloliniowe pole tekstowe z paskiem przewijania)
            Label lblUwagi = new Label { Text = "Uwagi:", Location = new Point(12, 238), AutoSize = true };
            txtUwagiPociagu = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = true,
                Font = new Font("Tahoma", 12.5f, FontStyle.Regular),
                BackColor = Color.White,
                Location = new Point(125, 234),
                Size = new Size(1160, 64)
            };

            // Automatyczne dopasowanie prawej krawędzi pola Uwagi do pola V Max (niezależnie od rozdzielczości ekranu)
            pnlGora.Resize += (s, e) =>
            {
                txtUwagiPociagu.Width = Math.Max(400, pnlGora.ClientSize.Width - txtUwagiPociagu.Left - 20);
            };

            pnlGora.Controls.AddRange(new Control[] {
lblPrzew, cmbPrzewoznik, btnOdswiezSlowniki,
lblP1, txtPojazd1, lblTr1, cmbTrakcja1,
lblP2, txtPojazd2, cmbRola2, lblTr2, cmbTrakcja2,
lblP3, txtPojazd3, cmbRola3, lblTr3, cmbTrakcja3,
lblKat, cmbKodPociagu, btnImportRodzPoc, lblMasa, txtMasaBrutto, lblDlugosc, txtDlugoscWagonow,

lblTypWagonow, cmbTypWagonow, lblOsie, txtLiczbaOsi,
lblNrPoc, txtNrPociagu, lblNrPocM, txtNrPociaguM, lblNazwaPoc, txtNazwaPociagu, lblVMaxPoc, txtVMaxPociagu, lblUwagi, txtUwagiPociagu, lblRjObliczenia, txtRozkladJazdyObliczenia
});
            Panel pnlDol = new Panel { Dock = DockStyle.Bottom, Height = 58, Padding = new Padding(8), BackColor = Color.FromArgb(212, 208, 200) };
            lblPodsumowanie = new Label { Text = "", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = duzaCzcionkaPogrubiona };
            Button btnEksportWynikow = new Button { Text = "Eksportuj wyniki (.txt)", Dock = DockStyle.Right, Width = 225, Cursor = Cursors.Hand };
            btnEksportWynikow.Click += BtnEksportWynikow_Click;
            btnOblicz = new Button
            {
                Text = "Oblicz czasy",
                Dock = DockStyle.Right,
                Width = 175,
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 15.0f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOblicz.Click += BtnOblicz_Click;
            pnlDol.Controls.Add(lblPodsumowanie);
            pnlDol.Controls.Add(btnEksportWynikow);
            pnlDol.Controls.Add(btnOblicz);
            SplitContainer splitSrodek = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterWidth = 6 };
            splitSrodek.BackColor = Color.FromArgb(212, 208, 200);
            splitSrodek.SplitterMoved += (s, e) => { if (dgvTrasaObliczenia != null) dgvTrasaObliczenia.Focus(); };
            Panel pnlNarzedziaTrasy = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 4, 8, 4),
                BackColor = Color.FromArgb(212, 208, 200)
            };
            lblNaglowekTrasa = new Label { Text = "1. Trasa: " + FormatujNazweTrasy(aktualnyPlikTrasy), Location = new Point(10, 9), AutoSize = true, Font = duzaCzcionkaPogrubiona };
            Button btnZapiszTrase = new Button { Text = "Eksportuj trasę (.txt)", Dock = DockStyle.Right, Width = 215, Cursor = Cursors.Hand };
            btnZapiszTrase.Click += (s, e) => EksportujTraseWspolna(dgvTrasaObliczenia);
            Button btnWczytajTrase = new Button { Text = "Importuj trasę (.txt)", Dock = DockStyle.Right, Width = 215, Cursor = Cursors.Hand };
            btnWczytajTrase.Click += (s, e) => ImportujTraseWspolna();
            pnlNarzedziaTrasy.Controls.Add(lblNaglowekTrasa);
            pnlNarzedziaTrasy.Controls.Add(btnWczytajTrase);
            pnlNarzedziaTrasy.Controls.Add(btnZapiszTrase);
            dgvTrasaObliczenia = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                ColumnHeadersHeight = 38
            };
            dgvTrasaObliczenia.RowTemplate.Height = 32;
            dgvTrasaObliczenia.DefaultCellStyle.Font = duzaCzcionka;
            dgvTrasaObliczenia.ColumnHeadersDefaultCellStyle.Font = duzaCzcionkaPogrubiona;
            dgvTrasaObliczenia.CellValueChanged += (s, e) => { OdswiezKoloryPol(); SynchronizujTabele(dgvTrasaObliczenia, dgvTrasaGenerator); };
            dgvTrasaObliczenia.RowsAdded += (s, e) => OdswiezKoloryPol();
            dgvTrasaObliczenia.RowsRemoved += (s, e) => SynchronizujTabele(dgvTrasaObliczenia, dgvTrasaGenerator);
            dgvTrasaObliczenia.Columns.Add(new DataGridViewTextBoxColumn { Name = "NrLinii", HeaderText = "NrLinii_Tor", FillWeight = 70 });
            dgvTrasaObliczenia.Columns.Add(new DataGridViewTextBoxColumn { Name = "Punkt", HeaderText = "Punkt eksploatacyjny", FillWeight = 150 });
            dgvTrasaObliczenia.Columns.Add("Km", "Kilometraż [km]");
            dgvTrasaObliczenia.Columns.Add("Vmax", "V drog. [km/h]");
            dgvTrasaObliczenia.Columns.Add("Pochylenie", "Pochylenie [‰]");
            dgvTrasaObliczenia.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "Postoj",
                HeaderText = "Postój",
                FillWeight = 52,
                DataSource = new string[] { "TAK", "NIE" }
            });
            dgvTrasaObliczenia.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "Kod",
                HeaderText = "KOD",
                FillWeight = 218,
                DropDownWidth = 340,
                DataSource = new string[] { "BRAK", "PRZ_CZOLO", "TKM", "ZMIANA_LINII/TORU", "ZMIANA_LINII/TORU_UKRYJ", "TKM_ZMIANA_LINII/TORU", "OGR" }
            });
            splitSrodek.Panel1.Controls.Add(dgvTrasaObliczenia);
            splitSrodek.Panel1.Controls.Add(pnlNarzedziaTrasy);
            Label lblNaglowekWyniki = new Label { Text = "2. Wyniki obliczeń trakcyjnych:", Dock = DockStyle.Top, Height = 34, Padding = new Padding(10, 4, 0, 0), Font = duzaCzcionkaPogrubiona, BackColor = Color.FromArgb(212, 208, 200) };
            dgvWyniki = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(250, 252, 255),
                ColumnHeadersHeight = 38
            };
            dgvWyniki.RowTemplate.Height = 32;
            dgvWyniki.DefaultCellStyle.Font = duzaCzcionka;
            dgvWyniki.ColumnHeadersDefaultCellStyle.Font = duzaCzcionkaPogrubiona;
            dgvWyniki.Columns.Add("Odcinek", "Odcinek");
            dgvWyniki.Columns.Add("VSymulacja", "V symulacja [km/h]");
            dgvWyniki.Columns.Add("CzasJazdy", "Czas jazdy [min]");
            splitSrodek.Panel2.Controls.Add(dgvWyniki);
            splitSrodek.Panel2.Controls.Add(lblNaglowekWyniki);
            tab.Controls.Add(splitSrodek);
            tab.Controls.Add(pnlGora);
            tab.Controls.Add(pnlDol);
            this.Shown += (s, e) =>
            {
                if (this.ClientSize.Height < 650)
                {
                    pnlGora.Height = 200;
                }
                if (splitSrodek.Height > 150) splitSrodek.SplitterDistance = splitSrodek.Height / 2;
                OdswiezKoloryPol();
            };

        }
        private void OtworzPlikInstrukcji(string nazwaPliku)
        {
            string pelnaSciezka = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nazwaPliku);
            if (File.Exists(pelnaSciezka)) Process.Start(new ProcessStartInfo(pelnaSciezka) { UseShellExecute = true });
            else PokazDuzyKomunikat($"Nie znaleziono pliku {nazwaPliku} w folderze programu.", "Brak pliku", true);
        }
        private void OdswiezKoloryPol()
        {
            Color kolorMorski = Color.FromArgb(0, 175, 175);
            Color kolorBialy = Color.White;
            Color kolorBlad = Color.FromArgb(255, 190, 190);
            if (txtPojazd1 != null)
            {
                bool poprawny1 = (ZnajdzPojazdPoSerii(txtPojazd1.Text) != null);
                txtPojazd1.BackColor = poprawny1 ? kolorBialy : kolorBlad;
            }
            if (txtMasaBrutto != null) txtMasaBrutto.BackColor = string.IsNullOrWhiteSpace(txtMasaBrutto.Text) ? kolorMorski : kolorBialy;
            if (txtDlugoscWagonow != null) txtDlugoscWagonow.BackColor = string.IsNullOrWhiteSpace(txtDlugoscWagonow.Text) ? kolorMorski : kolorBialy;
            if (txtVMaxPociagu != null)
            {
                if (string.IsNullOrWhiteSpace(txtVMaxPociagu.Text))
                    txtVMaxPociagu.BackColor = kolorMorski;
                else
                    txtVMaxPociagu.BackColor = (ParsujDouble(txtVMaxPociagu.Text, 0) > 0) ? kolorBialy : kolorBlad;
            }

            if (cmbTypWagonow != null && txtLiczbaOsi != null)
            {
                bool czyPasazerskie = (cmbTypWagonow.SelectedItem != null && cmbTypWagonow.SelectedItem.ToString() == "Pasażerskie");
                txtLiczbaOsi.Enabled = czyPasazerskie;
                if (!czyPasazerskie)
                {
                    if (!string.IsNullOrEmpty(txtLiczbaOsi.Text)) txtLiczbaOsi.Clear();
                    txtLiczbaOsi.BackColor = Color.FromArgb(185, 182, 175);
                }
                else
                {
                    txtLiczbaOsi.BackColor = string.IsNullOrWhiteSpace(txtLiczbaOsi.Text) ? kolorMorski : kolorBialy;
                }
            }

            if (cmbRola2 != null && txtPojazd2 != null)
            {
                bool aktywny2 = (cmbRola2.SelectedItem != null && cmbRola2.SelectedItem.ToString() != "Brak");
                bool wpisany2 = !string.IsNullOrWhiteSpace(txtPojazd2.Text);
                bool poprawny2 = (ZnajdzPojazdPoSerii(txtPojazd2.Text) != null);
                if (wpisany2 && !poprawny2)
                    txtPojazd2.BackColor = kolorBlad;
                else
                    txtPojazd2.BackColor = aktywny2 ? kolorBialy : kolorMorski;
                cmbRola2.BackColor = aktywny2 ? kolorBialy : kolorMorski;
                cmbTrakcja2.BackColor = aktywny2 ? kolorBialy : kolorMorski;
            }
            if (cmbRola3 != null && txtPojazd3 != null)
            {
                bool aktywny3 = (cmbRola3.SelectedItem != null && cmbRola3.SelectedItem.ToString() != "Brak");
                bool wpisany3 = !string.IsNullOrWhiteSpace(txtPojazd3.Text);
                bool poprawny3 = (ZnajdzPojazdPoSerii(txtPojazd3.Text) != null);
                if (wpisany3 && !poprawny3)
                    txtPojazd3.BackColor = kolorBlad;
                else
                    txtPojazd3.BackColor = aktywny3 ? kolorBialy : kolorMorski;
                cmbRola3.BackColor = aktywny3 ? kolorBialy : kolorMorski;
                cmbTrakcja3.BackColor = aktywny3 ? kolorBialy : kolorMorski;
            }
            if (dgvTrasaObliczenia != null)
            {
                foreach (DataGridViewRow row in dgvTrasaObliczenia.Rows)
                {
                    if (row.IsNewRow) continue;
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.ColumnIndex == 0 || cell.ColumnIndex == 4) { cell.Style.BackColor = kolorBialy; continue; }
                        string val = cell.Value != null ? cell.Value.ToString().Trim() : "";
                        cell.Style.BackColor = string.IsNullOrEmpty(val) ? kolorMorski : kolorBialy;
                    }
                }
            }
        }
        private void AktualizujListeTrakcji(TextBox txtPojazd, ComboBox cmbTrakcja)
        {
            string poprzedniaTrakcja = cmbTrakcja.SelectedItem != null ? cmbTrakcja.SelectedItem.ToString() : null;
            cmbTrakcja.Items.Clear();
            PojazdTrakcyjny p = ZnajdzPojazdPoSerii(txtPojazd.Text);
            if (p == null) return;
            if (p.MocParowaKw > 0) cmbTrakcja.Items.Add("Parowa");
            if (p.MocSpalinowaKw > 0) cmbTrakcja.Items.Add("Spalinowa");
            if (p.Moc3kVKw > 0) cmbTrakcja.Items.Add("3 kV DC");
            if (p.Moc25kVKw > 0) cmbTrakcja.Items.Add("25 kV AC");
            if (cmbTrakcja.Items.Count == 0) cmbTrakcja.Items.Add("Spalinowa");
            int idx = (poprzedniaTrakcja != null) ? cmbTrakcja.Items.IndexOf(poprzedniaTrakcja) : -1;
            cmbTrakcja.SelectedIndex = (idx >= 0) ? idx : 0;
        }
        private PojazdTrakcyjny PobierzPojazdZPola(TextBox txt) => ZnajdzPojazdPoSerii(txt.Text);
        private bool CzyParowoz(TextBox txtPojazd, ComboBox cmbTrakcja)
        {
            if (cmbTrakcja.SelectedItem != null && cmbTrakcja.SelectedItem.ToString() == "Parowa") return true;
            PojazdTrakcyjny p = PobierzPojazdZPola(txtPojazd);
            return p != null && (p.TrakcjaOpory == "P" || p.STA == "P");
        }
        private bool CzyKompatybilneDoTrakcjiWielokrotnej(PojazdTrakcyjny p1, PojazdTrakcyjny p2)
        {
            if (p1 == null || p2 == null || p1.Typ != p2.Typ) return false;
            if (string.Equals(p1.Seria, p2.Seria, StringComparison.OrdinalIgnoreCase)) return true;
            if (!string.IsNullOrEmpty(p1.RodzinaTW) && p1.RodzinaTW == p2.RodzinaTW) return true;
            if (p1.Typ == "ZT")
            {
                string s1 = p1.Seria.ToUpper(), s2 = p2.Seria.ToUpper();
                bool rEn57_1 = (s1 == "EN57" || s1 == "EN71" || s1 == "ED72" || s1 == "EW58" || s1 == "EW60");
                bool rEn57_2 = (s2 == "EN57" || s2 == "EN71" || s2 == "ED72" || s2 == "EW58" || s2 == "EW60");
                if (rEn57_1 && rEn57_2) return true;
                bool r810_1 = (s1 == "810" || s1 == "830" || s1 == "842");
                bool r810_2 = (s2 == "810" || s2 == "830" || s2 == "842");
                if (r810_1 && r810_2) return true;
            }
            return false;
        }
        private void AktualizujDostepneRolePojazdow()
        {
            PojazdTrakcyjny p1 = PobierzPojazdZPola(txtPojazd1);
            PojazdTrakcyjny p2 = PobierzPojazdZPola(txtPojazd2);
            string poprz = cmbRola2.SelectedItem != null ? cmbRola2.SelectedItem.ToString() : "Brak";
            bool par = CzyParowoz(txtPojazd1, cmbTrakcja1) || CzyParowoz(txtPojazd2, cmbTrakcja2);
            bool zt = (p1 != null && p1.Typ == "ZT") || (p2 != null && p2.Typ == "ZT");
            cmbRola2.Items.Clear();
            cmbRola2.Items.Add("Brak");
            if (!par && CzyKompatybilneDoTrakcjiWielokrotnej(p1, p2)) cmbRola2.Items.Add("Trakcja wielokrotna");
            if (!zt) { cmbRola2.Items.Add("Doprzęg"); cmbRola2.Items.Add("Popychacz"); }
            else if (p1 != null && p1.Typ == "LOK" && p2 != null && p2.Typ == "ZT") cmbRola2.Items.Add("Doprzęg");
            int idx = cmbRola2.Items.IndexOf(poprz);
            cmbRola2.SelectedIndex = (idx >= 0) ? idx : 0;
            AktualizujRolePojazdu3();
        }
        private void AktualizujRolePojazdu3()
        {
            PojazdTrakcyjny p1 = PobierzPojazdZPola(txtPojazd1);
            PojazdTrakcyjny p3 = PobierzPojazdZPola(txtPojazd3);
            string rola2 = cmbRola2.SelectedItem != null ? cmbRola2.SelectedItem.ToString() : "Brak";
            string poprz = cmbRola3.SelectedItem != null ? cmbRola3.SelectedItem.ToString() : "Brak";
            bool par = CzyParowoz(txtPojazd1, cmbTrakcja1) || CzyParowoz(txtPojazd2, cmbTrakcja2) || CzyParowoz(txtPojazd3, cmbTrakcja3);
            bool zt = (p1 != null && p1.Typ == "ZT") || (p3 != null && p3.Typ == "ZT");
            cmbRola3.Items.Clear();
            cmbRola3.Items.Add("Brak");
            if (par) { if (!zt) { if (rola2 != "Popychacz") cmbRola3.Items.Add("Doprzęg"); cmbRola3.Items.Add("Popychacz"); } }
            else if (zt) { if ((rola2 == "Trakcja wielokrotna" || rola2 == "Brak") && CzyKompatybilneDoTrakcjiWielokrotnej(p1, p3)) cmbRola3.Items.Add("Trakcja wielokrotna"); }
            else { if ((rola2 == "Trakcja wielokrotna" || rola2 == "Brak") && CzyKompatybilneDoTrakcjiWielokrotnej(p1, p3)) cmbRola3.Items.Add("Trakcja wielokrotna"); cmbRola3.Items.Add("Popychacz"); }
            int idx = cmbRola3.Items.IndexOf(poprz);
            cmbRola3.SelectedIndex = (idx >= 0) ? idx : 0;
        }
        private void UtworzDomyslnePlikiJesliBrak(bool tylkoTrasa)
        {
            if (!File.Exists(sciezkaPrzewoznicy))
            {
                File.WriteAllLines(sciezkaPrzewoznicy, new string[] {
"# Lista przewoznikow / zarzadow kolejowych w Polsce do 1989 roku",
"PKP", "PMP-PW (Koleje Piaskowe)", "KP - Hutnictwo", "KP - Górnictwo i Energetyka", "KP - Chemia i Petrochemia", "Wojsko Polskie", "Inne bocznice zakładowe"
}, Encoding.UTF8);
            }
            if (!File.Exists(sciezkaTabor))
            {
                File.WriteAllLines(sciezkaTabor, new string[] {
"# Seria;Typ(LOK/ZT);Opory(E/S/P/Klasyczne/Nowoczesne/HS/HS+);STA(T/N/P);P_Parowa;P_Spalinowa;P_3kV;P_25kV;Masa_Prozny_t;Masa_Ladowny_t;Tender_t;Dlugosc_m;L_osi;N_napednych;Vmax_kmh;PsiA",
"ST44;LOK;S;N;;1472;;;116.5;116.5;0;18;6;6;100;"
}, Encoding.UTF8);
            }
            if (tylkoTrasa || !File.Exists(sciezkaTrasa))
            {
                File.WriteAllLines(sciezkaTrasa, new string[] {
"# Nr_Linii;Punkt;Km;Vmax_kmh;Pochylenie_promile;Postoj;Kod",
"201;Bydgoszcz Wschód Tow.;21.250;80;;TAK;BRAK",
"201;Bydgoszcz Leśna (POGP);24.178;80;3.2;NIE;BRAK",
"201;Maksymilianowo (ST);33.472;80;6.1;NIE;BRAK",
"201;Serock (ST);50.306;80;4.6;NIE;BRAK",
"201;Wierzchucin (ST);71.349;80;4.5;NIE;BRAK",
"201;Lipowa Tucholska (ST);94.370;80;3.7;NIE;BRAK",
"201;Bąk (ST);116.699;80;4.1;NIE;BRAK",
"201/211;Kościerzyna (ST - zmiana linii 201/211);137.322/69.320;80;5.1;NIE;ZMIANA_LINII/TORU",
"211;Lipusz (ST - linia 211);52.612;80;9.1;TAK;BRAK"
}, Encoding.UTF8);
            }
        }
        private void WczytajPrzewoznikowZPliku(string sciezka)
        {
            cmbPrzewoznik.Items.Clear();
            if (!File.Exists(sciezka)) return;
            foreach (string l in File.ReadAllLines(sciezka, Encoding.UTF8))
            {
                string t = l.Trim();
                if (!string.IsNullOrWhiteSpace(t) && !t.StartsWith("#")) cmbPrzewoznik.Items.Add(t);
            }
            if (cmbPrzewoznik.Items.Count > 0) cmbPrzewoznik.SelectedIndex = 0;
        }
        private void WczytajTaborZPliku(string sciezka)
        {
            if (!File.Exists(sciezka)) return;
            string[] linie = File.ReadAllLines(sciezka, Encoding.UTF8);
            PojazdTrakcyjny[] temp = new PojazdTrakcyjny[linie.Length];
            int licznik = 0;
            foreach (string l in linie)
            {
                string t = l.Trim();
                if (string.IsNullOrWhiteSpace(t) || t.StartsWith("#")) continue;
                string[] cz = t.Split(';');
                if (cz.Length < 15) continue;
                PojazdTrakcyjny p = new PojazdTrakcyjny
                {
                    Seria = PobierzElement(cz, 0),
                    Typ = PobierzElement(cz, 1).ToUpper(),
                    TrakcjaOpory = PobierzElement(cz, 2).ToUpper(),
                    STA = PobierzElement(cz, 3).ToUpper(),
                    MocParowaKw = ParsujDouble(PobierzElement(cz, 4), 0),
                    MocSpalinowaKw = ParsujDouble(PobierzElement(cz, 5), 0),
                    Moc3kVKw = ParsujDouble(PobierzElement(cz, 6), 0),
                    Moc25kVKw = ParsujDouble(PobierzElement(cz, 7), 0),
                    MasaProznyT = ParsujDouble(PobierzElement(cz, 8), 116.5),
                    MasaLadownyT = ParsujDouble(PobierzElement(cz, 9), 116.5),
                    TenderT = ParsujDouble(PobierzElement(cz, 10), 0),
                    DlugoscM = ParsujDouble(PobierzElement(cz, 11), 18),
                    LiczbaOsi = ParsujDouble(PobierzElement(cz, 12), 6),
                    OsieNapedne = ParsujDouble(PobierzElement(cz, 13), 6),
                    VmaxKmh = ParsujDouble(PobierzElement(cz, 14), 100),
                    PsiA = string.IsNullOrWhiteSpace(PobierzElement(cz, 15)) ? (double?)null : ParsujDouble(PobierzElement(cz, 15), 0.33),
                    RodzinaTW = (cz.Length > 16) ? PobierzElement(cz, 16).ToUpper() : "",
                    Uwagi = (cz.Length > 17) ? PobierzElement(cz, 17) : ""
                };
                temp.SetValue(p, licznik++);
            }
            tablicaTaboru = new PojazdTrakcyjny[licznik];
            AutoCompleteStringCollection zrodloPodpowiedzi = new AutoCompleteStringCollection();
            for (int i = 0; i < licznik; i++)
            {
                PojazdTrakcyjny poj = (PojazdTrakcyjny)temp.GetValue(i);
                tablicaTaboru.SetValue(poj, i);
                zrodloPodpowiedzi.Add(poj.Seria);
            }
            txtPojazd1.AutoCompleteCustomSource = zrodloPodpowiedzi;
            txtPojazd2.AutoCompleteCustomSource = zrodloPodpowiedzi;
            txtPojazd3.AutoCompleteCustomSource = zrodloPodpowiedzi;
            if (licznik > 0)
            {
                PojazdTrakcyjny pierwszy = (PojazdTrakcyjny)tablicaTaboru.GetValue(0);
                if (ZnajdzPojazdPoSerii(txtPojazd1.Text) == null)
                    txtPojazd1.Text = pierwszy.Seria;
                AktualizujListeTrakcji(txtPojazd1, cmbTrakcja1);
                AktualizujListeTrakcji(txtPojazd2, cmbTrakcja2);
                AktualizujListeTrakcji(txtPojazd3, cmbTrakcja3);
                AktualizujDostepneRolePojazdow();
            }
        }
        private string FormatujNazweTrasy(string sciezkaLubNazwa)
        {
            string nazwa = Path.GetFileName(sciezkaLubNazwa);
            if (nazwa.StartsWith("trasa ", StringComparison.OrdinalIgnoreCase)) nazwa = nazwa.Substring(6).Trim();
            return nazwa;
        }
        private string PobierzKodKategorii3Litery()
        {
            if (cmbKodPociagu.SelectedItem == null) return "";
            return cmbKodPociagu.SelectedItem.ToString().Trim();
        }

        private string FormatujPojazdyDoEksportu()
        {
            PojazdTrakcyjny p1 = ZnajdzPojazdPoSerii(txtPojazd1.Text);
            if (p1 == null) return "";
            PojazdTrakcyjny p2 = (cmbRola2.SelectedIndex > 0) ? ZnajdzPojazdPoSerii(txtPojazd2.Text) : null;
            PojazdTrakcyjny p3 = (cmbRola3.SelectedIndex > 0) ? ZnajdzPojazdPoSerii(txtPojazd3.Text) : null;
            string[] serie = new string[3];
            int ile = 0;
            if (p1 != null && !string.IsNullOrWhiteSpace(p1.Seria)) { serie[ile] = p1.Seria.Trim(); ile++; }
            if (p2 != null && !string.IsNullOrWhiteSpace(p2.Seria)) { serie[ile] = p2.Seria.Trim(); ile++; }
            if (p3 != null && !string.IsNullOrWhiteSpace(p3.Seria)) { serie[ile] = p3.Seria.Trim(); ile++; }
            if (ile == 0) return "";
            if (ile == 1) return serie[0];
            if (ile == 2)
            {
                if (string.Equals(serie[0], serie[1], StringComparison.OrdinalIgnoreCase))
                    return "2" + serie[0];
                return serie[0] + "," + serie[1];
            }
            bool s01 = string.Equals(serie[0], serie[1], StringComparison.OrdinalIgnoreCase);
            bool s12 = string.Equals(serie[1], serie[2], StringComparison.OrdinalIgnoreCase);
            if (s01 && s12) return "3" + serie[0];
            if (s01) return "2" + serie[0] + "," + serie[2];
            if (s12) return serie[0] + ",2" + serie[1];
            return serie[0] + "," + serie[1] + "," + serie[2];
        }
        private string ZbudujNaglowekPociaguDoPliku()
        {
            string rodz = PobierzKodKategorii3Litery();
            string nrPoc = txtNrPociagu != null ? txtNrPociagu.Text.Trim() : "";
            string nrPocM = txtNrPociaguM != null ? txtNrPociaguM.Text.Trim() : "";
            string nazwa = txtNazwaPociagu != null ? txtNazwaPociagu.Text.Trim() : "";
            string vmaxTekst = txtVMaxPociagu != null ? txtVMaxPociagu.Text.Trim() : "";
            string pojazdyTekst = FormatujPojazdyDoEksportu();
            string bruttoTekst = txtMasaBrutto.Text.Trim();
            string dlugoscTekst = txtDlugoscWagonow.Text.Trim();
            StringBuilder sb = new StringBuilder();
            sb.Append(rodz);
            if (!string.IsNullOrEmpty(nrPoc)) sb.Append("_").Append(nrPoc);
            if (!string.IsNullOrEmpty(nrPocM)) sb.Append("_").Append(nrPocM);
            if (!string.IsNullOrEmpty(nazwa)) sb.Append("_").Append(nazwa);
            if (!string.IsNullOrEmpty(pojazdyTekst)) sb.Append("_").Append(pojazdyTekst);
            sb.Append("-").Append(bruttoTekst).Append("t_").Append(dlugoscTekst).Append("m");
            if (!string.IsNullOrEmpty(vmaxTekst)) sb.Append("_").Append(vmaxTekst).Append("km/h");
            return sb.ToString();
        }
        private void BtnEksportWynikow_Click(object sender, EventArgs e)
        {
            if (dgvWyniki.Rows.Count == 0)
            {
                PokazDuzyKomunikat("Najpierw kliknij Oblicz, aby wygenerować wyniki.", "Brak wyników", true);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRozkladJazdyObliczenia.Text))
            {
                PokazDuzyKomunikat("Wpisz rozkład jazdy [xxxx/xxxx] przed eksportem wyników!", "Brak rozkładu jazdy", true);
                txtRozkladJazdyObliczenia.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNrPociagu.Text))
            {
                PokazDuzyKomunikat("Wpisz numer pociągu (Nr poc.) przed eksportem wyników!", "Brak numeru pociągu", true);
                txtNrPociagu.Focus();
                return;
            }
            string naglowekPociagu = ZbudujNaglowekPociaguDoPliku();
            string uwagi = txtUwagiPociagu != null ? txtUwagiPociagu.Text.Trim().Replace("\r", " ").Replace("\n", " ") : "";
            string liniaPierwsza = string.IsNullOrWhiteSpace(uwagi) ? naglowekPociagu : $"{naglowekPociagu}_Uwagi: {uwagi}";


            string kodPoc = cmbKodPociagu.Text.Trim();
            string nrPoc = txtNrPociagu.Text.Trim();
            string oznaczeniePociagu = string.IsNullOrEmpty(kodPoc) ? nrPoc : $"{kodPoc}_{nrPoc}";

            string pierwszyPunkt = "";
            string ostatniPunkt = "";
            foreach (DataGridViewRow r in dgvTrasaObliczenia.Rows)
            {
                if (r.IsNewRow) continue;
                string nazwa = Komorka(r, 1);
                if (string.IsNullOrEmpty(pierwszyPunkt)) pierwszyPunkt = nazwa;
                ostatniPunkt = nazwa;
            }

            string rjTekst = txtRozkladJazdyObliczenia != null && !string.IsNullOrWhiteSpace(txtRozkladJazdyObliczenia.Text)
                ? $" RJ {OczyscNazwePliku(txtRozkladJazdyObliczenia.Text)}"
                : "";

            string czystaRelacja = $"{OczyscNazwePliku(pierwszyPunkt)} - {OczyscNazwePliku(ostatniPunkt)}";
            string domyslnaNazwaPliku = OczyscNazwePliku($"Czasy jazdy pociągu {oznaczeniePociagu} relacji {czystaRelacja}{rjTekst}") + ".txt";

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = FiltrTxt, FileName = domyslnaNazwaPliku, InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string[] linie = new string[dgvWyniki.Rows.Count + 3];
                    linie.SetValue(liniaPierwsza, 0);
                    linie.SetValue($"Przewoźnik: {cmbPrzewoznik.Text}", 1);
                    linie.SetValue("Odcinek;V_symulacja_kmh;Czas_jazdy_min", 2);
                    for (int i = 0; i < dgvWyniki.Rows.Count; i++)
                    {
                        DataGridViewRow row = dgvWyniki.Rows[i];
                        linie.SetValue($"{Komorka(row, 0)};{Komorka(row, 1)};{Komorka(row, 2)}", i + 3);
                    }
                    File.WriteAllLines(sfd.FileName, linie, Encoding.UTF8);
                    PokazDuzyKomunikat("Wyeksportowano wyniki do pliku .txt!", "Eksport", false);
                }
            }

        }
        
        private double MasaAktywnaPojazdu(PojazdTrakcyjny p, KategoriaPociagu kat)
        {
            if (p == null) return 0.0;
            if (p.Typ == "ZT" && kat != null)
            {
                string s = kat.Opis.Trim().ToUpper();
                if (s == "SDJ" || s == "SPJ" || s == "SJ" || s == "LJ" ||
                    s == "SDM" || s == "SPM" || s == "SM" || s == "LM")
                {
                    return p.MasaProznyT;
                }
            }
            return p.MasaLadownyT;
        }

        private double PobierzAktywnaMocKw(PojazdTrakcyjny p, string wybranaTrakcja)
        {
            if (p == null) return 0.0;
            if (wybranaTrakcja == "Parowa") return p.MocParowaKw;
            if (wybranaTrakcja == "Spalinowa") return p.MocSpalinowaKw;
            if (wybranaTrakcja == "3 kV DC") return p.Moc3kVKw;
            if (wybranaTrakcja == "25 kV AC") return p.Moc25kVKw;
            return p.MocSpalinowaKw > 0 ? p.MocSpalinowaKw : (p.Moc3kVKw > 0 ? p.Moc3kVKw : (p.Moc25kVKw > 0 ? p.Moc25kVKw : p.MocParowaKw));
        }
        private bool ParsujKilometraz(string tekst, out double kmWjazd, out double kmWyjazd)
        {
            kmWjazd = double.NaN; kmWyjazd = double.NaN;
            if (string.IsNullOrWhiteSpace(tekst)) return false;
            string[] cz = tekst.Split('/');
            kmWjazd = ParsujDouble(PobierzElement(cz, 0), double.NaN);
            if (double.IsNaN(kmWjazd)) return false;
            kmWyjazd = (cz.Length > 1 && !string.IsNullOrWhiteSpace(PobierzElement(cz, 1))) ? ParsujDouble(PobierzElement(cz, 1), kmWjazd) : kmWjazd;
            return true;
        }
        private void BtnOblicz_Click(object sender, EventArgs e)
        {
            if (tablicaTaboru.Length == 0) return;
           
            PojazdTrakcyjny p1 = ZnajdzPojazdPoSerii(txtPojazd1.Text);
            if (p1 == null)
            {
                PokazDuzyKomunikat($"Nieznana seria pojazdu I: „{txtPojazd1.Text}”. Wpisz poprawną serię z bazy tabor.txt!", "Błąd taboru", true);
                txtPojazd1.Focus();
                return;
            }
            PojazdTrakcyjny p2 = null;
            if (cmbRola2.SelectedIndex > 0)
            {
                p2 = ZnajdzPojazdPoSerii(txtPojazd2.Text);
                if (p2 == null)
                {
                    PokazDuzyKomunikat($"Nieznana seria pojazdu II: „{txtPojazd2.Text}”. Wpisz poprawną serię lub ustaw rolę na Brak!", "Błąd taboru", true);
                    txtPojazd2.Focus();
                    return;
                }
            }
            PojazdTrakcyjny p3 = null;
            if (cmbRola3.SelectedIndex > 0)
            {
                p3 = ZnajdzPojazdPoSerii(txtPojazd3.Text);
                if (p3 == null)
                {
                    PokazDuzyKomunikat($"Nieznana seria pojazdu III: „{txtPojazd3.Text}”. Wpisz poprawną serię lub ustaw rolę na Brak!", "Błąd taboru", true);
                    txtPojazd3.Focus();
                    return;
                }
            }

            double vMaxZOkna = ParsujDouble(txtVMaxPociagu.Text, 0);
            if (vMaxZOkna <= 0)
            {
                PokazDuzyKomunikat("Wpisz prędkość maksymalną pociągu w polu V Max", "Brak V Max pociągu", true);
                txtVMaxPociagu.Focus();
                return;
            }

            dgvWyniki.Rows.Clear();
            string trakcja1 = cmbTrakcja1.SelectedItem != null ? cmbTrakcja1.SelectedItem.ToString() : "Spalinowa";
            string trakcja2 = cmbTrakcja2.SelectedItem != null ? cmbTrakcja2.SelectedItem.ToString() : "Spalinowa";
            string trakcja3 = cmbTrakcja3.SelectedItem != null ? cmbTrakcja3.SelectedItem.ToString() : "Spalinowa";
            double wsp2 = (cmbRola2.SelectedItem != null && cmbRola2.SelectedItem.ToString() == "Trakcja wielokrotna") ? 1.0 : 0.90;
            double wsp3 = (cmbRola3.SelectedItem != null && cmbRola3.SelectedItem.ToString() == "Trakcja wielokrotna") ? 1.0 : 0.90;
            KategoriaPociagu kat = (KategoriaPociagu)tablicaKategorii.GetValue(cmbKodPociagu.SelectedIndex);
            double dlugoscWagonowM = Math.Max(0.0, ParsujDouble(txtDlugoscWagonow.Text, 0));
            double calkowitaDlugoscM = dlugoscWagonowM + p1.DlugoscM + (p2 != null ? p2.DlugoscM : 0.0) + (p3 != null ? p3.DlugoscM : 0.0);
            double masaWagonowT = Math.Max(0.0, ParsujDouble(txtMasaBrutto.Text, 0));
            double masaPojazdowT = (MasaAktywnaPojazdu(p1, kat) + p1.TenderT) + (p2 != null ? MasaAktywnaPojazdu(p2, kat) + p2.TenderT : 0.0) + (p3 != null ? MasaAktywnaPojazdu(p3, kat) + p3.TenderT : 0.0);
            double masaCalkowitaT = masaWagonowT + masaPojazdowT;
            double masaCalkowitaKg = masaCalkowitaT * 1000.0;
            bool wagonyTowarowe = (cmbTypWagonow.SelectedItem != null && cmbTypWagonow.SelectedItem.ToString() == "Towarowe");
            double liczbaOsiWagonow = Math.Max(0, ParsujDouble(txtLiczbaOsi.Text, 0));
            double naciskOsiT = (masaWagonowT > 0 && liczbaOsiWagonow > 0) ? (masaWagonowT / liczbaOsiWagonow) : 16.0;

            double vMaxPociaguKmh = p1.VmaxKmh;
            if (p2 != null && p2.VmaxKmh < vMaxPociaguKmh) vMaxPociaguKmh = p2.VmaxKmh;
            if (p3 != null && p3.VmaxKmh < vMaxPociaguKmh) vMaxPociaguKmh = p3.VmaxKmh;
            if (vMaxZOkna < vMaxPociaguKmh) vMaxPociaguKmh = vMaxZOkna;

            int maxWierszy = dgvTrasaObliczenia.Rows.Count;
            PunktTrasy[] tempPunkty = new PunktTrasy[maxWierszy];
            int ilePunktow = 0;
            for (int r = 0; r < maxWierszy; r++)
            {
                DataGridViewRow row = dgvTrasaObliczenia.Rows[r];
                if (row.IsNewRow) continue;
                string nazwa = Komorka(row, 1);
                if (string.IsNullOrEmpty(nazwa)) nazwa = "Punkt";
                if (!ParsujKilometraz(Komorka(row, 2), out double kmWjazd, out double kmWyjazd)) continue;
                double vmax = ParsujDouble(Komorka(row, 3), 80);
                string pochTekst = Komorka(row, 4);
                double? poch = string.IsNullOrWhiteSpace(pochTekst) ? (double?)null : ParsujDouble(pochTekst, 0);
                bool postoj = (Komorka(row, 5).ToUpper() == "TAK");
                string kod = Komorka(row, 6).ToUpper();
                if (string.IsNullOrEmpty(kod)) kod = "BRAK";
                tempPunkty.SetValue(new PunktTrasy { Nazwa = nazwa, KmWjazd = kmWjazd, KmWyjazd = kmWyjazd, Vmax = vmax, Pochylenie = poch, Postoj = postoj, Kod = kod }, ilePunktow++);
            }
            if (ilePunktow < 2)
            {
                PokazDuzyKomunikat("Wprowadź co najmniej 2 punkty trasy.", "Błąd danych", true);
                return;
            }
            double aktualnePochylenie = 0.0;
            for (int p = ilePunktow - 1; p >= 0; p--)
            {
                PunktTrasy pt = (PunktTrasy)tempPunkty.GetValue(p);
                if (pt.Pochylenie.HasValue) aktualnePochylenie = pt.Pochylenie.Value;
                else pt.Pochylenie = aktualnePochylenie;
            }
            double[] dystansNarastajacyM = new double[ilePunktow];
            for (int p = 1; p < ilePunktow; p++)
            {
                PunktTrasy ptAkt = (PunktTrasy)tempPunkty.GetValue(p);
                PunktTrasy ptPoprz = (PunktTrasy)tempPunkty.GetValue(p - 1);
                double dlugoscOdcinkaM = Math.Abs(ptAkt.KmWjazd - ptPoprz.KmWyjazd) * 1000.0;
                double poprzNarast = (double)dystansNarastajacyM.GetValue(p - 1);
                dystansNarastajacyM.SetValue(poprzNarast + dlugoscOdcinkaM, p);
            }
            double ds = 10.0;
            double dystansCalkowityM = (double)dystansNarastajacyM.GetValue(ilePunktow - 1);
            if (dystansCalkowityM <= 0)
            {
                PokazDuzyKomunikat("Całkowita długość trasy musi być większa od zera.", "Błąd danych", true);
                return;
            }
            int liczbaKrokow = (int)Math.Ceiling(dystansCalkowityM / ds);
            double[] vLimitMs = new double[liczbaKrokow + 1];
            double[] pochylenieKrok = new double[liczbaKrokow];
            int[] indeksPunktu = new int[ilePunktow];
            for (int p = 0; p < ilePunktow; p++)
            {
                double distM = (double)dystansNarastajacyM.GetValue(p);
                int idx = (int)Math.Round(distM / ds);
                indeksPunktu.SetValue(idx > liczbaKrokow ? liczbaKrokow : idx, p);
            }
            for (int p = 0; p < ilePunktow - 1; p++)
            {
                int start = (int)indeksPunktu.GetValue(p), koniec = (int)indeksPunktu.GetValue(p + 1);
                PunktTrasy ptNast = (PunktTrasy)tempPunkty.GetValue(p + 1);
                double vDrog = Math.Min(ptNast.Vmax, vMaxPociaguKmh);
                double poch = ptNast.Pochylenie.Value;
                for (int i = start; i < koniec; i++)
                {
                    pochylenieKrok.SetValue(poch, i);
                    vLimitMs.SetValue(vDrog / 3.6, i);
                }
            }
            vLimitMs.SetValue((double)vLimitMs.GetValue(liczbaKrokow - 1), liczbaKrokow);
            ((PunktTrasy)tempPunkty.GetValue(0)).Postoj = true;
            ((PunktTrasy)tempPunkty.GetValue(ilePunktow - 1)).Postoj = true;
            // 1. ZMIANA_LINII/TORU oraz TKM_ZMIANA_LINII/TORU: ograniczenie 40 km/h na wyjeździe ZA stacją (długość składu + 38 m)
            int krokiZmianyLinii = (int)Math.Ceiling((calkowitaDlugoscM + 38.0) / ds);
            double vBokRozjazdowMs = Math.Min(40.0, vMaxPociaguKmh) / 3.6;
            for (int p = 0; p < ilePunktow - 1; p++)
            {
                PunktTrasy pt = (PunktTrasy)tempPunkty.GetValue(p);
                if (pt.Kod == "ZMIANA_LINII/TORU" || pt.Kod == "ZMIANA_LINII/TORU_UKRYJ" || pt.Kod == "TKM_ZMIANA_LINII/TORU")
                {
                    int idxStacji = (int)indeksPunktu.GetValue(p);
                    int doKroku = Math.Min(liczbaKrokow, idxStacji + krokiZmianyLinii);
                    for (int i = idxStacji; i < doKroku; i++)
                    {
                        if (vBokRozjazdowMs < (double)vLimitMs.GetValue(i)) vLimitMs.SetValue(vBokRozjazdowMs, i);
                    }
                }
            }
            // 2. OGR vs PRZ_CZOLO:
            int krokiCalkowitejDlugosci = (int)Math.Ceiling(calkowitaDlugoscM / ds);
            double[] vLimitZUwzglSkladuMs = (double[])vLimitMs.Clone();
            for (int p = 0; p < ilePunktow - 2; p++)
            {
                PunktTrasy ptPoczOgr = (PunktTrasy)tempPunkty.GetValue(p);
                PunktTrasy ptKoniecOgr = (PunktTrasy)tempPunkty.GetValue(p + 1);
                PunktTrasy ptKolejny = (PunktTrasy)tempPunkty.GetValue(p + 2);
                if (ptPoczOgr.Kod == "PRZ_CZOLO" || ptKoniecOgr.Kod == "PRZ_CZOLO") continue;
                if (ptKoniecOgr.Kod == "ZMIANA_LINII/TORU" || ptKoniecOgr.Kod == "ZMIANA_LINII/TORU_UKRYJ" || ptKoniecOgr.Kod == "TKM_ZMIANA_LINII/TORU") continue;
                double vPrzedMs = Math.Min(ptKoniecOgr.Vmax, vMaxPociaguKmh) / 3.6;
                double vPoMs = Math.Min(ptKolejny.Vmax, vMaxPociaguKmh) / 3.6;
                if (vPoMs > vPrzedMs)
                {
                    int koniec = (int)indeksPunktu.GetValue(p + 1);
                    int koniecZaciagniecia = Math.Min(liczbaKrokow, koniec + krokiCalkowitejDlugosci);
                    for (int i = koniec; i < koniecZaciagniecia; i++)
                    {
                        if (vPrzedMs < (double)vLimitZUwzglSkladuMs.GetValue(i)) vLimitZUwzglSkladuMs.SetValue(vPrzedMs, i);
                    }
                }
            }
            vLimitMs = vLimitZUwzglSkladuMs;
            for (int p = 0; p < ilePunktow; p++)
            {
                if (((PunktTrasy)tempPunkty.GetValue(p)).Postoj) vLimitMs.SetValue(0.0, (int)indeksPunktu.GetValue(p));
            }
            double ah = kat.OpoznienieHamowania;
            for (int i = liczbaKrokow - 1; i >= 0; i--)
            {
                double vNast = (double)vLimitMs.GetValue(i + 1);
                double vAkt = (double)vLimitMs.GetValue(i);
                double vMaxZHamowania = Math.Sqrt(vNast * vNast + 2.0 * ah * ds);
                if (vMaxZHamowania < vAkt) vLimitMs.SetValue(vMaxZHamowania, i);
            }
            double g = 9.80665;
            double[] vBazoweMs = (double[])vLimitMs.Clone();
            for (int i = 0; i < liczbaKrokow; i++)
            {
                double vMs = (double)vBazoweMs.GetValue(i), vKmh = vMs * 3.6;
                double silaN = ObliczSilePojazdu(p1, kat, trakcja1, vMs, vKmh, 1.0) + (p2 != null ? ObliczSilePojazdu(p2, kat, trakcja2, vMs, vKmh, wsp2) : 0.0) + (p3 != null ? ObliczSilePojazdu(p3, kat, trakcja3, vMs, vKmh, wsp3) : 0.0);
                double oporN = ObliczOporPojazdu(p1, kat, trakcja1, vKmh) + (p2 != null ? ObliczOporPojazdu(p2, kat, trakcja2, vKmh) : 0.0) + (p3 != null ? ObliczOporPojazdu(p3, kat, trakcja3, vKmh) : 0.0);
                double oporWagN = masaWagonowT > 0 ? (wagonyTowarowe ? (0.9 + 1.4 * Math.Pow(vKmh / 100.0, 2)) * masaWagonowT * g : (1.5 + (vKmh * vKmh) / (2000.0 * naciskOsiT)) * masaWagonowT * g) : 0.0;
                double pochKroku = (double)pochylenieKrok.GetValue(i);
                double a = (silaN - (oporN + oporWagN + masaCalkowitaT * g * pochKroku)) / masaCalkowitaKg;
                double vNastMs = Math.Sqrt(Math.Max(0.0, vMs * vMs + 2.0 * a * ds));
                double vLimNast = (double)vLimitMs.GetValue(i + 1);
                if (vNastMs < 0.45 && vLimNast > 1.0)
                {
                    PokazDuzyKomunikat($"Pociąg o masie całkowitej {masaCalkowitaT:0.0} t jest za ciężki na wzniesieniu {pochKroku} ‰!", "Przeciążenie składu", true);
                    return;
                }
                vBazoweMs.SetValue(Math.Min(vNastMs, vLimNast), i + 1);
            }
            double[] maxVNaOdcinkuKmh = new double[ilePunktow - 1];
            for (int p = 0; p < ilePunktow - 1; p++)
            {
                int start = (int)indeksPunktu.GetValue(p);
                int koniecDoPostoju = (int)indeksPunktu.GetValue(ilePunktow - 1);
                for (int k = p + 1; k < ilePunktow; k++)
                {
                    if (((PunktTrasy)tempPunkty.GetValue(k)).Postoj)
                    {
                        koniecDoPostoju = (int)indeksPunktu.GetValue(k);
                        break;
                    }
                }
                double maxV = 0.0;
                for (int i = start; i <= koniecDoPostoju; i++)
                {
                    double vk = (double)vBazoweMs.GetValue(i) * 3.6;
                    if (vk > maxV) maxV = vk;
                }
                maxVNaOdcinkuKmh.SetValue(maxV, p);
            }
            // 3. TKM oraz TKM_ZMIANA_LINII/TORU:
            double[] vRzeczMs = (double[])vLimitMs.Clone();
            double[] czasKrokuS = new double[liczbaKrokow];
            bool tkmOczekujeNaWykonanie = false;
            bool tkmFazaHamowania = false;
            double tkmCelHamowaniaMs = 0.0;
            int aktualnyOdcinekIdx = -1;
            bool[] odcinekWykonanoTkm = new bool[ilePunktow - 1];
            for (int i = 0; i < liczbaKrokow; i++)
            {
                int odcIdx = 0;
                for (int p = 0; p < ilePunktow - 1; p++)
                {
                    if (i >= (int)indeksPunktu.GetValue(p) && i < (int)indeksPunktu.GetValue(p + 1)) { odcIdx = p; break; }
                }
                if (odcIdx != aktualnyOdcinekIdx)
                {
                    aktualnyOdcinekIdx = odcIdx;
                    PunktTrasy ptS = (PunktTrasy)tempPunkty.GetValue(odcIdx);
                    if (ptS.Postoj)
                    {
                        tkmFazaHamowania = false;
                        tkmOczekujeNaWykonanie = (ptS.Kod == "TKM" || ptS.Kod == "TKM_ZMIANA_LINII/TORU");
                    }
                }
                double vMs = (double)vRzeczMs.GetValue(i), vKmh = vMs * 3.6;
                double silaN = ObliczSilePojazdu(p1, kat, trakcja1, vMs, vKmh, 1.0) + (p2 != null ? ObliczSilePojazdu(p2, kat, trakcja2, vMs, vKmh, wsp2) : 0.0) + (p3 != null ? ObliczSilePojazdu(p3, kat, trakcja3, vMs, vKmh, wsp3) : 0.0);
                double oporN = ObliczOporPojazdu(p1, kat, trakcja1, vKmh) + (p2 != null ? ObliczOporPojazdu(p2, kat, trakcja2, vKmh) : 0.0) + (p3 != null ? ObliczOporPojazdu(p3, kat, trakcja3, vKmh) : 0.0);
                double oporWagN = masaWagonowT > 0 ? (wagonyTowarowe ? (0.9 + 1.4 * Math.Pow(vKmh / 100.0, 2)) * masaWagonowT * g : (1.5 + (vKmh * vKmh) / (2000.0 * naciskOsiT)) * masaWagonowT * g) : 0.0;
                double pochKroku = (double)pochylenieKrok.GetValue(i);
                double a = (silaN - (oporN + oporWagN + masaCalkowitaT * g * pochKroku)) / masaCalkowitaKg;
                double vLimNast = (double)vLimitMs.GetValue(i + 1);
                double vNastMs = Math.Min(Math.Sqrt(Math.Max(0.0, vMs * vMs + 2.0 * a * ds)), vLimNast);
                if (tkmOczekujeNaWykonanie)
                {
                    double vAktualnyLimitKmh = (double)vLimitMs.GetValue(i) * 3.6;
                    double maxVOdc = (double)maxVNaOdcinkuKmh.GetValue(aktualnyOdcinekIdx);
                    double vProgKmh = Math.Min(Math.Min(60.0, vAktualnyLimitKmh), maxVOdc);
                    if (!tkmFazaHamowania && vProgKmh > 10.0 && vKmh >= vProgKmh - 0.5)
                    {
                        tkmFazaHamowania = true;
                        tkmCelHamowaniaMs = ((vKmh >= 59.5) ? 30.0 : (vKmh / 2.0)) / 3.6;
                    }
                    if (tkmFazaHamowania)
                    {
                        vNastMs = Math.Min(Math.Sqrt(Math.Max(0.0, vMs * vMs - 2.0 * ah * ds)), vLimNast);
                        if (vNastMs <= tkmCelHamowaniaMs)
                        {
                            vNastMs = Math.Min(tkmCelHamowaniaMs, vLimNast);
                            tkmFazaHamowania = false;
                            tkmOczekujeNaWykonanie = false;
                            odcinekWykonanoTkm.SetValue(true, aktualnyOdcinekIdx);
                        }
                    }
                }
                vRzeczMs.SetValue(vNastMs, i + 1);
                czasKrokuS.SetValue(ds / Math.Max(0.5, (vMs + vNastMs) / 2.0), i);
            }
            int startGrupyIdx = 0;
            double sumaCzasuS = 0.0, maxVGrupy = 0.0;
            bool byloTkm = false;
            for (int p = 0; p < ilePunktow - 1; p++)
            {
                int start = (int)indeksPunktu.GetValue(p);
                int koniec = (int)indeksPunktu.GetValue(p + 1);
                for (int i = start; i < koniec; i++)
                {
                    double dt = (double)czasKrokuS.GetValue(i);
                    sumaCzasuS += dt;
                    double vk = (double)vRzeczMs.GetValue(i) * 3.6;
                    if (vk > maxVGrupy) maxVGrupy = vk;
                }
                if ((bool)odcinekWykonanoTkm.GetValue(p)) byloTkm = true;
                PunktTrasy ptNast = (PunktTrasy)tempPunkty.GetValue(p + 1);
                if ((ptNast.Kod != "OGR" && ptNast.Kod != "PRZ_CZOLO" && ptNast.Kod != "ZMIANA_LINII/TORU_UKRYJ") || p == ilePunktow - 2)
                {
                    PunktTrasy ptStart = (PunktTrasy)tempPunkty.GetValue(startGrupyIdx);
                    string opis = byloTkm ? $"{ptStart.Nazwa} -> {ptNast.Nazwa} [TKM]" : $"{ptStart.Nazwa} -> {ptNast.Nazwa}";
                    dgvWyniki.Rows.Add(opis, Math.Round(maxVGrupy, 0).ToString("0"), Math.Round(sumaCzasuS / 60.0, 1).ToString("0.0"));
                    startGrupyIdx = p + 1; sumaCzasuS = 0.0; maxVGrupy = 0.0; byloTkm = false;
                }
            }
        }
        private double ObliczSilePojazdu(PojazdTrakcyjny p, KategoriaPociagu kat, string wybranaTrakcja, double vMs, double vKmh, double wspolczynnikSily)
{
    double g = 9.80665;
    double masaPojazdu = MasaAktywnaPojazdu(p, kat);
    double masaNapednaT = (p.LiczbaOsi > 0) ? (p.OsieNapedne / p.LiczbaOsi) * masaPojazdu : masaPojazdu;
    double mocW = PobierzAktywnaMocKw(p, wybranaTrakcja) * 1000.0;
    double silaKoncowaN = 0.0;
    if (p.STA == "P" || wybranaTrakcja == "Parowa")
    {
        double fPrzyczN = masaNapednaT * g * Math.Max(0.05, 0.25 - 0.0071 * Math.Sqrt(Math.Max(0.0, vKmh))) * 1000.0;
        silaKoncowaN = Math.Min(fPrzyczN, (vMs < 1.0) ? fPrzyczN : (mocW / vMs));
    }
    else if (p.STA == "T" && p.PsiA.HasValue)
    {
        double fMaxN = masaNapednaT * g * p.PsiA.Value * 1000.0;
        double vBazMs = (fMaxN > 0) ? (mocW / fMaxN) : 0.0;
        silaKoncowaN = (vMs <= vBazMs) ? fMaxN : (mocW / vMs);
    }
    else
    {
        double fPrzyczN = masaNapednaT * g * (0.33 / (1.0 + 0.0288 * vMs)) * 1000.0;
        silaKoncowaN = Math.Min(fPrzyczN, (vMs < 1.0) ? fPrzyczN : (mocW / vMs));
    }
    return silaKoncowaN * wspolczynnikSily;
}
private double ObliczOporPojazdu(PojazdTrakcyjny p, KategoriaPociagu kat, string wybranaTrakcja, double vKmh)
{
    double g = 9.80665, a = 1.6, b = 0.011, c = 0.00035;
    double masaPojazdu = MasaAktywnaPojazdu(p, kat);
    if (p.Typ == "ZT")
    {
        if (p.TrakcjaOpory == "KLASYCZNE" || p.TrakcjaOpory == "ZT_KLAS") { a = 2.0; b = 0.01; c = 0.0005; }
        else if (p.TrakcjaOpory == "NOWOCZESNE" || p.TrakcjaOpory == "ZT_NOW") { a = 1.5; b = 0.005; c = 0.0002; }
        else if (p.TrakcjaOpory == "HS" || p.TrakcjaOpory == "ZT_HS") { a = 1.2; b = 0.004; c = 0.00011; }
        else if (p.TrakcjaOpory == "HS+" || p.TrakcjaOpory == "ZT_HSP") { a = 1.1; b = 0.003; c = 0.000085; }
        return (a + b * vKmh + c * vKmh * vKmh) * g * masaPojazdu;
    }
    if (p.TrakcjaOpory == "E" || wybranaTrakcja == "3 kV DC" || wybranaTrakcja == "25 kV AC") { a = 2.4; b = 0.0; c = 0.00035; }
    else if (p.TrakcjaOpory == "P" || wybranaTrakcja == "Parowa") { a = 4.5; b = 0.03; c = 0.002; }
    return (a + b * vKmh + c * vKmh * vKmh) * g * (masaPojazdu + p.TenderT);
}
}
}