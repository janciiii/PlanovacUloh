using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace PlanovacUloh
{
    /// <summary>
    /// Trieda SpravcaUloh sa stará o zoznam úloh a o ich ukladanie na disk.
    /// Formulár s ňou len "komunikuje" – vďaka tomu je kód s oknom
    /// oddelený od kódu, ktorý pracuje so súbormi.
    /// </summary>
    public class SpravcaUloh
    {
        // Zoznam všetkých úloh, ktoré má aplikácia v pamäti.
        // List<Uloha> = zoznam, do ktorého môžeme pridávať (Add) a mazať (Remove) úlohy.
        // "private set" = formulár môže zoznam čítať a meniť jeho obsah,
        // ale celý zoznam nahradiť iným môže iba táto trieda (pri načítaní zo súboru).
        public List<Uloha> Ulohy { get; private set; } = new List<Uloha>();

        // Cesta k súboru, kde sú úlohy uložené (iba { get; } = po nastavení v konštruktore sa nemení).
        // Používame priečinok AppData používateľa (napr. C:\Users\Meno\AppData\Roaming),
        // pretože tam má program vždy právo zapisovať.
        public string CestaKSuboru { get; }

        // Nastavenie formátu JSON – WriteIndented = pekne odsadený, čitateľný súbor.
        private static readonly JsonSerializerOptions nastaveniaJson = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        /// <summary>
        /// Konštruktor – pripraví cestu k súboru a vytvorí priečinok, ak ešte neexistuje.
        /// </summary>
        public SpravcaUloh()
        {
            string priecinok = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PlanovacUloh");

            Directory.CreateDirectory(priecinok); // ak už existuje, nič sa nestane
            CestaKSuboru = Path.Combine(priecinok, "ulohy.json");
        }

        /// <summary>
        /// Načíta úlohy zo súboru JSON.
        /// Ak súbor neexistuje (prvé spustenie), zoznam ostane prázdny.
        /// Ak je súbor poškodený, odloží ho bokom ako zálohu a oznámi chybu.
        /// </summary>
        public void Nacitaj()
        {
            if (!File.Exists(CestaKSuboru))
            {
                Ulohy = new List<Uloha>();
                return;
            }

            try
            {
                string obsah = File.ReadAllText(CestaKSuboru, Encoding.UTF8);

                // Deserialize premení text JSON späť na zoznam objektov Uloha.
                // Ak je súbor prázdny, vráti null – vtedy použijeme prázdny zoznam.
                List<Uloha> nacitane = JsonSerializer.Deserialize<List<Uloha>>(obsah, nastaveniaJson);
                Ulohy = nacitane ?? new List<Uloha>();
            }
            catch (JsonException)
            {
                // Súbor nemá správny formát (niekto ho napr. ručne pokazil).
                // Nechceme ho prepísať a stratiť údaje, preto ho premenujeme na zálohu.
                string zaloha = CestaKSuboru + ".poskodeny_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                File.Move(CestaKSuboru, zaloha);
                Ulohy = new List<Uloha>();

                throw new InvalidDataException(
                    "Súbor s úlohami bol poškodený. Bol odložený ako záloha:\n" + zaloha);
            }
        }

        /// <summary>
        /// Uloží všetky úlohy do súboru JSON.
        /// Najprv zapisuje do dočasného súboru a až potom ho premenuje –
        /// ak by program spadol uprostred zápisu, pôvodný súbor zostane celý.
        /// </summary>
        public void Uloz()
        {
            string json = JsonSerializer.Serialize(Ulohy, nastaveniaJson);
            string docasnySubor = CestaKSuboru + ".tmp";

            File.WriteAllText(docasnySubor, json, Encoding.UTF8);
            File.Move(docasnySubor, CestaKSuboru, true); // true = prepíš starý súbor
        }

        /// <summary>
        /// Vyexportuje zadané úlohy do súboru CSV, ktorý sa dá otvoriť v Exceli.
        /// Ako oddeľovač používame bodkočiarku, lebo slovenský Excel ju očakáva.
        /// </summary>
        public void ExportujDoCsv(string cesta, IEnumerable<Uloha> ulohy)
        {
            StringBuilder sb = new StringBuilder();

            // Prvý riadok = hlavička stĺpcov.
            sb.AppendLine("Názov;Predmet;Typ;Termín;Priorita;Stav;Poznámka");

            foreach (Uloha u in ulohy)
            {
                sb.AppendLine(string.Join(";",
                    UpravPreCsv(u.Nazov),
                    UpravPreCsv(u.Predmet),
                    UpravPreCsv(u.Typ),
                    u.Termin.ToString("dd.MM.yyyy"),
                    u.Priorita.ToString(),
                    u.Hotova ? "Hotové" : "Nesplnené",
                    UpravPreCsv(u.Poznamka)));
            }

            // UTF8Encoding(true) pridá na začiatok súboru značku BOM,
            // vďaka ktorej Excel správne zobrazí slovenskú diakritiku.
            File.WriteAllText(cesta, sb.ToString(), new UTF8Encoding(true));
        }

        /// <summary>
        /// Pripraví text tak, aby nepokazil štruktúru CSV.
        /// Ak text obsahuje bodkočiarku, úvodzovky alebo nový riadok,
        /// celý ho dáme do úvodzoviek a vnútorné úvodzovky zdvojíme.
        /// </summary>
        private static string UpravPreCsv(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            bool trebaUvodzovky = text.Contains(';') || text.Contains('"') ||
                                  text.Contains('\n') || text.Contains('\r');

            if (!trebaUvodzovky)
                return text;

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }
}
