using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace OTSKPZ1989_
{
    public partial class Form1 : Form
    {
        private DataGridView dgvTabor;
        private TextBox txtTabSeria, txtTabPPar, txtTabPSpal, txtTabP3kV, txtTabP25kV;
        private TextBox txtTabMasaProzny, txtTabMasaLadowny, txtTabTender, txtTabDlugosc;
        private TextBox txtTabLOsi, txtTabNNapednych, txtTabVmax, txtTabPsiA;
        private TextBox txtTabRodzinaTW, txtTabUwagi;
        private ComboBox cmbTabTyp, cmbTabOpory, cmbTabSTA;
        private bool blokujZmianyTaboru = false;

        private void ZbudujZakladkeTabor(TabPage tab, Font duzaCzcionka, Font duzaCzcionkaPogrubiona)
        {
            Panel pnlGoraTabor = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(8, 5, 8, 5),
                BackColor = Color.FromArgb(212, 208, 200)
            };

            Button btnWagony = new Button
            {
                Text = "Wagon",
                Location = new Point(10, 5),
                Size = new Size(165, 40),
                BackColor = Color.FromArgb(105, 105, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = duzaCzcionkaPogrubiona,
                Cursor = Cursors.Hand
            };
            btnWagony.FlatAppearance.BorderColor = Color.White;
            btnWagony.FlatAppearance.BorderSize = 2;
            btnWagony.Click += (s, e) => OtworzKatalogWagonow();

            pnlGoraTabor.Controls.Add(btnWagony);

            GroupBox grpDodaj = new GroupBox
            {
                Text = "Dodaj pojazd trakcyjny do listy (struktura pliku tabor.txt)",
                Dock = DockStyle.Top,
                Height = 195,
                Font = duzaCzcionkaPogrubiona,
                Padding = new Padding(10)
            };

            // Wiersz 1 formularza
            Label l1 = new Label { Text = "Seria:", Location = new Point(15, 32), AutoSize = true, Font = duzaCzcionka };
            txtTabSeria = new TextBox { Location = new Point(15, 60), Width = 140, Font = duzaCzcionka };

            Label l2 = new Label { Text = "Typ:", Location = new Point(165, 32), AutoSize = true, Font = duzaCzcionka };
            cmbTabTyp = new ComboBox { Location = new Point(165, 60), Width = 95, DropDownStyle = ComboBoxStyle.DropDownList, Font = duzaCzcionka };
            cmbTabTyp.Items.AddRange(new string[] { "LOK", "ZT" });

            Label l3 = new Label { Text = "Opory:", Location = new Point(270, 32), AutoSize = true, Font = duzaCzcionka };
            cmbTabOpory = new ComboBox { Location = new Point(270, 60), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList, Font = duzaCzcionka };

            Label l4 = new Label { Text = "STA (T/N/P):", Location = new Point(430, 32), AutoSize = true, Font = duzaCzcionka };
            cmbTabSTA = new ComboBox { Location = new Point(430, 60), Width = 115, DropDownStyle = ComboBoxStyle.DropDownList, Font = duzaCzcionka };

            Label l5 = new Label { Text = "P_P [kW]:", Location = new Point(555, 32), AutoSize = true, Font = duzaCzcionka };
            txtTabPPar = new TextBox { Location = new Point(555, 60), Width = 115, Font = duzaCzcionka };

            Label l6 = new Label { Text = "P_S [kW]:", Location = new Point(680, 32), AutoSize = true, Font = duzaCzcionka };
            txtTabPSpal = new TextBox { Location = new Point(680, 60), Width = 115, Font = duzaCzcionka };

            Label l7 = new Label { Text = "P_3kVDC [kW]:", Location = new Point(805, 32), AutoSize = true, Font = duzaCzcionka };
            txtTabP3kV = new TextBox { Location = new Point(805, 60), Width = 135, Font = duzaCzcionka };

            Label l8 = new Label { Text = "P_25kVAC [kW]:", Location = new Point(950, 32), AutoSize = true, Font = duzaCzcionka };
            txtTabP25kV = new TextBox { Location = new Point(950, 60), Width = 145, Font = duzaCzcionka };

            Label l9 = new Label { Text = "PsiA (opcj.):", Location = new Point(1105, 32), AutoSize = true, Font = duzaCzcionka };
            txtTabPsiA = new TextBox { Location = new Point(1105, 60), Width = 115, Font = duzaCzcionka };

            // Wiersz 2 formularza
            Label l11 = new Label { Text = "Mp [t]:", Location = new Point(15, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabMasaProzny = new TextBox { Location = new Point(15, 133), Width = 95, Text = "83", Font = duzaCzcionka };

            Label l12 = new Label { Text = "Mł [t]:", Location = new Point(120, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabMasaLadowny = new TextBox { Location = new Point(120, 133), Width = 95, Text = "83", Font = duzaCzcionka };

            Label l13 = new Label { Text = "Tender [t]:", Location = new Point(225, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabTender = new TextBox { Location = new Point(225, 133), Width = 100, Text = "0", Font = duzaCzcionka };

            Label l14 = new Label { Text = "Dł. [m]:", Location = new Point(335, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabDlugosc = new TextBox { Location = new Point(335, 133), Width = 90, Text = "16", Font = duzaCzcionka };

            Label l15 = new Label { Text = "Losi:", Location = new Point(435, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabLOsi = new TextBox { Location = new Point(435, 133), Width = 70, Text = "4", Font = duzaCzcionka };

            Label l16 = new Label { Text = "nN:", Location = new Point(515, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabNNapednych = new TextBox { Location = new Point(515, 133), Width = 70, Text = "4", Font = duzaCzcionka };

            Label l17 = new Label { Text = "Vmax:", Location = new Point(595, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabVmax = new TextBox { Location = new Point(595, 133), Width = 85, Text = "125", Font = duzaCzcionka };

            Label l18 = new Label { Text = "RodzinaTW:", Location = new Point(690, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabRodzinaTW = new TextBox { Location = new Point(690, 133), Width = 135, Font = duzaCzcionka };

            Label l19 = new Label { Text = "Uwagi:", Location = new Point(835, 105), AutoSize = true, Font = duzaCzcionka };
            txtTabUwagi = new TextBox { Location = new Point(835, 133), Width = 285, Font = duzaCzcionka };

            Button btnDodajPojazd = new Button
            {
                Text = "+ Dodaj do listy",
                Location = new Point(1135, 128),
                Size = new Size(210, 42),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = duzaCzcionkaPogrubiona,
                Cursor = Cursors.Hand
            };
            btnDodajPojazd.Click += BtnDodajPojazd_Click;

            grpDodaj.Controls.AddRange(new Control[] {
                l1, txtTabSeria, l2, cmbTabTyp, l3, cmbTabOpory, l4, cmbTabSTA,
                l5, txtTabPPar, l6, txtTabPSpal, l7, txtTabP3kV, l8, txtTabP25kV, l9, txtTabPsiA,
                l11, txtTabMasaProzny, l12, txtTabMasaLadowny, l13, txtTabTender, l14, txtTabDlugosc,
                l15, txtTabLOsi, l16, txtTabNNapednych, l17, txtTabVmax,
                l18, txtTabRodzinaTW, l19, txtTabUwagi, btnDodajPojazd
            });

            cmbTabTyp.SelectedIndexChanged += (s, e) => AktualizujDostepnoscPolTaboru("TYP");
            cmbTabOpory.SelectedIndexChanged += (s, e) => AktualizujDostepnoscPolTaboru("OPORY");
            cmbTabSTA.SelectedIndexChanged += (s, e) => AktualizujDostepnoscPolTaboru("STA");

            cmbTabTyp.SelectedIndex = 0;
            AktualizujDostepnoscPolTaboru("TYP");

            Panel pnlDol = new Panel { Dock = DockStyle.Bottom, Height = 62, Padding = new Padding(8), BackColor = Color.FromArgb(212, 208, 200) };

            Button btnUsunPojazd = new Button { Text = "Usuń zaznaczony", Location = new Point(10, 10), Size = new Size(210, 42), Font = duzaCzcionka, Cursor = Cursors.Hand };
            btnUsunPojazd.Click += (s, e) =>
            {
                if (dgvTabor.CurrentRow != null && !dgvTabor.CurrentRow.IsNewRow)
                {
                    dgvTabor.Rows.Remove(dgvTabor.CurrentRow);
                    SynchronizujTaborZTablicaProgramu();
                }
            };

            Button btnEksportTabor = new Button
            {
                Text = "Eksportuj",
                Dock = DockStyle.Right,
                Width = 210,
                BackColor = Color.FromArgb(30, 140, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = duzaCzcionkaPogrubiona,
                Cursor = Cursors.Hand
            };
            btnEksportTabor.Click += BtnEksportTabor_Click;

            Panel pnlOdstep = new Panel { Dock = DockStyle.Right, Width = 10 };

            Button btnImportTabor = new Button
            {
                Text = "Importuj",
                Dock = DockStyle.Right,
                Width = 210,
                Font = duzaCzcionkaPogrubiona,
                Cursor = Cursors.Hand
            };
            btnImportTabor.Click += BtnImportTabor_Click;

            pnlDol.Controls.Add(btnUsunPojazd);
            pnlDol.Controls.Add(btnImportTabor);
            pnlDol.Controls.Add(pnlOdstep);
            pnlDol.Controls.Add(btnEksportTabor);

            dgvTabor = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ColumnHeadersHeight = 38,
                RowHeadersVisible = false
            };
            dgvTabor.RowTemplate.Height = 32;
            dgvTabor.DefaultCellStyle.Font = duzaCzcionka;
            dgvTabor.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            dgvTabor.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvTabor.RowTemplate.Height = 32;
            dgvTabor.DefaultCellStyle.Font = duzaCzcionka;
            dgvTabor.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            dgvTabor.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvTabor.EnableHeadersVisualStyles = false;
            dgvTabor.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvTabor.GridColor = Color.Silver;
            dgvTabor.CellEndEdit += (s, e) => SynchronizujTaborZTablicaProgramu();

            dgvTabor.CellEndEdit += (s, e) => SynchronizujTaborZTablicaProgramu();

            string[] nazwyKolumn = {
                "Seria", "Typ", "Opory", "STA", "P_P", "P_S", "P_3kVDC", "P_25kVAC",
                "Mp", "Mł", "Tender", "Dł.", "Losi", "nN", "Vmax", "PsiA", "RodzinaTW", "Uwagi"
            };
            int[] wagiKolumn = {
                72,  // Seria
                34,  // Typ
                52,  // Opory
                32,  // STA
                45,  // P_P
                45,  // P_S
                64,  // P_3kVDC (lekko zwężone)
                68,  // P_25kVAC (lekko zwężone)
                44,  // Mp
                44,  // Mł
                50,  // Tender (lekko zwężone)
                30,  // Dł.
                28,  // Losi (lekko zwężone)
                26,  // nN
                45,  // Vmax
                32,  // PsiA (lekko zwężone)
                85,  // RodzinaTW
                280  // Uwagi (znacząco poszerzone)
            };


            for (int i = 0; i < nazwyKolumn.Length; i++)
            {
                dgvTabor.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = nazwyKolumn[i],
                    HeaderText = nazwyKolumn[i],
                    FillWeight = wagiKolumn[i],
                    MinimumWidth = 20,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }

            tab.Controls.Add(dgvTabor);
            tab.Controls.Add(grpDodaj);
            tab.Controls.Add(pnlGoraTabor);
            tab.Controls.Add(pnlDol);
        }
        private void AktualizujDostepnoscPolTaboru(string zrodloZmiany)
        {
            if (blokujZmianyTaboru) return;
            blokujZmianyTaboru = true;
            try
            {
                bool czyZT = (cmbTabTyp.SelectedItem != null && cmbTabTyp.SelectedItem.ToString() == "ZT");
                if (zrodloZmiany == "TYP")
                {
                    string poprzOpory = cmbTabOpory.SelectedItem != null ? cmbTabOpory.SelectedItem.ToString() : "";
                    string poprzSTA = cmbTabSTA.SelectedItem != null ? cmbTabSTA.SelectedItem.ToString() : "";
                    cmbTabOpory.Items.Clear();
                    cmbTabSTA.Items.Clear();
                    if (czyZT)
                    {
                        cmbTabOpory.Items.AddRange(new string[] { "Klasyczne", "Nowoczesne", "HS", "HS+" });
                        cmbTabSTA.Items.AddRange(new string[] { "N", "T" });
                    }
                    else
                    {
                        cmbTabOpory.Items.AddRange(new string[] { "E", "S", "P" });
                        cmbTabSTA.Items.AddRange(new string[] { "N", "T", "P" });
                    }
                    int idxOp = cmbTabOpory.Items.IndexOf(poprzOpory);
                    cmbTabOpory.SelectedIndex = idxOp >= 0 ? idxOp : 0;
                    int idxSta = cmbTabSTA.Items.IndexOf(poprzSTA);
                    cmbTabSTA.SelectedIndex = idxSta >= 0 ? idxSta : 0;
                }
                string opory = cmbTabOpory.SelectedItem != null ? cmbTabOpory.SelectedItem.ToString() : "E";
                string sta = cmbTabSTA.SelectedItem != null ? cmbTabSTA.SelectedItem.ToString() : "N";
                if (!czyZT)
                {
                    if (zrodloZmiany == "OPORY" && opory == "P" && sta != "P")
                    {
                        cmbTabSTA.SelectedItem = "P";
                        sta = "P";
                    }
                    else if (zrodloZmiany == "STA" && sta == "P" && opory != "P")
                    {
                        cmbTabOpory.SelectedItem = "P";
                        opory = "P";
                    }
                    else if (zrodloZmiany == "OPORY" && opory != "P" && sta == "P")
                    {
                        cmbTabSTA.SelectedItem = "N";
                        sta = "N";
                    }
                    else if (zrodloZmiany == "STA" && sta != "P" && opory == "P")
                    {
                        cmbTabOpory.SelectedItem = "E";
                        opory = "E";
                    }
                }
                bool czyParowoz = (!czyZT && (opory == "P" || sta == "P"));
                txtTabPPar.Enabled = czyParowoz;
                txtTabPPar.BackColor = czyParowoz ? Color.White : Color.FromArgb(145, 145, 145);
                if (!czyParowoz) txtTabPPar.Clear();
                txtTabTender.Enabled = czyParowoz;
                txtTabTender.BackColor = czyParowoz ? Color.White : Color.FromArgb(145, 145, 145);
                if (!czyParowoz) txtTabTender.Text = "0";
                bool czyNieParowy = !czyParowoz;
                txtTabPSpal.Enabled = czyNieParowy;
                txtTabPSpal.BackColor = czyNieParowy ? Color.White : Color.FromArgb(145, 145, 145);
                if (!czyNieParowy) txtTabPSpal.Clear();
                txtTabP3kV.Enabled = czyNieParowy;
                txtTabP3kV.BackColor = czyNieParowy ? Color.White : Color.FromArgb(145, 145, 145);
                if (!czyNieParowy) txtTabP3kV.Clear();
                txtTabP25kV.Enabled = czyNieParowy;
                txtTabP25kV.BackColor = czyNieParowy ? Color.White : Color.FromArgb(145, 145, 145);
                if (!czyNieParowy) txtTabP25kV.Clear();
                bool czyPsiA = (sta == "T");
                txtTabPsiA.Enabled = czyPsiA;
                txtTabPsiA.BackColor = czyPsiA ? Color.White : Color.FromArgb(145, 145, 145);
                if (czyPsiA)
                {
                    if (string.IsNullOrWhiteSpace(txtTabPsiA.Text)) txtTabPsiA.Text = "0.36";
                }
                else
                {
                    txtTabPsiA.Clear();
                }
                txtTabRodzinaTW.Enabled = czyNieParowy;
                txtTabRodzinaTW.BackColor = czyNieParowy ? Color.White : Color.FromArgb(145, 145, 145);
                if (!czyNieParowy) txtTabRodzinaTW.Clear();
            }
            finally
            {
                blokujZmianyTaboru = false;
            }
        }
        private void OdswiezTabeleTaboru()
        {
            if (dgvTabor == null) return;
            dgvTabor.Rows.Clear();
            foreach (PojazdTrakcyjny p in tablicaTaboru)
            {
                string psiTekst = p.PsiA.HasValue ? p.PsiA.Value.ToString(CultureInfo.InvariantCulture) : (p.STA == "T" ? "0.36" : "");
                dgvTabor.Rows.Add(
                p.Seria, p.Typ, p.TrakcjaOpory, p.STA,
                p.MocParowaKw > 0 ? p.MocParowaKw.ToString(CultureInfo.InvariantCulture) : "",
                p.MocSpalinowaKw > 0 ? p.MocSpalinowaKw.ToString(CultureInfo.InvariantCulture) : "",
                p.Moc3kVKw > 0 ? p.Moc3kVKw.ToString(CultureInfo.InvariantCulture) : "",
                p.Moc25kVKw > 0 ? p.Moc25kVKw.ToString(CultureInfo.InvariantCulture) : "",
                p.MasaProznyT.ToString(CultureInfo.InvariantCulture),
                p.MasaLadownyT.ToString(CultureInfo.InvariantCulture),
                p.TenderT.ToString(CultureInfo.InvariantCulture),
                p.DlugoscM.ToString(CultureInfo.InvariantCulture),
                p.LiczbaOsi.ToString(CultureInfo.InvariantCulture),
                p.OsieNapedne.ToString(CultureInfo.InvariantCulture),
                p.VmaxKmh.ToString(CultureInfo.InvariantCulture),
                psiTekst,
                p.RodzinaTW ?? "",
                p.Uwagi ?? ""
                );
            }
        }
        private void BtnDodajPojazd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTabSeria.Text))
            {
                PokazDuzyKomunikat("Podaj serię pojazdu trakcyjnego!", "Brak serii", true);
                txtTabSeria.Focus();
                return;
            }

            if (!double.TryParse(txtTabMasaProzny.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double mp) || mp <= 0 ||
                !double.TryParse(txtTabMasaLadowny.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double ml) || ml <= 0 ||
                !double.TryParse(txtTabDlugosc.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double dl) || dl <= 0 ||
                !int.TryParse(txtTabLOsi.Text.Trim(), out int lOsi) || lOsi <= 0 ||
                !int.TryParse(txtTabNNapednych.Text.Trim(), out int nN) || nN <= 0 ||
                !double.TryParse(txtTabVmax.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double vmax) || vmax <= 0)
            {
                PokazDuzyKomunikat("Uzupełnij poprawnie wszystkie wymagane parametry pojazdu (Mp, Mł, Dł., Losi, nN, Vmax muszą być większe od 0)!", "Niepełne dane pojazdu", true);
                return;
            }

            double.TryParse(txtTabPPar.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double pPar);
            double.TryParse(txtTabPSpal.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double pSpal);
            double.TryParse(txtTabP3kV.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double p3kV);
            double.TryParse(txtTabP25kV.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double p25kV);

            if (pPar <= 0 && pSpal <= 0 && p3kV <= 0 && p25kV <= 0)
            {
                PokazDuzyKomunikat("Wpisz przynajmniej jedną moc pojazdu większą od 0 kW (P_P, P_S, P_3kVDC lub P_25kVAC)!", "Brak mocy pojazdu", true);
                return;
            }
            string psiATekst = txtTabPsiA.Text.Trim().Replace(",", ".");
            if (cmbTabSTA.Text == "T" && string.IsNullOrWhiteSpace(psiATekst))
            {
                psiATekst = "0.36";
            }
            dgvTabor.Rows.Add(
            txtTabSeria.Text.Trim(), cmbTabTyp.Text, cmbTabOpory.Text, cmbTabSTA.Text,
            txtTabPPar.Text.Trim().Replace(",", "."),
            txtTabPSpal.Text.Trim().Replace(",", "."),
            txtTabP3kV.Text.Trim().Replace(",", "."),
            txtTabP25kV.Text.Trim().Replace(",", "."),
            txtTabMasaProzny.Text.Trim().Replace(",", "."),
            txtTabMasaLadowny.Text.Trim().Replace(",", "."),
            txtTabTender.Text.Trim().Replace(",", "."),
            txtTabDlugosc.Text.Trim().Replace(",", "."),
            txtTabLOsi.Text.Trim(),
            txtTabNNapednych.Text.Trim(),
            txtTabVmax.Text.Trim(),
            psiATekst,
            txtTabRodzinaTW.Text.Trim().Replace(";", ",").ToUpper(),
            txtTabUwagi.Text.Trim().Replace(";", ",")
            );
            SynchronizujTaborZTablicaProgramu();
            txtTabSeria.Clear();
            txtTabRodzinaTW.Clear();
            txtTabUwagi.Clear();
            if (cmbTabSTA.Text == "T") txtTabPsiA.Text = "0.36";
            else txtTabPsiA.Clear();
            txtTabSeria.Focus();
        }
        private void BtnImportTabor_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog
            {
                                Filter = FiltrTxt,
                InitialDirectory = AppDomain.CurrentDomain.BaseDirectory,
                Title = "Wybierz plik z taborem do dopisania"
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string[] linie = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    int dopisane = 0;
                    foreach (string surowa in linie)
                    {
                        string t = surowa.Trim();
                        if (string.IsNullOrWhiteSpace(t) || t.StartsWith("#")) continue;
                        string[] cz = t.Split(';');
                        if (cz.Length < 15) continue;
                        string sta = PobierzElement(cz, 3).ToUpper();
                        string psiA = (cz.Length > 15) ? PobierzElement(cz, 15).Replace(",", ".") : "";
                        if (sta == "T" && string.IsNullOrWhiteSpace(psiA))
                        {
                            psiA = "0.36";
                        }
                        string rodzinaTW = (cz.Length > 16) ? PobierzElement(cz, 16).ToUpper() : "";
                        string uwagi = (cz.Length > 17) ? PobierzElement(cz, 17) : "";
                        dgvTabor.Rows.Add(
                        PobierzElement(cz, 0),
                        PobierzElement(cz, 1).ToUpper(),
                        PobierzElement(cz, 2),
                        sta,
                        PobierzElement(cz, 4).Replace(",", "."),
                        PobierzElement(cz, 5).Replace(",", "."),
                        PobierzElement(cz, 6).Replace(",", "."),
                        PobierzElement(cz, 7).Replace(",", "."),
                        PobierzElement(cz, 8).Replace(",", "."),
                        PobierzElement(cz, 9).Replace(",", "."),
                        PobierzElement(cz, 10).Replace(",", "."),
                        PobierzElement(cz, 11).Replace(",", "."),
                        PobierzElement(cz, 12),
                        PobierzElement(cz, 13),
                        PobierzElement(cz, 14),
                        psiA,
                        rodzinaTW,
                        uwagi
                        );
                        dopisane++;
                    }
                    SynchronizujTaborZTablicaProgramu();
                    PokazDuzyKomunikat($"Dopisano {dopisane} pojazdów do listy taboru!", "Import zakończony", false);
                }
            }
        }
        private void BtnEksportTabor_Click(object sender, EventArgs e)
        {
            string[] linie = ZbudujLiniePlikuTaboru();
            if (linie.Length <= 1)
            {
                PokazDuzyKomunikat("Lista taboru jest pusta! Dodaj co najmniej jeden pojazd przed eksportem.", "Pusty tabor", true);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = FiltrTxt,
                DefaultExt = "txt",
                AddExtension = true,
                FileName = "tabor.txt",
                InitialDirectory = AppDomain.CurrentDomain.BaseDirectory
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllLines(sfd.FileName, linie, Encoding.UTF8);
                    WczytajTaborZPliku(sfd.FileName);
                    PokazDuzyKomunikat($"Wyeksportowano tabor ({linie.Length - 1} pozycji) do pliku:\n{sfd.FileName}", "Eksport zakończony", false);
                }
            }
        }
        private string[] ZbudujLiniePlikuTaboru()
        {
            int ile = 0;
            foreach (DataGridViewRow r in dgvTabor.Rows)
            {
                if (!r.IsNewRow && !string.IsNullOrWhiteSpace(Komorka(r, 0))) ile++;
            }
            string[] linie = new string[ile + 1];
            linie.SetValue("# Seria;Typ(LOK/ZT);Opory(E/S/P/Klasyczne/Nowoczesne/HS/HS+);STA(T/N/P);P_P;P_S;P_3kVDC;P_25kVAC;Mp;Mł;Tender;Dł.;Losi;nN;Vmax;PsiA;RodzinaTW;Uwagi", 0);
            int idx = 1;
            foreach (DataGridViewRow r in dgvTabor.Rows)
            {
                if (r.IsNewRow) continue;
                string seria = Komorka(r, 0);
                if (string.IsNullOrWhiteSpace(seria)) continue;
                string[] pola = (string[])Array.CreateInstance(typeof(string), 18);

                for (int i = 0; i < 18; i++)
                {
                    string val = Komorka(r, i);
                    if (i != 0 && i != 16 && i != 17)
                    {
                        val = val.Replace(",", ".");
                    }
                    val = val.Replace(";", ",");
                    pola.SetValue(val, i);
                }
                if (pola.GetValue(3)?.ToString().ToUpper() == "T" && string.IsNullOrWhiteSpace(pola.GetValue(15)?.ToString()))
                {
                    pola.SetValue("0.36", 15);
                }
                linie.SetValue(string.Join(";", pola), idx);
                idx++;
            }
            return linie;
        }
        private void SynchronizujTaborZTablicaProgramu()
        {
            string plikTymczasowy = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(plikTymczasowy, ZbudujLiniePlikuTaboru(), Encoding.UTF8);
                WczytajTaborZPliku(plikTymczasowy);
            }
            finally
            {
                if (File.Exists(plikTymczasowy)) File.Delete(plikTymczasowy);
            }
        }
    }
}