# Ako funguje kód – prehľad na prezentáciu

## 1. Čo sa stane po spustení (krok za krokom)

1. **`Program.cs` → `Main()`** – štart programu. `Application.Run(new HlavnyFormular())` otvorí hlavné okno.
2. **Konštruktor `HlavnyFormular()`**
   - `InitializeComponent()` vytvorí všetky prvky okna (kód je v `HlavnyFormular.Designer.cs`),
   - `NastavVzhlad()` nastaví farby a štýly (`HlavnyFormular.Vzhlad.cs`),
   - naplní ComboBoxy predmetmi a typmi a nastaví ToolTipy.
3. **Udalosť `HlavnyFormular_Load`** – keď sa okno zobrazí:
   - `spravca.Nacitaj()` načíta úlohy zo súboru JSON,
   - `ObnovZobrazenie()` ich vykreslí do tabuľky,
   - `SkontrolujPripomienky()` upozorní na blížiace sa termíny a spustí sa `Timer`.
4. Potom aplikácia **čaká na používateľa**. Každé kliknutie spustí príslušnú metódu (udalosť).
5. **Pri zatvorení** (`HlavnyFormular_FormClosing`) sa všetko uloží.

## 2. Súbory a ich úloha

| Súbor | Čo v ňom je | Prirovnanie |
|---|---|---|
| `Uloha.cs` | údaje jednej úlohy (názov, predmet, termín...) | „kartička“ s informáciami |
| `SpravcaUloh.cs` | zoznam úloh, uloženie/načítanie JSON, export CSV | „šuplík“, kde sú kartičky uložené |
| `HlavnyFormular.cs` | čo sa stane po kliknutí, kontrola vstupov, filtre, pripomienky | „mozog“ aplikácie |
| `HlavnyFormular.Designer.cs` | kde je ktoré tlačidlo, aké je veľké, aký má text | „kostra“ okna |
| `HlavnyFormular.Vzhlad.cs` | farby, písma, štýl tlačidiel a tabuľky | „oblečenie“ okna |

**Prečo je to rozdelené?** Každý súbor má jednu zodpovednosť. Keď chcem zmeniť farbu, nemusím hľadať v logike. Keď chcem zmeniť ukladanie, nemusím meniť okno.

## 3. Najdôležitejšie metódy (v `HlavnyFormular.cs`)

| Metóda | Čo robí |
|---|---|
| `btnPridat_Click` | skontroluje vstupy → vytvorí `Uloha` → pridá do zoznamu → uloží → obnoví tabuľku |
| `OverVstupy` | kontrola vstupov; pri chybe zobrazí `ErrorProvider` (červený výkričník) |
| `ObnovZobrazenie` | vymaže tabuľku a naplní ju znova, nastaví farby riadkov, ProgressBar, kalendár a hlavičku |
| `ZobrazeneUlohy` | vráti úlohy podľa filtrov (Všetky/Nesplnené/Hotové, hľadanie, deň v kalendári) |
| `SkontrolujPripomienky` | nájde úlohy na dnes/zajtra a zobrazí bublinu cez `NotifyIcon` |
| `NacitajUlohuDoFormulara` / `PrenesFormularDoUlohy` | presun údajov medzi formulárom a objektom `Uloha` (úprava) |
| `FarbaRiadku`, `TextZostava` | farba riadku a text „o 3 dni“ / „DNES!“ / „po termíne“ |

## 4. Komponenty a kde sú použité

| Komponent | Kde / načo |
|---|---|
| `TextBox` | názov, poznámka, hľadanie |
| `ComboBox` | predmet (dá sa aj písať), typ (iba výber) |
| `Button` | Pridať, Uložiť zmeny, Upraviť, Hotové, Odstrániť... |
| `Label`, `GroupBox`, `Panel` | popisy, zoskupenie, farebná hlavička |
| `RadioButton` | filter Všetky / Nesplnené / Hotové |
| `DateTimePicker` | výber termínu |
| `NumericUpDown` | priorita 1–5 (vyššie alebo nižšie číslo sa ani nedá zadať) |
| `DataGridView` | tabuľka úloh s farebnými riadkami |
| `MonthCalendar` | tučné dni = termíny, klik = filter podľa dňa |
| `ProgressBar` | percento hotových úloh |
| `MenuStrip`, `StatusStrip` | menu hore, stavový riadok dole |
| `ErrorProvider` | červený výkričník pri chybnom vstupe |
| `ToolTip` | nápoveda po podržaní myši |
| `NotifyIcon` | ikona pri hodinách + bublinové pripomienky |
| `Timer` | každú minútu (60 000 ms) skontroluje termíny |
| `SaveFileDialog` | okno „Uložiť ako“ pri exporte do CSV |

## 5. Ošetrenie nesprávnych vstupov (metóda `OverVstupy`)

- prázdny názov alebo kratší ako 3 znaky (dlhší ako 80 znakov sa ani nedá napísať, `MaxLength = 80`),
- prázdny predmet alebo predmet s číslicami,
- termín novej úlohy v minulosti alebo viac ako rok dopredu,
- rovnaká úloha (názov + predmet + termín) už existuje,
- mazanie sa vždy potvrdzuje (`MessageBox` Áno/Nie),
- chyby so súborom sú v `try/catch`, takže program nespadne.

## 6. Pojmy, na ktoré sa môže učiteľ opýtať

- **Udalosť (event)** – niečo, čo sa stane (klik, zmena textu, tik časovača). V Designer.cs je napríklad `btnPridat.Click += btnPridat_Click`, čo znamená „pri kliknutí zavolaj túto metódu“.
- **`sender` a `e`** – `sender` je prvok, ktorý udalosť vyvolal, `e` sú doplňujúce údaje (napr. stlačená klávesa).
- **`partial class`** – jedna trieda rozdelená do viacerých súborov.
- **`try / catch`** – zachytenie chyby, aby program nespadol.
- **LINQ (`Where`, `OrderBy`, `Count`, `Any`)** – krátky zápis na filtrovanie a triedenie zoznamov.
- **Lambda `u => !u.Hotova`** – krátka funkcia: „pre úlohu `u` vráť, či nie je hotová“.
- **`? :`** – skrátený `if`: `podmienka ? ak_áno : ak_nie`.
- **`null`** – „nič“, premenná zatiaľ neobsahuje žiadny objekt.
- **JSON** – textový formát, v ktorom sú úlohy uložené (`%AppData%\PlanovacUloh\ulohy.json`).
- **`Tag`** – „vrecko“ na riadku tabuľky, kde si pamätáme, ktorej úlohe riadok patrí.
