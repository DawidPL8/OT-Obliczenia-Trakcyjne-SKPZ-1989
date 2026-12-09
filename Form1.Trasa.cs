using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
namespace OTSKPZ1989_
{
    public partial class Form1 : Form
    {
        private class WierszTrasyGenerator
        {
            public string Linia { get; set; }
            public string Punkt { get; set; }
            public string Km { get; set; }
            public string Vmax { get; set; }
            public string Pochylenie { get; set; }
            public string Postoj { get; set; }
            public string Kod { get; set; }
        }

        private void ZbudujZakladkeTrasa(TabPage tab, Font duzaCzcionka, Font duzaCzcionkaPogrubiona)
        {
            Panel pnlGoraRj = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(212, 208, 200),
                Padding = new Padding(10, 6, 10, 6)
            };

            Label lblRj = new Label
            {
                Text = "Wpisz rozkład jazdy [xxxx/xxxx]:",
                Location = new Point(15, 11),
                AutoSize = true,
                Font = duzaCzcionkaPogrubiona,
                ForeColor = Color.FromArgb(20, 50, 90)
            };

            txtRozkladJazdy = new TextBox
            {
                Location = new Point(345, 8),
                Width = 190,
                Font = duzaCzcionkaPogrubiona
            };

            Label lblRjInfo = new Label
            {
                Location = new Point(550, 13),
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Italic),
                ForeColor = Color.DimGray
            };

            pnlGoraRj.Controls.AddRange(new Control[] { lblRj, txtRozkladJazdy, lblRjInfo });

            GroupBox grpPunkt = new GroupBox
            {
                Text = "1. Dodaj punkt eksploatacyjny (stację, przystanek, zmianę linii)",
                Dock = DockStyle.Top,
                Height = 150,
                Font = duzaCzcionkaPogrubiona,
                Padding = new Padding(10)
            };

            Label lblLinia = new Label { Text = "NrLinii_Tor:", Location = new Point(15, 34), AutoSize = true, Font = duzaCzcionka };
            txtNrLinii = new TextBox { Location = new Point(15, 64), Width = 100, Text = "201", Font = duzaCzcionka };

            Label lblNazwa = new Label { Text = "Nazwa punktu:", Location = new Point(130, 34), AutoSize = true, Font = duzaCzcionka };
            txtPunkt = new TextBox { Location = new Point(130, 64), Width = 265, Font = duzaCzcionka };


            Label lblKm = new Label { Text = "Km osi:", Location = new Point(405, 34), AutoSize = true, Font = duzaCzcionka };
            txtKm = new TextBox { Location = new Point(405, 64), Width = 175, Font = duzaCzcionka };

            Label lblV = new Label { Text = "V drog. [km/h]:", Location = new Point(590, 34), AutoSize = true, Font = duzaCzcionka };
            txtVmax = new TextBox { Location = new Point(590, 64), Width = 140, Text = "80", Font = duzaCzcionka };

            Label lblPoch = new Label { Text = "Pochylenie [‰]:", Location = new Point(740, 34), AutoSize = true, Font = duzaCzcionka };
            txtPochylenie = new TextBox { Location = new Point(740, 64), Width = 140, Font = duzaCzcionka };

            Label lblPostoj = new Label { Text = "Postój:", Location = new Point(890, 34), AutoSize = true, Font = duzaCzcionka };
            cmbPostoj = new ComboBox { Location = new Point(890, 64), Width = 90, DropDownStyle = ComboBoxStyle.DropDownList, Font = duzaCzcionka };
            cmbPostoj.Items.AddRange(new string[] { "NIE", "TAK" });
            cmbPostoj.SelectedIndex = 0;

            Label lblKod = new Label { Text = "Kod specjalny:", Location = new Point(990, 34), AutoSize = true, Font = duzaCzcionka };
            cmbKod = new ComboBox { Location = new Point(990, 64), Width = 265, DropDownStyle = ComboBoxStyle.DropDownList, Font = duzaCzcionka };
            cmbKod.Items.AddRange(new string[] { "BRAK", "PRZ_CZOLO", "TKM", "ZMIANA_LINII/TORU", "ZMIANA_LINII/TORU_UKRYJ", "TKM_ZMIANA_LINII/TORU", "OGR" });

