# Plánovač školských úloh

Aplikácia vo **Windows Forms (C#, .NET 8)**, ktorá pomáha žiakom nezabudnúť na domáce úlohy, testy, projekty a skúšania.

## Aký problém rieši

Žiak má veľa predmetov a termíny sú roztrúsené v zošitoch, v EduPage a v hlave. Ľahko sa stane, že sa na test zabudne.
Aplikácia:

- eviduje všetky povinnosti na jednom mieste (predmet, typ, termín, priorita, poznámka),
- **farebne zvýrazní** úlohy po termíne (červená), na dnes/zajtra (oranžová) a do 3 dní (žltá),
- v **kalendári** tučne vyznačí dni s termínmi; kliknutím na deň sa zobrazia úlohy z toho dňa,
- **sama pripomenie** blížiaci sa termín bublinou pri hodinách – aj keď je okno minimalizované,
- ukazuje **percento splnených úloh** (motivácia),
- umožňuje vyhľadávanie, filtrovanie a **export do CSV** (Excel),
- údaje sa automaticky ukladajú do `%AppData%\PlanovacUloh\ulohy.json`.

## Použité komponenty

| Komponent | Na čo slúži v aplikácii |
|---|---|
| `TextBox` | názov úlohy, poznámka (viacriadkový), vyhľadávanie |
| `ComboBox` | výber predmetu (aj vlastný) a typu úlohy |
| `Button` | pridanie, úprava, uloženie, označenie ako hotové, odstránenie |
| `Label` | popisy polí, text s počtom splnených úloh |
| `GroupBox` | zoskupenie formulára a filtrov |
| `RadioButton` | filter Všetky / Nesplnené / Hotové |
| `DateTimePicker` | výber termínu |
| `NumericUpDown` | priorita 1 – 5 |
| `DataGridView` | tabuľka so zoznamom úloh, farebné riadky |
| `MonthCalendar` | prehľad termínov v kalendári, filter podľa dňa |
| `ProgressBar` | percento hotových úloh |
| `MenuStrip` | menu Súbor / Úlohy / Pomoc |
| `StatusStrip` | stavový riadok s informáciou o poslednej akcii |
| `ErrorProvider` | zobrazenie chýb pri nesprávnom vstupe (červený výkričník) |
| `ToolTip` | nápoveda po podržaní myši |
| `NotifyIcon` | ikona pri hodinách + bublinové pripomienky |
| `Timer` | každú minútu kontroluje blížiace sa termíny |
| `SaveFileDialog` | výber, kam uložiť export CSV |
| `MessageBox` | potvrdenie mazania, chybové hlásenia |

## Ošetrenie vstupov

- názov je povinný, min. 3 a max. 80 znakov,
- predmet je povinný a nesmie obsahovať číslice,
- termín novej úlohy nesmie byť v minulosti a najviac rok dopredu,
- nedá sa pridať rovnaká úloha (rovnaký názov, predmet aj termín) dvakrát,
- priorita je obmedzená na 1 – 5 priamo komponentom `NumericUpDown`,
- mazanie vyžaduje potvrdenie,
- chyby pri čítaní/zápise súboru (poškodený JSON, súbor otvorený v Exceli) aplikáciu neukončia, len zobrazia hlásenie. Poškodený súbor sa odloží ako záloha.

## Štruktúra projektu

| Súbor | Obsah |
|---|---|
| `Program.cs` | vstupný bod – spustí hlavné okno |
| `Uloha.cs` | trieda s údajmi o jednej úlohe |
| `SpravcaUloh.cs` | zoznam úloh, ukladanie/načítanie JSON, export CSV |
| `HlavnyFormular.cs` | logika okna – reakcie na tlačidlá, filtrovanie, pripomienky |
| `HlavnyFormular.Designer.cs` | rozmiestnenie komponentov v okne |
| `HlavnyFormular.Vzhlad.cs` | farebná paleta, písma a štýly (tlačidlá, tabuľka, hlavička) |

Podrobné vysvetlenie, ako kód funguje, je v súbore [AKO_FUNGUJE_KOD.md](AKO_FUNGUJE_KOD.md).

## Spustenie

1. Otvorte `PlanovacUloh.sln` vo Visual Studiu 2022 (s nainštalovaným .NET 8 SDK).
2. Stlačte **F5**.

Alebo z príkazového riadku:

```
dotnet run
```

## Ovládanie

- **Dvojklik / Enter** na riadku tabuľky – úprava úlohy
- **Delete** – odstránenie úlohy
- **Ctrl + E** – export do CSV
- Minimalizované okno sa skryje k hodinám, otvorí sa dvojklikom na ikonu
