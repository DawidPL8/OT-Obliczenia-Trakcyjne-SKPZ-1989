
OT Obliczenia Trakcyjne SKPZ 1989+ – Aplikacja do obliczeń trakcyjnych i symulacji czasu jazdy pociągów (PKP)

PL: OT Obliczenia Trakcyjne SKPZ 1989+ to darmowa aplikacja desktopowa (Windows / C#) do wykonywania obliczeń trakcyjnych oraz symulacji czasu jazdy pociągów na sieci kolejowej PKP. Program wykorzystuje historyczną bazę taboru z 1989 roku oraz pozwala na łatwe tworzenie własnych tras, katalogowanie wagonów i dodawanie współczesnych pojazdów trakcyjnych (w tym wielosystemowych, hybrydowych i z napędem asynchronicznym).
EN: OT Traction Calculations SKPZ 1989+ is a free Windows desktop application (C#) for railway traction calculations and train running time simulations across the Polish PKP network. It includes the historical 1989 rolling stock database while allowing easy creation of custom routes, wagon catalogs, and modern traction vehicles (including multi-system, hybrid, and asynchronous AC drives).
<img width="1917" height="1017" alt="OTSKPZ1989+ v 5 0  screen" src="https://github.com/user-attachments/assets/256281bc-7d53-4a17-9954-b2c5ff36016e" />

Pobieranie i uruchomienie / Download & How to Run

• PL – Gotowy program (Windows): Pobierz najnowszą paczkę .zip z zakładki Releases, rozpakuj wszystkie pliki do jednego folderu (nie uruchamiaj programu bezpośrednio z archiwum .zip, aby działał zapis baz danych .txt) i uruchom OTSKPZ1989+.exe.
• EN – Ready-to-run app (Windows): Download the latest .zip archive from Releases, extract all files into a single folder (do not run directly from inside the .zip archive so .txt database saving works properly), and run OTSKPZ1989+.exe.

Główne funkcje i nowości / Key Features & What's New

• PL:
	• Kompletny interfejs użytkownika: Dedykowane zakładki Obliczenia, Trasa, Tabor, Wagony, Wzory (Wzory.docx), Przewoźnik, Pomoc oraz Administrator (diagnostyka i walidacja struktury plików danych .txt).
	• Wbudowane edytory baz danych: Dodawanie, edycja, sortowanie oraz import/eksport pojazdów trakcyjnych (tabor.txt), wagonów (wagon.txt), przewoźników (przewoznicy.txt) oraz rodzajów pociągów (rodzpoc.txt) bezpośrednio w oknie programu (obsługa zarówno kropki ., jak i przecinka , w ułamkach).
	• Zaawansowany generator tras: Obsługa kilometrażu łamanego na stacjach węzłowych (KmWjazdu/KmWyjazdu), generator trasy powrotnej (⇄ Trasa powrót), automatyczne zaciąganie ograniczeń prędkości (OGR) na długość składu, próby hamulców w biegu (TKM) oraz przejazdów przez rozjazdy (ZMIANA_LINII/TORU, ZMIANA_LINII/TORU_UKRYJ).
	• Trakcja wielokrotna i podsyły: Obsługa do 3 pojazdów w składzie (Trakcja wielokrotna, Doprzęg, Popychacz) z automatycznym rozpoznawaniem rodzin sprzęgów (RodzinaTW) oraz domyślnym współczynnikiem PsiA = 0.36 dla nowoczesnych pojazdów z kontrolą poślizgu (STA = T).
	• Walidacja danych i eksport wyników: Zabezpieczenia przed niekompletnym zapisem (wymagany rozkład jazdy i numer pociągu przy eksporcie wyników oraz sprawdzenie parametrów i mocy przy dodawaniu taboru).
• EN:
	• Complete User Interface: Dedicated tabs for Calculations, Route, Rolling Stock, Wagons, Formulas (Wzory.docx), Operator, Help, and Administrator (built-in .txt data structure diagnostics).
	• Built-in Database Editors: Add, edit, sort, and import/export traction units (tabor.txt), wagons (wagon.txt), operators (przewoznicy.txt), and train categories (rodzpoc.txt) directly in the app (supports both . and , decimal separators).
	• Advanced Route Generator: Support for broken chainage at junction stations (EntryKm/ExitKm), return route generator (⇄ Trasa powrót), train-length speed restriction enforcement (OGR), running brake tests (TKM), and turnout speed limits (ZMIANA_LINII/TORU).
	• Multiple-Unit & Banking Operations: Support for up to 3 traction vehicles (Multiple-unit, Double-heading, Banking) with automatic coupling family matching (RodzinaTW) and default PsiA = 0.36 for modern slip-controlled units (STA = T).
	• Data Validation & Export: Built-in checks preventing incomplete exports (requiring timetable period and train number) and verifying vehicle parameters/power outputs before saving.

Format pliku taboru (tabor.txt) / Rolling Stock File Format

PL: Baza taboru jest zapisana w pliku tekstowym UTF-8 z separatorem w postaci średnika (;). Każdy wiersz opisuje jeden pojazd trakcyjny (15 kolumn obowiązkowych + 3 opcjonalne):
EN: The rolling stock database is stored as a semicolon-separated (;) UTF-8 text file. Each line represents a single traction vehicle (15 required columns + 3 optional):Seria;Typ;Opory;STA;P_P;P_S;P_3kVDC;P_25kVAC;Mp;Ml;Tender;Dl.;Losi;nN;Vmax;PsiA;RodzinaTW;Uwagi
• Seria: Oznaczenie serii pojazdu / Vehicle class (np. EU07, ST44, Ty2, EN57, 111Ed Gama).
• Typ: LOK (lokomotywa / locomotive) lub ZT (zespół trakcyjny / multiple unit).
• Opory: Profil oporów ruchu / Resistance profile (E, S, P dla LOK; Klasyczne, Nowoczesne, HS, HS+ dla ZT).
• STA: Układ kontroli przyczepności / Slip control (T = nowoczesny z PsiA, domyślnie 0.36; N = klasyczny bez PsiA; P = parowóz).
• P_P / P_S / P_3kVDC / P_25kVAC: Moc ciągła [kW] dla danego rodzaju trakcji (puste, jeśli nie dotyczy; przy dodawaniu pojazdu wymagana jest co najmniej jedna moc > 0 kW).
• Mp / Ml / Tender: Masa próżnego [t], masa ładowny [t] (dla LOK równa Mp) oraz masa tendra [t] (tylko parowozy z tendrem, inaczej 0).
• Dl. / Losi / nN / Vmax: Długość ze zderzakami [m], całkowita liczba osi, liczba osi napędnych oraz prędkość maksymalna [km/h].
• PsiA / RodzinaTW / Uwagi: Opcjonalny współczynnik przyczepności (dla STA = T), kod rodziny sterowania wielokrotnego (np. PESA_SA) oraz uwagi opisowe.

Źródła danych taborowych i ruchowych / Reference Data Sources

• PL – Wykaz pojazdów trakcyjnych (PKP PLK S.A.): Aktualne parametry techniczne pojazdów zarejestrowanych w aplikacjach ISZTP i SKRJ znajdują się w Załączniku nr 13 do Regulaminu sieci PKP PLK S.A.:
👉 Regulamin sieci PKP PLK S.A. 2025/2026
• PL – Skróty rodzajów pociągów: Wykaz współczesnych skrótów rodzajów pociągów znajduje się w Załączniku nr 6.3 (Wzór wniosku o przydzielenie trasy pociągu z instrukcją wypełniania), natomiast historyczne oznaczenia ujęto w załączonym pliku Skróty nazw pociągów według rodzaju – Instrukcja R-11 (1979 r.).
• EN – Registered Traction Units (PKP PLK S.A.): Up-to-date technical parameters for traction vehicles registered in ISZTP and SKRJ are available in Annex 13 of the PKP PLK S.A. Network Statement:
👉 PKP PLK S.A. Network Statement 2025/2026
• EN – Train Category Abbreviations: Current train type abbreviations are listed in Annex 6.3 (Template of the Application for train path allocation and instructions).
