using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace OTSKPZ1989_
{
    public partial class Form1 : Form
    {
        private string sciezkaWagony = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wagon.txt");

        private void OtworzKatalogWagonow()
        {
            UtworzDomyslnyPlikWagonowJesliBrak();

            Font czcionka = new Font("Segoe UI", 12.0f);
            Font czcionkaPogrubiona = new Font("Segoe UI", 12.0f, FontStyle.Bold);
            Color szaryWin2000 = Color.FromArgb(212, 208, 200);

            using (OknoWin2000 okno = new OknoWin2000())
            {
                okno.Text = "Katalog Wagonów (Poglądowy) - OTSKPZ1989+";
                okno.FormBorderStyle = FormBorderStyle.None;
                okno.DopasujDoEkranuRoboczego();
                okno.WindowState = FormWindowState.Maximized;
                okno.MinimumSize = new Size(1280, 650);
                okno.BackColor = szaryWin2000;
                okno.Padding = new Padding(3);
                okno.Font = czcionka;
                okno.Icon = this.Icon;

                okno.Paint += (s, e) => ControlPaint.DrawBorder3D(e.Graphics, okno.ClientRectangle, Border3DStyle.Raised);
                okno.Resize += (s, e) => okno.Invalidate();

                // Pasek tytułowy w stylu Windows 2000 z płynnym gradientem i ikoną
                Panel pnlTytulWin2000 = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 36,
                    Padding = new Padding(4, 3, 4, 3)
                };
                pnlTytulWin2000.Resize += (s, e) => pnlTytulWin2000.Invalidate();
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
                    if (okno.Icon != null)
                    {
                        e.Graphics.DrawIcon(okno.Icon, new Rectangle(8, 6, 24, 24));
                        przesuniecieTekstu = 38;
                    }

                    TextRenderer.DrawText(
                        e.Graphics,
                        okno.Text,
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
                            okno.DopasujDoEkranuRoboczego();
                            okno.WindowState = (okno.WindowState == FormWindowState.Maximized) ? FormWindowState.Normal : FormWindowState.Maximized;
                        }
                        else
                        {
                            ReleaseCapture();
                            SendMessage(okno.Handle, 0xA1, 0x2, 0);
                        }
                    }
                };

                Button btnZamknijOkno = UtworzPrzyciskOknaWin2000("✕", szaryWin2000);
                btnZamknijOkno.Click += (s, e) => okno.Close();

                Button btnMaksymalizujOkno = UtworzPrzyciskOknaWin2000("❐", szaryWin2000);
                btnMaksymalizujOkno.Click += (s, e) =>
                {
                    okno.DopasujDoEkranuRoboczego();
                    okno.WindowState = (okno.WindowState == FormWindowState.Maximized) ? FormWindowState.Normal : FormWindowState.Maximized;
                };

                Button btnMinimalizujOkno = UtworzPrzyciskOknaWin2000("—", szaryWin2000);
                btnMinimalizujOkno.Click += (s, e) => okno.WindowState = FormWindowState.Minimized;

                Panel pnlOdstepPrzyciskow = new Panel { Dock = DockStyle.Right, Width = 2, BackColor = Color.Transparent };

                pnlTytulWin2000.Controls.Add(btnMinimalizujOkno);
                pnlTytulWin2000.Controls.Add(btnMaksymalizujOkno);
                pnlTytulWin2000.Controls.Add(pnlOdstepPrzyciskow);
                pnlTytulWin2000.Controls.Add(btnZamknijOkno);

                // Panel formularza wprowadzania danych
                GroupBox grpDane = new GroupBox
                {
                    Text = "Dane wagonu (wypełnij pola, aby dodać nowy lub zaktualizować zaznaczony)",
                    Dock = DockStyle.Top,
                    Height = 162,
                    Font = czcionkaPogrubiona,
                    Padding = new Padding(8)
                };

                string[] nazwyPol = {
                    "SeriaPKP", "Typ", "Tor", "Mp", "Im", "Dł.", "Obc.m.",
                    "Kl.", "Ogrzew.", "Sprzęg", "Vmax", "Producent", "Rok"
                };
                // Dopasowane szerokości tak, aby wszystkie 13 pól wraz z Producentem (265 px) mieściły się na ekranie
                int[] szerokosci = { 125, 135, 58, 52, 48, 58, 65, 48, 88, 88, 62, 265, 65 };
                TextBox[] polaTekstowe = new TextBox[nazwyPol.Length];

                int x = 10;
                for (int i = 0; i < nazwyPol.Length; i++)
                {
                    Label lbl = new Label
                    {
                        Text = nazwyPol[i] + ":",
                        Location = new Point(x, 28),
                        AutoSize = true,
                        Font = czcionka
                    };
                    TextBox txt = new TextBox
                    {
                        Location = new Point(x, 55),
                        Width = szerokosci[i],
                        Font = czcionka
                    };
                    polaTekstowe[i] = txt;
                    grpDane.Controls.Add(lbl);
                    grpDane.Controls.Add(txt);
                    x += szerokosci[i] + 6;
                }

                Button btnDodaj = new Button
                {
                    Text = "+ Dodaj",
                    Location = new Point(10, 104),
                    Size = new Size(135, 40),
                    BackColor = Color.FromArgb(0, 120, 215),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = czcionkaPogrubiona,
                    Cursor = Cursors.Hand
                };

                Button btnEdytuj = new Button
                {
                    Text = "✎ Zapisz zmiany (Edytuj)",
                    Location = new Point(155, 104),
                    Size = new Size(240, 40),
                    BackColor = Color.FromArgb(220, 130, 20),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = czcionkaPogrubiona,
                    Cursor = Cursors.Hand
                };

                Button btnWyczyscPola = new Button
                {
                    Text = "Wyczyść pola",
                    Location = new Point(405, 104),
                    Size = new Size(150, 40),
                    Font = czcionka,
                    Cursor = Cursors.Hand
                };
                btnWyczyscPola.Click += (s, e) =>
                {
                    foreach (TextBox t in polaTekstowe) t.Clear();
                    ((TextBox)polaTekstowe.GetValue(0)).Focus();
                };

                // Przyciski sortowania obok przycisku "Wyczyść pola"
                Button btnSortujSeria = new Button
                {
                    Text = "⇅ Sortuj: Seria PKP",
                    Location = new Point(575, 104),
                    Size = new Size(215, 40),
                    BackColor = Color.FromArgb(90, 90, 130),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = czcionkaPogrubiona,
                    Cursor = Cursors.Hand
                };

                Button btnSortujTyp = new Button
                {
                    Text = "⇅ Sortuj: Typ",
                    Location = new Point(800, 104),
                    Size = new Size(185, 40),
                    BackColor = Color.FromArgb(90, 90, 130),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = czcionkaPogrubiona,
                    Cursor = Cursors.Hand
                };


                grpDane.Controls.AddRange(new Control[] { btnDodaj, btnEdytuj, btnWyczyscPola, btnSortujTyp, btnSortujSeria });

                // Panel dolny
                Panel pnlDol = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 60,
                    Padding = new Padding(8),
                    BackColor = szaryWin2000
                };

                Button btnUsun = new Button
                {
                    Text = "Usuń zaznaczony",
                    Location = new Point(10, 9),
                    Size = new Size(195, 42),
                    Font = czcionka,
                    Cursor = Cursors.Hand
                };
                Button btnZamknij = new Button
                {
                    Text = "Zamknij",
                    Dock = DockStyle.Right,
                    Width = 140,
                    Font = czcionkaPogrubiona,
                    Cursor = Cursors.Hand
                };
                btnZamknij.Click += (s, e) => okno.Close();
                Panel odst1 = new Panel { Dock = DockStyle.Right, Width = 15 };
                Button btnEksport = new Button
                {
                    Text = "Eksport (.txt)",
                    Dock = DockStyle.Right,
                    Width = 185,
                    BackColor = Color.FromArgb(30, 140, 60),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = czcionkaPogrubiona,
                    Cursor = Cursors.Hand
                };
                Panel odst2 = new Panel { Dock = DockStyle.Right, Width = 10 };
                Button btnImport = new Button
                {
                    Text = "Import (.txt)",
                    Dock = DockStyle.Right,
                    Width = 185,
                    Font = czcionkaPogrubiona,
                    Cursor = Cursors.Hand
                };
                pnlDol.Controls.Add(btnUsun);
                pnlDol.Controls.Add(btnImport);
                pnlDol.Controls.Add(odst2);
                pnlDol.Controls.Add(btnEksport);
                pnlDol.Controls.Add(odst1);
                pnlDol.Controls.Add(btnZamknij);
                // Tabela główna z poszerzonymi kolumnami SeriaPKP, Typ oraz Producent
                DataGridView dgvWagony = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AllowUserToAddRows = false,
                    ReadOnly = true,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    RowHeadersWidth = 35,
                    ColumnHeadersHeight = 38
                };
                dgvWagony.RowTemplate.Height = 32;
                dgvWagony.DefaultCellStyle.Font = czcionka;
                dgvWagony.ColumnHeadersDefaultCellStyle.Font = czcionkaPogrubiona;
                int[] wagiKolumn = { 125, 135, 55, 50, 50, 60, 65, 48, 82, 82, 60, 260, 60 };
                for (int i = 0; i < nazwyPol.Length; i++)
                {
                    dgvWagony.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = nazwyPol[i],
                        HeaderText = nazwyPol[i],
                        FillWeight = wagiKolumn[i]
                    });
                }
                dgvWagony.SelectionChanged += (s, e) =>
                {
                    if (dgvWagony.CurrentRow != null && dgvWagony.CurrentRow.Index >= 0)
                    {
                        for (int i = 0; i < nazwyPol.Length; i++)
                        {
                            polaTekstowe[i].Text = Komorka(dgvWagony.CurrentRow, i);
                        }
                    }
                };
                btnDodaj.Click += (s, e) =>
                {
                    TextBox poleSeria = (TextBox)polaTekstowe.GetValue(0);
                    if (string.IsNullOrWhiteSpace(poleSeria.Text))
                    {
                        PokazDuzyKomunikat("Wpisz przynajmniej Serię PKP wagonu!", "Brak danych", true);
                        return;
                    }
                    string[] nowyWiersz = new string[nazwyPol.Length];
                    for (int i = 0; i < nazwyPol.Length; i++)
                    {
                        nowyWiersz[i] = polaTekstowe[i].Text.Trim();
                    }
                    dgvWagony.Rows.Add(nowyWiersz);
                    ZapiszWagonyDoPliku(sciezkaWagony, dgvWagony);
                    foreach (TextBox t in polaTekstowe) t.Clear();
                    poleSeria.Focus();
                };
                btnEdytuj.Click += (s, e) =>
                {
                    if (dgvWagony.CurrentRow == null || dgvWagony.CurrentRow.Index < 0)
                    {
                        PokazDuzyKomunikat("Zaznacz najpierw wiersz w tabeli, który chcesz edytować!", "Brak zaznaczenia", true);
                        return;
                    }
                    TextBox poleSeria = (TextBox)polaTekstowe.GetValue(0);
                    if (string.IsNullOrWhiteSpace(poleSeria.Text))
                    {
                        PokazDuzyKomunikat("Pole SeriaPKP nie może być puste!", "Błąd edycji", true);
                        return;
                    }
                    for (int i = 0; i < nazwyPol.Length; i++)
                    {
                        dgvWagony.CurrentRow.Cells[i].Value = polaTekstowe[i].Text.Trim();
                    }
                    ZapiszWagonyDoPliku(sciezkaWagony, dgvWagony);
                    PokazDuzyKomunikat("Zaktualizowano dane wybranego wagonu.", "Edycja zakończona", false);
                };
                btnUsun.Click += (s, e) =>
                {
                    if (dgvWagony.CurrentRow != null && dgvWagony.CurrentRow.Index >= 0)
                    {
                        dgvWagony.Rows.Remove(dgvWagony.CurrentRow);
                        ZapiszWagonyDoPliku(sciezkaWagony, dgvWagony);
                    }
                };
                bool sortTypRosnaco = true;
                btnSortujTyp.Click += (s, e) =>
                {
                    dgvWagony.Sort(dgvWagony.Columns["Typ"], sortTypRosnaco ? ListSortDirection.Ascending : ListSortDirection.Descending);
                    sortTypRosnaco = !sortTypRosnaco;
                };
                bool sortSeriaRosnaco = true;
                btnSortujSeria.Click += (s, e) =>
                {
                    dgvWagony.Sort(dgvWagony.Columns["SeriaPKP"], sortSeriaRosnaco ? ListSortDirection.Ascending : ListSortDirection.Descending);
                    sortSeriaRosnaco = !sortSeriaRosnaco;
                };
                btnImport.Click += (s, e) =>
                {
                    using (OpenFileDialog ofd = new OpenFileDialog
                    {
                        Filter = "Pliki tekstowe (*.txt)|*.txt",

                        InitialDirectory = AppDomain.CurrentDomain.BaseDirectory,
                        Title = "Wybierz plik z katalogiem wagonów"
                    })
                    {
                        if (ofd.ShowDialog() == DialogResult.OK)
                        {
                            int ile = WczytajWagonyZPliku(ofd.FileName, dgvWagony, true);
                            ZapiszWagonyDoPliku(sciezkaWagony, dgvWagony);
                            PokazDuzyKomunikat($"Zaimportowano {ile} wagonów do katalogu!", "Import zakończony", false);
                        }
                    }
                };
                btnEksport.Click += (s, e) =>
                {
                    using (SaveFileDialog sfd = new SaveFileDialog
                    {
                        Filter = "Pliki tekstowe (*.txt)|*.txt",

                        DefaultExt = "txt",
                        AddExtension = true,
                        FileName = "wagon.txt",
                        InitialDirectory = AppDomain.CurrentDomain.BaseDirectory
                    })
                    {
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            ZapiszWagonyDoPliku(sfd.FileName, dgvWagony);
                            PokazDuzyKomunikat($"Wyeksportowano katalog ({dgvWagony.Rows.Count} pozycji) do pliku:\n{sfd.FileName}", "Eksport zakończony", false);
                        }
                    }
                };
                okno.Controls.Add(dgvWagony);
                okno.Controls.Add(grpDane);
                okno.Controls.Add(pnlTytulWin2000);
                okno.Controls.Add(pnlDol);
                WczytajWagonyZPliku(sciezkaWagony, dgvWagony, false);
                okno.ShowDialog(this);
            }
        }
        private void UtworzDomyslnyPlikWagonowJesliBrak()
        {
            if (!File.Exists(sciezkaWagony))
            {
                File.WriteAllLines(sciezkaWagony, new string[] {
"# SeriaPKP;Typ;Tor;Mp;Im;Dl.;Obc.m.;Kl.;Ogrzew.;Sprzeg;Vmax;Producent;Rok",
"Bhp;Görlitz 77;1435;135;16;73.4;28;2;Par./El.;Śrubowy;120;VEB Waggonbau Görlitz;1977",
"Bdhpumn;Görlitz 89;1435;42;4;26.8;10;2;Nawiewne;Śrubowy;120;VEB Waggonbau Görlitz;1989",
"Bd;111A;1435;39;4;24.5;8;2;Par./El.;Śrubowy;160;HCP Poznań;1985"
}, Encoding.UTF8);
            }
        }
        private int WczytajWagonyZPliku(string sciezka, DataGridView dgv, bool dopiszDoIstniejacych)
        {
            if (!File.Exists(sciezka)) return 0;
            if (!dopiszDoIstniejacych) dgv.Rows.Clear();
            string[] linie = File.ReadAllLines(sciezka, Encoding.UTF8);
            int licznik = 0;
            foreach (string surowa in linie)
            {
                string t = surowa.Trim();
                if (string.IsNullOrWhiteSpace(t) || t.StartsWith("#")) continue;
                string[] cz = t.Split(';');
                if (cz.Length < 13) continue;
                dgv.Rows.Add(
                PobierzElement(cz, 0), PobierzElement(cz, 1), PobierzElement(cz, 2),
                PobierzElement(cz, 3), PobierzElement(cz, 4), PobierzElement(cz, 5),
                PobierzElement(cz, 6), PobierzElement(cz, 7), PobierzElement(cz, 8),
                PobierzElement(cz, 9), PobierzElement(cz, 10), PobierzElement(cz, 11),
                PobierzElement(cz, 12)
                );
                licznik++;
            }
            return licznik;
        }
        private void ZapiszWagonyDoPliku(string sciezka, DataGridView dgv)
        {
            string[] linie = new string[dgv.Rows.Count + 1];
            linie.SetValue("# SeriaPKP;Typ;Tor;Mp;Im;Dl.;Obc.m.;Kl.;Ogrzew.;Sprzeg;Vmax;Producent;Rok", 0);
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                DataGridViewRow r = dgv.Rows[i];
                string[] pola = (string[])Array.CreateInstance(typeof(string), 13);
                for (int c = 0; c < 13; c++)
                {
                    pola.SetValue(Komorka(r, c).Replace(";", ","), c);
                }
                linie.SetValue(string.Join(";", pola), i + 1);
            }
            File.WriteAllLines(sciezka, linie, Encoding.UTF8);
        }
        private class OknoWin2000 : Form
        {
            public void DopasujDoEkranuRoboczego()
            {
                this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            }
        }
    }
}