# OT Obliczenia Trakcyjne SKPZ 1989 – Aplikacja do obliczeń trakcyjnych i symulacji czasu jazdy pociągów (PKP)

**PL:** **OT Obliczenia Trakcyjne SKPZ 1989** to darmowa aplikacja desktopowa (Windows / C#) do wykonywania obliczeń trakcyjnych oraz symulacji czasu jazdy pociągów na sieci kolejowej PKP. Program wykorzystuje historyczną bazę taboru z 1989 roku oraz pozwala na łatwe dodawanie własnych tras i współczesnych pojazdów trakcyjnych (w tym z napędem asynchronicznym).

**EN:** **OT Traction Calculations SKPZ 1989** – a free Windows desktop application for railway traction calculations and train running time simulations across the Polish PKP network using 1989 rolling stock, with support for adding custom routes and modern traction vehicles.

## Pobieranie i uruchomienie / Download & How to Run
* **Gotowy program (Windows):** Pobierz najnowszą paczkę `.zip` z zakładki **[Releases](../../releases)**, rozpakuj wszystkie pliki do jednego folderu (nie uruchamiaj bezpośrednio z archiwum `.zip`, aby działał zapis baz danych) i uruchom `OTSKPZ1989+.exe`.
* **Ready-to-run app (Windows):** Download the latest `.zip` archive from **[Releases](../../releases)**, extract all files into one folder (do not run directly from inside the `.zip` archive so database saving works properly), and run `OTSKPZ1989+.exe`.



## Nowości w wersji 4.0 / What's New in v4.0
* **PL:** Interfejs w stylu Windows 2000 oraz zakładka **Wzory** (otwierająca dokumentację wzorów `Wzory.docx`).
* **PL:** Obsługa pliku `rodzpoc.txt` (własne skróty rodzajów pociągów i opóźnienia hamowania `a_h`) z możliwością szybkiego importu.
* **PL:** Rozbudowany **Katalog Wagonów** (`wagon.txt`) z możliwością dodawania, edycji, sortowania oraz importu/eksportu.
* **PL:** Generator trasy powrotnej (`⇄ Trasa powrót`), obsługa kodu `ZMIANA_LINII/TORU_UKRYJ` oraz pola: Nr pociągu, Nr międzynarodowy, Nazwa pociągu i V Max.
* **EN:** Windows 2000 style interface and a **Wzory** (Formulas) tab opening `Wzory.docx`.
* **EN:** Support for `rodzpoc.txt` (custom train category abbreviations and braking deceleration `a_h`) with quick import.
* **EN:** Expanded **Wagon Catalog** (`wagon.txt`) with adding, editing, sorting, and import/export.
* **EN:** Return route generator (`⇄ Trasa powrót`), `ZMIANA_LINII/TORU_UKRYJ` code support, and additional train metadata fields.


## English – Rolling Stock File Format & Rules

The rolling stock database is stored as a semicolon-separated (`;`) text/CSV file. Each line represents a single traction vehicle.
<img width="1917" height="1015" alt="Zrzut ekranu 2026-12-09 102548" src="https://github.com/user-attachments/assets/4f6c22b1-b2bc-464e-8462-1ec2f27bd756" />

### File Structure (Columns)
`Seria;Typ(LOK/ZT);Opory(E/S/P/Klasyczne/Nowoczesne/HS/HS+);STA(T/N/P);P_Parowa;P_Spalinowa;P_3kV;P_25kV;Masa_Prozny_t;Masa_Ladowny_t;Tender_t;Dlugosc_m;L_osi;N_napednych;Vmax_kmh;PsiA;RodzinaTW;Uwagi`

* **Seria:** Vehicle class/series name (e.g., `EP09`, `EN57`, `Ty2`).
* **Typ:** Vehicle type (`LOK` – locomotive, `ZT` – multiple unit).
* **Opory:** Rolling resistance profile (`E` – electric, `S` – diesel, `P` – steam, `Klasyczne`, `Nowoczesne`, `HS`, `HS+`).
* **STA:** Automatic Train Control / signaling system (`T` – Yes, `N` – No, `P` – Steam/Other).
* **P_Parowa / P_Spalinowa / P_3kV / P_25kV:** Power output [kW] for the respective traction type (leave empty if not applicable, keep the `;` separators).
* **Masa_Prozny_t / Masa_Ladowny_t / Tender_t:** Empty mass, loaded mass, and tender mass in metric tons.
* **Dlugosc_m:** Vehicle length in meters.
* **L_osi / N_napednych:** Total number of axles and number of powered axles.
* **Vmax_kmh:** Maximum speed in km/h.
* **PsiA:** Adhesion/traction curve parameter.
* **RodzinaTW:** Optional vehicle family identifier allowing multiple-unit operation between compatible series.
* **Uwagi:** Additional notes. *(Note: For vehicles with `STA = T`, an empty `PsiA` field automatically defaults to `0.36`)*.


### Important Rules for Adding New Vehicles
1. **Do NOT fill in `PsiA` for classic vehicles:** The `PsiA` parameter is reserved **strictly for modern traction vehicles with asynchronous motors** (AC traction). For steam locomotives, classic diesel/electric locomotives, and older multiple units (e.g., EN57, EU07), leave this field blank (keep the trailing semicolon `;` at the end of the line).
2. **Use dot (`.`) as decimal separator:** For example, `78.2` instead of `78,2`.
3. **Preserve all semicolons:** Even if a column is empty (like unused power columns), do not delete the `;` delimiters.

---

## Polski – Format pliku taboru i zasady edycji

Baza taboru jest zapisana w pliku tekstowym/CSV z separatorem w postaci średnika (`;`). Każdy wiersz odpowiada jednemu pojazdowi trakcyjnemu.

### Struktura pliku (kolumny)
`Seria;Typ(LOK/ZT);Opory(E/S/P/Klasyczne/Nowoczesne/HS/HS+);STA(T/N/P);P_Parowa;P_Spalinowa;P_3kV;P_25kV;Masa_Prozny_t;Masa_Ladowny_t;Tender_t;Dlugosc_m;L_osi;N_napednych;Vmax_kmh;PsiA;RodzinaTW;Uwagi`

* **Seria:** Oznaczenie serii pojazdu (np. `EP09`, `EN57`, `Ty2`).
* **Typ:** Rodzaj pojazdu (`LOK` – lokomotywa, `ZT` – zespół trakcyjny).
* **Opory:** Charakterystyka oporów ruchu (`E` – elektrowóz, `S` – spalinowóz, `P` – parowóz, `Klasyczne`, `Nowoczesne`, `HS`, `HS+`).
* **STA:** Wyposażenie w systemy bezpieczeństwa/sterowania (`T` – Tak, `N` – Nie, `P` – Parowe/Inne).
* **P_Parowa / P_Spalinowa / P_3kV / P_25kV:** Moc [kW] dla danego rodzaju napędu (pola niedotyczące pojazdu zostawiamy puste, zachowując średniki).
* **Masa_Prozny_t / Masa_Ladowny_t / Tender_t:** Masa służbowa/próżnego, masa ładowny oraz masa tendra w tonach.
* **Dlugosc_m:** Długość pojazdu w metrach.
* **L_osi / N_napednych:** Całkowita liczba osi oraz liczba osi napędnych.
* **Vmax_kmh:** Prędkość maksymalna w km/h.
* **PsiA:** Współczynnik przyczepności / charakterystyki trakcyjnej.
* **RodzinaTW:** Opcjonalny identyfikator rodziny pojazdów umożliwiający łączenie różnych serii w trakcję wielokrotną.
* **Uwagi:** Dodatkowe informacje o pojeździe. *(Uwaga: Dla pojazdów z `STA = T` puste pole `PsiA` przyjmuje domyślnie wartość `0.36`)*.
* [Skróty nazw pociągów według rodzaju – Instrukcja o rozkładzie jazdy pociągów R-11 (1979 r.)](./Skróty%20nazw%20pociągów%20według%20rodzaju%20Instrukcja%20o%20rozkładzie%20jazdy%20pociągów%20R-11%201979%20r..docx)

### Ważne zasady przy dopisywaniu taboru
1. **Nie wpisuj wartości `PsiA` dla klasycznego taboru:** Parametr `PsiA` jest przeznaczony **wyłącznie dla nowoczesnych pojazdów trakcyjnych z napędem asynchronicznym**. Dla parowozów, klasycznych lokomotyw spalinowych/elektrycznych oraz starszych EZT (np. EU07, EN57) pole to musi pozostać puste (należy jednak zachować średnik `;` na końcu wiersza).
2. **Używaj kropki (`.`) w ułamkach:** Wartości dziesiętne zapisuj z kropką, np. `78.2`.
3. **Zachowuj komplet średników:** Nawet jeśli pojazd nie korzysta z danej kolumny mocy, nie usuwaj rozdzielających ją średników.

## Źródła danych taborowych / Rolling Stock Data Sources

**PL:**
Aktualne dane techniczne oraz parametry trakcyjne współczesnych pojazdów zarejestrowanych na sieci kolejowej w Polsce (niezbędne do uzupełnienia bazy taboru) znajdują się w **Załączniku nr 13** (*Wykaz zarejestrowanych pojazdów trakcyjnych w aplikacji ISZTP i SKRJ – Obliczenia trakcyjne*) do aktualnego Regulaminu sieci PKP Polskie Linie Kolejowe S.A.:
👉https://www.plk-sa.pl/udostepnianie-infrastruktury-kolejowej/zasady-udostepniania-infrastruktury-kolejowej/regulamin-sieci/regulamin-sieci-2025/2026/

Rodzaje pociągów  Skróty rodzajów pociągów stosowane w konstrukcji rozkładów jazdy  Regulamin sieci  B. ZAŁĄCZNIKI 6.3. Wzór wniosku o przydzielenie trasy pociągu z instrukcją wypełniania wniosku
https://www.plk-sa.pl/udostepnianie-infrastruktury-kolejowej/zasady-udostepniania-infrastruktury-kolejowej/regulamin-sieci/regulamin-sieci-2025/2026/

**EN:**
Up-to-date technical data and traction parameters for modern traction units registered on the Polish railway network (to be used when expanding the rolling stock database) can be found in **Annex 13** (*List of registered traction units in the ISZTP and SKRJ application – Traction Assessment*) to the current PKP Polskie Linie Kolejowe S.A. Network Statement:
👉https://en.plk-sa.pl/for-customers-and-partners/the-rules-for-allocating-train-paths/network-statement-2025/2026/

Abbreviations of types of trains used in construction of timetables  NETWORK STATEMENT  B. ANNEXES 6.3. Template of the Application for train path allocation – timetable 2025/2026 and instructions about filling-up the Application
https://en.plk-sa.pl/for-customers-and-partners/the-rules-for-allocating-train-paths/network-statement-2025/2026/