            cmbKod.SelectedIndex = 0;

            Button btnDodajPunkt = new Button
            {
                Text = "+ Dodaj punkt",
                Location = new Point(1268, 60),
                Size = new Size(205, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = duzaCzcionkaPogrubiona,
                Cursor = Cursors.Hand
            };
            btnDodajPunkt.Click += BtnDodajPunkt_Click;
            Button btnObjasnieniaSkrotow = new Button
            {
                Text = "Objaśnienia skrótów za nazwą punktu eksploatacyjnego",
                Location = new Point(15, 104),
                Size = new Size(565, 34),
                BackColor = Color.FromArgb(230, 236, 242),
                ForeColor = Color.FromArgb(10, 36, 106),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnObjasnieniaSkrotow.Click += (s, e) => OtworzObjasnieniaSkrotow();


            grpPunkt.Controls.AddRange(new Control[] {
             lblLinia, txtNrLinii, lblNazwa, txtPunkt, lblKm, txtKm, lblV, txtVmax,
             lblPoch, txtPochylenie, lblPostoj, cmbPostoj, lblKod, cmbKod, btnDodajPunkt, btnObjasnieniaSkrotow
         });


            GroupBox grpOgr = new GroupBox
            {
                Text = "2. Wpisz ograniczenie prędkości",
                Dock = DockStyle.Top,
                Height = 115,
                Font = duzaCzcionkaPogrubiona,
                BackColor = Color.FromArgb(212, 208, 200)
            };

            Label lblOgrLinia = new Label { Text = "NrLinii_Tor:", Location = new Point(15, 32), AutoSize = true, Font = duzaCzcionka };
            txtOgrLinia = new TextBox { Location = new Point(15, 62), Width = 100, Text = "201", Font = duzaCzcionka };

            Label lblOgrOd = new Label { Text = "od km:", Location = new Point(125, 32), AutoSize = true, Font = duzaCzcionka };
            txtOgrOdKm = new TextBox { Location = new Point(125, 62), Width = 105, Font = duzaCzcionka };

            Label lblOgrDo = new Label { Text = "do km:", Location = new Point(240, 32), AutoSize = true, Font = duzaCzcionka };
            txtOgrDoKm = new TextBox { Location = new Point(240, 62), Width = 105, Font = duzaCzcionka };

            Label lblOgrAktV = new Label { Text = "V przed ogr. [km/h]:", Location = new Point(355, 32), AutoSize = true, Font = duzaCzcionka };
            txtOgrAktualneV = new TextBox { Location = new Point(355, 62), Width = 165, Text = "80", Font = duzaCzcionka };

            Label lblOgrV = new Label { Text = "V ograniczenia [km/h]:", Location = new Point(530, 32), AutoSize = true, Font = duzaCzcionka };
            txtOgrVmax = new TextBox { Location = new Point(530, 62), Width = 180, Text = "60", Font = duzaCzcionka };

            Button btnDodajOgr = new Button
            {
                Text = "Wstaw ograniczenie (OGR)",
                Location = new Point(720, 58),
                Size = new Size(340, 40),
                BackColor = Color.FromArgb(220, 110, 20),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = duzaCzcionkaPogrubiona,
                Cursor = Cursors.Hand
            };

            btnDodajOgr.Click += BtnDodajOgr_Click;

            Button btnPochyleniaBrak = new Button
            {
                Text = "Pochylenia brakujące szlak lub odcinek",
                Location = new Point(1035, 58),
                Size = new Size(440, 40),
                BackColor = Color.FromArgb(230, 236, 242),
                ForeColor = Color.FromArgb(10, 36, 106),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPochyleniaBrak.Click += (s, e) =>
            {
                string sciezka = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pochyleniabrak.txt");
                if (File.Exists(sciezka))
                {
                    Process.Start(new ProcessStartInfo(sciezka) { UseShellExecute = true });
                }
                else
                {
                    PokazDuzyKomunikat($"Nie znaleziono pliku:\n{sciezka}", "Brak pliku", true);
                }
            };

            grpOgr.Controls.AddRange(new Control[] {
    lblOgrLinia, txtOgrLinia, lblOgrOd, txtOgrOdKm, lblOgrDo, txtOgrDoKm,
    lblOgrAktV, txtOgrAktualneV, lblOgrV, txtOgrVmax, btnDodajOgr, btnPochyleniaBrak
});


            Panel pnlDol = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                Padding = new Padding(8),
                BackColor = Color.FromArgb(212, 208, 200)
            };

            Button btnPrzesunGora = new Button { Text = "▲ Góra", Location = new Point(10, 10), Size = new Size(105, 42), Font = duzaCzcionka, Cursor = Cursors.Hand };
            btnPrzesunGora.Click += (s, e) => PrzesunWiersz(-1);

            Button btnPrzesunDol = new Button { Text = "▼ Dół", Location = new Point(121, 10), Size = new Size(105, 42), Font = duzaCzcionka, Cursor = Cursors.Hand };
            btnPrzesunDol.Click += (s, e) => PrzesunWiersz(1);

            Button btnUsunWiersz = new Button { Text = "Usuń wiersz", Location = new Point(234, 10), Size = new Size(135, 42), Font = duzaCzcionka, Cursor = Cursors.Hand };
            btnUsunWiersz.Click += BtnUsunWiersz_Click;

            Button btnWyczysc = new Button { Text = "Wyczyść wszystko", Location = new Point(377, 10), Size = new Size(180, 42), Font = duzaCzcionka, Cursor = Cursors.Hand };
            btnWyczysc.Click += (s, e) =>
            {
                dgvTrasaGenerator.Rows.Clear();
                SynchronizujTabele(dgvTrasaGenerator, dgvTrasaObliczenia);
            };

            Button btnTrasaPowrot = new Button
            {
                Text = "⇄ Trasa powrót",
                Location = new Point(567, 10),
                Size = new Size(185, 42),
                BackColor = Color.FromArgb(110, 60, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = duzaCzcionkaPogrubiona,
                Cursor = Cursors.Hand
            };
            btnTrasaPowrot.Click += BtnTrasaPowrot_Click;

            Button btnEksportujTxt = new Button
            {
                Text = "Eksportuj trasę (.txt)",
                Dock = DockStyle.Right,
                Width = 245,
                BackColor = Color.FromArgb(30, 140, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = duzaCzcionkaPogrubiona,
                Cursor = Cursors.Hand
            };
            btnEksportujTxt.Click += (s, e) => EksportujTraseWspolna(dgvTrasaGenerator);

            Panel pnlOdstepDol = new Panel { Dock = DockStyle.Right, Width = 10 };

            Button btnWczytajTxt = new Button
            {
                Text = "Importuj trasę (.txt)",
                Dock = DockStyle.Right,
                Width = 215,
                Font = duzaCzcionka,
                Cursor = Cursors.Hand
            };
            btnWczytajTxt.Click += (s, e) => ImportujTraseWspolna();

            pnlDol.Controls.Add(btnPrzesunGora);
            pnlDol.Controls.Add(btnPrzesunDol);
            pnlDol.Controls.Add(btnUsunWiersz);
            pnlDol.Controls.Add(btnWyczysc);
            pnlDol.Controls.Add(btnTrasaPowrot);
            pnlDol.Controls.Add(btnWczytajTxt);
            pnlDol.Controls.Add(pnlOdstepDol);
            pnlDol.Controls.Add(btnEksportujTxt);
            dgvTrasaGenerator = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersWidth = 38,
                ColumnHeadersHeight = 40
            };
            dgvTrasaGenerator.RowTemplate.Height = 34;
            dgvTrasaGenerator.DefaultCellStyle.Font = duzaCzcionka;
            dgvTrasaGenerator.ColumnHeadersDefaultCellStyle.Font = duzaCzcionkaPogrubiona;
            dgvTrasaGenerator.Columns.Add(new DataGridViewTextBoxColumn { Name = "Linia", HeaderText = "NrLinii_Tor", FillWeight = 70 });
            dgvTrasaGenerator.Columns.Add(new DataGridViewTextBoxColumn { Name = "Punkt", HeaderText = "Punkt eksploatacyjny", FillWeight = 150 });
            dgvTrasaGenerator.Columns.Add("Km", "Kilometraż [km]");
            dgvTrasaGenerator.Columns.Add("Vmax", "V drog. [km/h]");
            dgvTrasaGenerator.Columns.Add("Pochylenie", "Pochylenie [‰]");
            dgvTrasaGenerator.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "Postoj",
                HeaderText = "Postój",
                DataSource = new string[] { "TAK", "NIE" },
                FillWeight = 65
            });
            dgvTrasaGenerator.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "Kod",
                HeaderText = "KOD",
                DataSource = new string[] { "BRAK", "PRZ_CZOLO", "TKM", "ZMIANA_LINII/TORU", "ZMIANA_LINII/TORU_UKRYJ", "TKM_ZMIANA_LINII/TORU", "OGR" },
                FillWeight = 125
            });
            dgvTrasaGenerator.CellValueChanged += (s, e) => SynchronizujTabele(dgvTrasaGenerator, dgvTrasaObliczenia);
            dgvTrasaGenerator.RowsRemoved += (s, e) => SynchronizujTabele(dgvTrasaGenerator, dgvTrasaObliczenia);
            tab.Controls.Add(dgvTrasaGenerator);
            tab.Controls.Add(grpOgr);
            tab.Controls.Add(grpPunkt);
            tab.Controls.Add(pnlGoraRj);
            tab.Controls.Add(pnlDol);
        }
        private void BtnTrasaPowrot_Click(object sender, EventArgs e)
        {
            int ileWierszy = 0;
            foreach (DataGridViewRow r in dgvTrasaGenerator.Rows)
            {
                if (!r.IsNewRow) ileWierszy++;
            }
            if (ileWierszy < 2)
            {
                PokazDuzyKomunikat("Wczytaj lub dodaj najpierw trasę (minimum 2 punkty), aby wygenerować trasę powrotną.", "Brak trasy", true);
                return;
            }
            WierszTrasyGenerator[] wiersze = new WierszTrasyGenerator[ileWierszy];
            int idx = 0;
            foreach (DataGridViewRow r in dgvTrasaGenerator.Rows)
            {
                if (r.IsNewRow) continue;
                WierszTrasyGenerator wt = new WierszTrasyGenerator
                {
                    Linia = Komorka(r, 0),
                    Punkt = Komorka(r, 1),
                    Km = Komorka(r, 2),
                    Vmax = Komorka(r, 3),
                    Pochylenie = "",
                    Postoj = Komorka(r, 5),
                    Kod = Komorka(r, 6)
                };
                wiersze.SetValue(wt, idx);
                idx++;
            }
            int n = wiersze.Length;
            string[] vOdcinkow = new string[n];
            WierszTrasyGenerator ostatni = (WierszTrasyGenerator)wiersze.GetValue(n - 1);
            vOdcinkow.SetValue(ostatni.Vmax, n - 1);
            for (int i = 0; i < n - 1; i++)
            {
                WierszTrasyGenerator nastepny = (WierszTrasyGenerator)wiersze.GetValue(i + 1);
                vOdcinkow.SetValue(nastepny.Vmax, i);
            }
            for (int i = 0; i < n; i++)
            {
                WierszTrasyGenerator akt = (WierszTrasyGenerator)wiersze.GetValue(i);
                akt.Vmax = PobierzElement(vOdcinkow, i);
            }
            Array.Reverse(wiersze);
            for (int i = 0; i < n; i++)
            {
                WierszTrasyGenerator w = (WierszTrasyGenerator)wiersze.GetValue(i);
                if (w.Km.Contains("/"))
                {
                    string[] czKm = w.Km.Split('/');
                    if (czKm.Length == 2)
                    {
                        w.Km = PobierzElement(czKm, 1) + "/" + PobierzElement(czKm, 0);
                    }
                }
                if (w.Linia.Contains("/"))
                {
                    string[] czLinia = w.Linia.Split('/');
                    if (czLinia.Length == 2)
                    {
                        w.Linia = PobierzElement(czLinia, 1) + "/" + PobierzElement(czLinia, 0);
                    }
                }
                else if (w.Kod.Contains("ZMIANA_LINII") && i + 1 < n)
                {
                    WierszTrasyGenerator nastW = (WierszTrasyGenerator)wiersze.GetValue(i + 1);
                    string[] czNast = nastW.Linia.Split('/');
                    string liniaNastepna = PobierzElement(czNast, 0);
                    if (!string.IsNullOrEmpty(liniaNastepna) && !string.Equals(w.Linia, liniaNastepna, StringComparison.OrdinalIgnoreCase))
                    {
                        w.Linia = liniaNastepna;
                    }
                }
                if (w.Kod == "OGR")
                {
                    if (w.Punkt.StartsWith("Początek ograniczenia", StringComparison.OrdinalIgnoreCase))
                    {
                        w.Punkt = "Koniec ograniczenia" + w.Punkt.Substring("Początek ograniczenia".Length);
                    }
                    else if (w.Punkt.StartsWith("Koniec ograniczenia", StringComparison.OrdinalIgnoreCase))
                    {
                        w.Punkt = "Początek ograniczenia" + w.Punkt.Substring("Koniec ograniczenia".Length);
                    }
                }
            }
            WierszTrasyGenerator pierwszy = (WierszTrasyGenerator)wiersze.GetValue(0);
            WierszTrasyGenerator koncowy = (WierszTrasyGenerator)wiersze.GetValue(n - 1);
            string postojStart = pierwszy.Postoj;
            pierwszy.Postoj = koncowy.Postoj;
            koncowy.Postoj = postojStart;
            blokujSynchronizacje = true;
            try
            {
                dgvTrasaGenerator.Rows.Clear();
                for (int i = 0; i < n; i++)
                {
                    WierszTrasyGenerator w = (WierszTrasyGenerator)wiersze.GetValue(i);
                    dgvTrasaGenerator.Rows.Add(w.Linia, w.Punkt, w.Km, w.Vmax, "", w.Postoj, w.Kod);
                }
            }
            finally
            {
                blokujSynchronizacje = false;
            }
            string[] czPierwszejLinii = pierwszy.Linia.Split('/');
            string pierwszaLinia = PobierzElement(czPierwszejLinii, 0);
            if (!string.IsNullOrEmpty(pierwszaLinia))
            {
                txtNrLinii.Text = pierwszaLinia;
                txtOgrLinia.Text = pierwszaLinia;
            }
            if (!string.IsNullOrWhiteSpace(txtRozkladJazdy.Text) && txtRozkladJazdy.Text.Contains("/"))
            {
                string[] rj = txtRozkladJazdy.Text.Split('/');
                if (rj.Length == 2)
                {
                    txtRozkladJazdy.Text = PobierzElement(rj, 1) + "/" + PobierzElement(rj, 0);
                }
            }
            SynchronizujTabele(dgvTrasaGenerator, dgvTrasaObliczenia);
            PokazDuzyKomunikat("Wpisz pochylenie na szlakach", "Trasa powrotna", false);
        }
        private double ParsujKm(string kmTekst, bool czyDrugi)
        {
            if (string.IsNullOrWhiteSpace(kmTekst)) return 0.0;
            string[] czesci = kmTekst.Split('/');
            string wycinek = (czyDrugi && czesci.Length > 1) ? PobierzElement(czesci, 1) : PobierzElement(czesci, 0);
            double.TryParse(wycinek.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double wynik);
            return wynik;
        }
        private void BtnDodajPunkt_Click(object sender, EventArgs e)
        {
            string linia = txtNrLinii.Text.Trim();
            string nazwa = txtPunkt.Text.Trim();
            string kmTekst = txtKm.Text.Trim().Replace(",", ".");
            string vmaxTekst = txtVmax.Text.Trim().Replace(",", ".");
            string pochTekst = txtPochylenie.Text.Trim().Replace(",", ".");
            if (string.IsNullOrEmpty(nazwa) || string.IsNullOrEmpty(kmTekst))
            {
                PokazDuzyKomunikat("Podaj przynajmniej nazwę punktu oraz kilometraż!", "Brak danych", true);
                return;
            }
            if (string.IsNullOrEmpty(linia)) linia = "1";
            WstawPunktInteligentnie(linia, nazwa, kmTekst, vmaxTekst, pochTekst, cmbPostoj.SelectedItem.ToString(), cmbKod.SelectedItem.ToString());
            SynchronizujTabele(dgvTrasaGenerator, dgvTrasaObliczenia);
            txtOgrLinia.Text = linia;
            txtPunkt.Clear();
            txtKm.Clear();
            cmbPostoj.SelectedIndex = 0;
            cmbKod.SelectedIndex = 0;
            txtPunkt.Focus();
        }
        private void BtnDodajOgr_Click(object sender, EventArgs e)
        {
            string linia = txtOgrLinia.Text.Trim();
            string kmOdStr = txtOgrOdKm.Text.Trim().Replace(",", ".");
            string kmDoStr = txtOgrDoKm.Text.Trim().Replace(",", ".");
            string vAktStr = txtOgrAktualneV.Text.Trim().Replace(",", ".");
            string vOgrStr = txtOgrVmax.Text.Trim().Replace(",", ".");
            if (string.IsNullOrEmpty(linia)) linia = txtNrLinii.Text.Trim();
            if (!double.TryParse(kmOdStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double kmOd) ||
            !double.TryParse(kmDoStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double kmDo))
            {
                PokazDuzyKomunikat("Wpisz poprawne wartości liczbowe dla kilometra początku i końca ograniczenia.", "Błąd kilometrażu", true);
                return;
            }
            WstawPunktInteligentnie(linia, $"Początek ograniczenia {vOgrStr} km/h", kmOd.ToString("0.000", CultureInfo.InvariantCulture), vAktStr, "", "NIE", "OGR");
            WstawPunktInteligentnie(linia, $"Koniec ograniczenia {vOgrStr} km/h", kmDo.ToString("0.000", CultureInfo.InvariantCulture), vOgrStr, "", "NIE", "OGR");
            SynchronizujTabele(dgvTrasaGenerator, dgvTrasaObliczenia);
            txtOgrOdKm.Clear();
            txtOgrDoKm.Clear();
        }
        private void WstawPunktInteligentnie(string nrLinii, string nazwa, string kmTekst, string vmax, string poch, string postoj, string kod)
        {
            double nowyKm = ParsujKm(kmTekst, false);
            int pierwszyIdxLinii = -1;
            int ostatniIdxLinii = -1;
            for (int i = 0; i < dgvTrasaGenerator.Rows.Count; i++)
            {
                if (string.Equals(Komorka(dgvTrasaGenerator.Rows[i], 0), nrLinii, StringComparison.OrdinalIgnoreCase))
                {
                    if (pierwszyIdxLinii == -1) pierwszyIdxLinii = i;
                    ostatniIdxLinii = i;
                }
            }
            if (pierwszyIdxLinii == -1)
            {
                dgvTrasaGenerator.Rows.Add(nrLinii, nazwa, kmTekst, vmax, poch, postoj, kod);
                return;
            }
            bool czyMalejacy = false;
            if (pierwszyIdxLinii < ostatniIdxLinii)
            {
                double kmStart = ParsujKm(Komorka(dgvTrasaGenerator.Rows[pierwszyIdxLinii], 2), false);
                double kmKoniec = ParsujKm(Komorka(dgvTrasaGenerator.Rows[ostatniIdxLinii], 2), false);
                if (kmKoniec < kmStart) czyMalejacy = true;
            }
            else if (pierwszyIdxLinii > 0)
            {
                string poprzedniKmStr = Komorka(dgvTrasaGenerator.Rows[pierwszyIdxLinii - 1], 2);
                if (poprzedniKmStr.Contains("/"))
                {
                    double kmWyjazdPoprz = ParsujKm(poprzedniKmStr, true);
                    double kmJedyny = ParsujKm(Komorka(dgvTrasaGenerator.Rows[pierwszyIdxLinii], 2), false);
                    if (kmJedyny < kmWyjazdPoprz) czyMalejacy = true;
                }
            }
            int docelowyIndeks = ostatniIdxLinii + 1;
            for (int i = pierwszyIdxLinii; i <= ostatniIdxLinii; i++)
            {
                double kmWiersza = ParsujKm(Komorka(dgvTrasaGenerator.Rows[i], 2), false);
                if (!czyMalejacy && nowyKm < kmWiersza) { docelowyIndeks = i; break; }
                if (czyMalejacy && nowyKm > kmWiersza) { docelowyIndeks = i; break; }
            }
            dgvTrasaGenerator.Rows.Insert(docelowyIndeks, nrLinii, nazwa, kmTekst, vmax, poch, postoj, kod);
        }
        private void PrzesunWiersz(int kierunek)
        {
            if (dgvTrasaGenerator.CurrentRow == null) return;
            int idx = dgvTrasaGenerator.CurrentRow.Index;
            int nowyIdx = idx + kierunek;
            if (nowyIdx < 0 || nowyIdx >= dgvTrasaGenerator.Rows.Count) return;
            DataGridViewRow w = dgvTrasaGenerator.Rows[idx];
            string[] dane = { Komorka(w, 0), Komorka(w, 1), Komorka(w, 2), Komorka(w, 3), Komorka(w, 4), Komorka(w, 5), Komorka(w, 6) };
            dgvTrasaGenerator.Rows.RemoveAt(idx);
            dgvTrasaGenerator.Rows.Insert(nowyIdx, dane);
            SynchronizujTabele(dgvTrasaGenerator, dgvTrasaObliczenia);
            dgvTrasaGenerator.ClearSelection();
            dgvTrasaGenerator.Rows[nowyIdx].Selected = true;
            foreach (DataGridViewCell cell in dgvTrasaGenerator.Rows[nowyIdx].Cells)
            {
                dgvTrasaGenerator.CurrentCell = cell;
                break;
            }
        }
        private void BtnUsunWiersz_Click(object sender, EventArgs e)
        {
            if (dgvTrasaGenerator.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow r in dgvTrasaGenerator.SelectedRows)
                    if (!r.IsNewRow) dgvTrasaGenerator.Rows.Remove(r);
            }
            else if (dgvTrasaGenerator.CurrentRow != null && !dgvTrasaGenerator.CurrentRow.IsNewRow)
            {
                dgvTrasaGenerator.Rows.Remove(dgvTrasaGenerator.CurrentRow);
            }
            SynchronizujTabele(dgvTrasaGenerator, dgvTrasaObliczenia);
        }
        private void OtworzObjasnieniaSkrotow()
        {
            string sciezka = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "objasnienia.txt");
            if (!File.Exists(sciezka))
            {
                // Pełna lista domyślnych objaśnień skrótów (m.in. bsz, gt, l, po, sth i inne)
                // znajduje się w pliku źródłowym.
                string[] domyslne = new string[]
                {
                    "bsz = bocznica szlakowa",
                    "po =zystanek osobowy",
                    // ...pozostałe definicje skrótów w
                    "Z = posterunek ruchu lub punkt eksploatacyjny jest zamknięty"
                };
                File.WriteAllLines(sciezka, domyslne, Encoding.UTF8);
            }
            Process.Start(new ProcessStartInfo(sciezka) { UseShellExecute = true });
        }

    }
}