using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PlanovacUloh
{
    /// <summary>
    /// Hlavné okno aplikácie "Plánovač školských úloh".
    ///
    /// Problém, ktorý aplikácia rieši: žiak má veľa predmetov a ľahko zabudne
    /// na domácu úlohu, test alebo termín odovzdania projektu. Aplikácia
    ///  - eviduje všetky povinnosti na jednom mieste,
    ///  - farebne zvýrazní tie, ktoré sú po termíne alebo sa blížia,
    ///  - v kalendári ukáže dni, kedy niečo treba odovzdať,
    ///  - sama upozorní (bublinou pri hodinách), keď je termín zajtra alebo dnes,
    ///  - ukazuje, koľko percent úloh je už splnených.
    ///
    /// Ako je trieda postavená:
    ///  - ": Form" znamená, že trieda DEDÍ od Form, takže je to okno so všetkým,
    ///    čo okno vie (titulok, zatvorenie, zmena veľkosti...).
    ///  - "partial" znamená, že trieda je rozdelená do 3 súborov:
    ///      HlavnyFormular.cs          – logika (tento súbor),
    ///      HlavnyFormular.Designer.cs – rozmiestnenie prvkov v okne,
    ///      HlavnyFormular.Vzhlad.cs   – farby a štýly.
    ///  - Aplikácia funguje na UDALOSTIACH: keď používateľ klikne na tlačidlo,
    ///    Windows zavolá metódu, ktorá je k tej udalosti priradená
    ///    (priradenie je v Designer.cs, napr. btnPridat.Click += btnPridat_Click).
    /// </summary>
    public partial class HlavnyFormular : Form
    {
        // ---------- Premenné (polia) triedy – existujú, kým je okno otvorené ----------

        // Objekt, ktorý drží zoznam úloh a vie ich uložiť/načítať zo súboru.
        // "readonly" = do premennej sa dá priradiť iba raz, neskôr ju omylom neprepíšeme.
        private readonly SpravcaUloh spravca = new SpravcaUloh();

        // Úloha, ktorú práve upravujeme. Ak je null, formulár slúži na pridanie NOVEJ úlohy.
        // Podľa tejto premennej sa aplikácia rozhoduje, či je v režime "pridávanie" alebo "úprava".
        private Uloha upravovanaUloha = null;

        // Dátum vybraný v kalendári. Ak je null, zobrazujeme úlohy zo všetkých dní.
        // Otáznik pri DateTime? znamená, že premenná môže mať aj hodnotu null
        // (obyčajný DateTime by musel mať vždy nejaký dátum).
        private DateTime? filterDatum = null;

        // Či už sme používateľovi raz povedali, že aplikácia beží na pozadí
        // (aby sa bublina nezobrazovala pri každej minimalizácii).
        private bool upozornenieNaPozadiZobrazene = false;

        /// <summary>
        /// Konštruktor – spustí sa pri vytvorení okna.
        /// InitializeComponent() vytvorí všetky ovládacie prvky (je v súbore .Designer.cs),
        /// potom doplníme hodnoty, ktoré sa nedajú pohodlne nastaviť v návrhári.
        /// </summary>
        public HlavnyFormular()
        {
            InitializeComponent();

            // Farby, písma a štýly prvkov (metóda je v súbore HlavnyFormular.Vzhlad.cs).
            NastavVzhlad();

            // Ikona okna a ikona v oblasti oznámení (používame systémové ikony,
            // aby projekt nepotreboval žiadne ďalšie súbory s obrázkami).
            Icon = SystemIcons.Application;
            notifyIcon.Icon = SystemIcons.Information;

            // Predvolené predmety – používateľ môže napísať aj vlastný.
            cmbPredmet.Items.AddRange(new object[]
            {
                "Matematika", "Slovenský jazyk", "Anglický jazyk", "Nemecký jazyk",
                "Informatika", "Fyzika", "Chémia", "Biológia", "Dejepis", "Geografia"
            });

            // Typy povinností – tu si používateľ môže iba vybrať, nič nové nenapíše.
            cmbTyp.Items.AddRange(new object[] { "Domáca úloha", "Test", "Projekt", "Ústne skúšanie" });

            VycistitFormular();
            NastavTooltipy();
        }

        // =====================================================================
        //  UDALOSTI OKNA (načítanie, zatvorenie, minimalizácia)
        //
        //  Každá metóda, ktorá reaguje na udalosť, má dva parametre:
        //    sender – prvok, ktorý udalosť vyvolal (napr. tlačidlo, na ktoré sa kliklo),
        //    e      – doplňujúce informácie o udalosti (napr. ktorá klávesa bola stlačená).
        // =====================================================================

        /// <summary>
        /// Spustí sa, keď sa okno prvýkrát zobrazí – načítame uložené úlohy.
        /// </summary>
        private void HlavnyFormular_Load(object sender, EventArgs e)
        {
            // try/catch: kód v "try" sa pokúsi vykonať. Ak nastane chyba (výnimka),
            // program nespadne, ale skočí do "catch", kde chybu ošetríme.
            try
            {
                spravca.Nacitaj();
            }
            catch (Exception ex)
            {
                // Program nespadne, iba používateľa informujeme a pokračujeme s prázdnym zoznamom.
                MessageBox.Show("Nepodarilo sa načítať uložené úlohy.\n\n" + ex.Message,
                    "Chyba pri načítaní", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Ak sú v uložených úlohách predmety, ktoré nie sú v zozname, doplníme ich.
            foreach (Uloha u in spravca.Ulohy)
                PridajPredmetDoZoznamu(u.Predmet);

            ObnovZobrazenie();

            // Hneď po spustení skontrolujeme termíny a potom to bude robiť časovač každú minútu.
            SkontrolujPripomienky();
            timerPripomienky.Start();
        }

        /// <summary>
        /// Spustí sa pri zatváraní okna – pre istotu ešte raz všetko uložíme.
        /// </summary>
        private void HlavnyFormular_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerPripomienky.Stop();
            UlozDoSuboru();

            // Skryjeme ikonu pri hodinách, inak by tam zostala "visieť", kým na ňu neprejdeme myšou.
            notifyIcon.Visible = false;
        }

        /// <summary>
        /// Keď používateľ okno minimalizuje, skryjeme ho z panela úloh.
        /// Aplikácia beží ďalej na pozadí a stále posiela pripomienky.
        /// Okno sa vráti dvojklikom na ikonu pri hodinách.
        /// </summary>
        private void HlavnyFormular_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();

                if (!upozornenieNaPozadiZobrazene)
                {
                    notifyIcon.ShowBalloonTip(3000, "Plánovač úloh beží na pozadí",
                        "Pripomienky budú chodiť aj naďalej. Okno otvoríte dvojklikom na túto ikonu.",
                        ToolTipIcon.Info);
                    upozornenieNaPozadiZobrazene = true;
                }
            }
        }

        /// <summary>
        /// Dvojklik na ikonu pri hodinách – znovu zobrazí okno.
        /// </summary>
        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate(); // presunie okno do popredia
        }

        // =====================================================================
        //  PRIDÁVANIE A ÚPRAVA ÚLOH
        // =====================================================================

        /// <summary>
        /// Tlačidlo "Pridať úlohu" – skontroluje vstupy a vytvorí novú úlohu.
        /// </summary>
        private void btnPridat_Click(object sender, EventArgs e)
        {
            // Ak niečo nie je vyplnené správne, ďalej nepokračujeme.
            if (!OverVstupy(true))
                return;

            Uloha nova = new Uloha();          // vytvoríme prázdnu úlohu (dostane nové Id)
            PrenesFormularDoUlohy(nova);       // naplníme ju údajmi z formulára
            spravca.Ulohy.Add(nova);           // pridáme ju do zoznamu všetkých úloh

            PridajPredmetDoZoznamu(nova.Predmet);
            UlozDoSuboru();                    // hneď uložíme, aby sa nič nestratilo
            VycistitFormular();                // pripravíme formulár na ďalšiu úlohu
            ObnovZobrazenie();                 // prekreslíme tabuľku, kalendár aj ProgressBar

            lblStav.Text = "Úloha \"" + nova.Nazov + "\" bola pridaná.";

            // Ak je termín novej úlohy už zajtra, upozorníme hneď.
            SkontrolujPripomienky();
        }

        /// <summary>
        /// Tlačidlo "Upraviť vybranú" – načíta označenú úlohu do formulára vľavo.
        /// </summary>
        private void btnUpravit_Click(object sender, EventArgs e)
        {
            Uloha vybrana = VybranaUloha();
            if (vybrana == null)
            {
                OznamNevybranuUlohu();
                return;
            }

            NacitajUlohuDoFormulara(vybrana);
        }

        /// <summary>
        /// Dvojklik na riadok tabuľky robí to isté ako tlačidlo "Upraviť vybranú".
        /// </summary>
        private void dgvUlohy_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // e.RowIndex je -1, keď sa klikne na hlavičku stĺpca – vtedy nič nerobíme.
            if (e.RowIndex < 0)
                return;

            // Tag je typu object (môže v ňom byť čokoľvek), preto ho pomocou "as"
            // premeníme na Uloha. Ak by tam úloha nebola, "as" vráti null a program nespadne.
            Uloha uloha = dgvUlohy.Rows[e.RowIndex].Tag as Uloha;
            if (uloha != null)
                NacitajUlohuDoFormulara(uloha);
        }

        /// <summary>
        /// Tlačidlo "Uložiť zmeny" – prepíše upravovanú úlohu novými hodnotami.
        /// </summary>
        private void btnUlozitZmeny_Click(object sender, EventArgs e)
        {
            if (upravovanaUloha == null)
                return;

            // false = pri úprave povolíme aj termín v minulosti
            // (napr. keď si žiak dopĺňa poznámku k úlohe, ktorá už prešla).
            if (!OverVstupy(false))
                return;

            // Ak sa zmenil termín, pripomienka sa má poslať znova.
            if (upravovanaUloha.Termin.Date != dtpTermin.Value.Date)
                upravovanaUloha.PripomienkaOdoslana = false;

            PrenesFormularDoUlohy(upravovanaUloha);
            PridajPredmetDoZoznamu(upravovanaUloha.Predmet);

            string nazov = upravovanaUloha.Nazov;
            UlozDoSuboru();
            VycistitFormular();
            ObnovZobrazenie();

            lblStav.Text = "Zmeny v úlohe \"" + nazov + "\" boli uložené.";
            SkontrolujPripomienky();
        }

        /// <summary>
        /// Tlačidlo "Vyčistiť formulár" – vymaže polia a zruší prípadnú úpravu.
        /// </summary>
        private void btnVycistit_Click(object sender, EventArgs e)
        {
            VycistitFormular();
            lblStav.Text = "Formulár bol vyčistený.";
        }

        // =====================================================================
        //  OZNAČENIE AKO HOTOVÉ A MAZANIE
        // =====================================================================

        /// <summary>
        /// Prepne stav vybranej úlohy: nesplnená ↔ hotová.
        /// </summary>
        private void btnHotovo_Click(object sender, EventArgs e)
        {
            Uloha vybrana = VybranaUloha();
            if (vybrana == null)
            {
                OznamNevybranuUlohu();
                return;
            }

            vybrana.Hotova = !vybrana.Hotova; // operátor ! otočí true na false a naopak
            UlozDoSuboru();
            ObnovZobrazenie();

            // Podmienený operátor "podmienka ? A : B" – ak je podmienka pravdivá, použije sa A, inak B.
            lblStav.Text = vybrana.Hotova
                ? "Výborne! Úloha \"" + vybrana.Nazov + "\" je hotová."
                : "Úloha \"" + vybrana.Nazov + "\" bola vrátená medzi nesplnené.";
        }

        /// <summary>
        /// Odstráni vybranú úlohu (po potvrdení používateľom).
        /// </summary>
        private void btnOdstranit_Click(object sender, EventArgs e)
        {
            Uloha vybrana = VybranaUloha();
            if (vybrana == null)
            {
                OznamNevybranuUlohu();
                return;
            }

            // Mazanie sa nedá vrátiť späť, preto sa radšej opýtame.
            DialogResult odpoved = MessageBox.Show(
                "Naozaj chcete odstrániť úlohu \"" + vybrana.Nazov + "\"?",
                "Potvrdenie odstránenia", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (odpoved != DialogResult.Yes)
                return;

            // Ak sme práve túto úlohu upravovali, formulár vyčistíme.
            if (vybrana == upravovanaUloha)
                VycistitFormular();

            spravca.Ulohy.Remove(vybrana);
            UlozDoSuboru();
            ObnovZobrazenie();

            lblStav.Text = "Úloha \"" + vybrana.Nazov + "\" bola odstránená.";
        }

        /// <summary>
        /// Klávesové skratky v tabuľke: Delete = odstrániť, Enter = upraviť.
        /// </summary>
        private void dgvUlohy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnOdstranit_Click(sender, e);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                btnUpravit_Click(sender, e);
                e.Handled = true; // zabráni tomu, aby Enter posunul výber na ďalší riadok
            }
        }

        // =====================================================================
        //  FILTROVANIE (RadioButtony, hľadanie, kalendár)
        // =====================================================================

        /// <summary>
        /// Spoločná udalosť pre všetky tri RadioButtony (Všetky / Nesplnené / Hotové).
        /// CheckedChanged sa volá dvakrát – pre vypnutý aj zapnutý prepínač,
        /// preto tabuľku obnovíme len raz, pri tom zapnutom.
        /// </summary>
        private void Filter_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton prepinac = sender as RadioButton;
            if (prepinac != null && prepinac.Checked)
                ObnovZobrazenie();
        }

        /// <summary>
        /// Pri každom napísanom znaku do poľa "Hľadať" sa tabuľka hneď prefiltruje.
        /// </summary>
        private void txtHladat_TextChanged(object sender, EventArgs e)
        {
            ObnovZobrazenie();
        }

        /// <summary>
        /// Kliknutie na deň v kalendári zobrazí iba úlohy s termínom v ten deň.
        /// Ak práve nepridávame/neupravujeme, deň sa zároveň predvyplní ako termín novej úlohy.
        /// </summary>
        private void monthCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            filterDatum = e.Start.Date;
            btnVsetkyDni.Enabled = true;

            if (upravovanaUloha == null && e.Start.Date >= DateTime.Today)
                dtpTermin.Value = e.Start.Date;

            ObnovZobrazenie();
            lblStav.Text = "Zobrazené sú úlohy s termínom " + e.Start.ToString("dd.MM.yyyy") + ".";
        }

        /// <summary>
        /// Zruší filter podľa dátumu z kalendára.
        /// </summary>
        private void btnVsetkyDni_Click(object sender, EventArgs e)
        {
            filterDatum = null;
            btnVsetkyDni.Enabled = false;
            ObnovZobrazenie();
            lblStav.Text = "Zobrazené sú úlohy zo všetkých dní.";
        }

        // =====================================================================
        //  PRIPOMIENKY (Timer + NotifyIcon)
        // =====================================================================

        /// <summary>
        /// Časovač sa spustí každú minútu (Interval = 60 000 ms).
        /// </summary>
        private void timerPripomienky_Tick(object sender, EventArgs e)
        {
            SkontrolujPripomienky();

            // Ak aplikácia beží cez polnoc, stĺpec "Zostáva" by ukazoval staré čísla,
            // preto tabuľku priebežne obnovíme (iba keď je okno viditeľné).
            if (Visible)
                ObnovZobrazenie(zachovatVyber: true);
        }

        /// <summary>
        /// Nájde nesplnené úlohy s termínom dnes, zajtra alebo po termíne,
        /// na ktoré sme ešte neupozornili, a zobrazí bublinu pri hodinách.
        /// </summary>
        private void SkontrolujPripomienky()
        {
            // LINQ – krátky zápis práce so zoznamom:
            //   Where(...)   vyberie iba úlohy, ktoré spĺňajú podmienku,
            //   OrderBy(...) ich zoradí podľa termínu,
            //   ToList()     výsledok uloží do nového zoznamu.
            // Zápis "u => ..." je lambda výraz: "pre každú úlohu u over, či ...".
            // Podmienka: nie je hotová, ešte sme na ňu neupozornili a termín je najneskôr zajtra.
            List<Uloha> naUpozornenie = spravca.Ulohy
                .Where(u => !u.Hotova && !u.PripomienkaOdoslana && u.ZostavaDni <= 1)
                .OrderBy(u => u.Termin)
                .ToList();

            if (naUpozornenie.Count == 0)
                return;

            // Do bubliny vypíšeme najviac 3 úlohy (Take(3)), aby nebola príliš dlhá.
            // Select z každej úlohy spraví jeden riadok textu, string.Join ich spojí cez "\n" (nový riadok).
            string text = string.Join("\n", naUpozornenie
                .Take(3)
                .Select(u => "• " + u.Predmet + ": " + u.Nazov + " (" + TextZostava(u) + ")"));

            if (naUpozornenie.Count > 3)
                text += "\n... a ďalšie (" + (naUpozornenie.Count - 3) + ")";

            // Bublina pri hodinách: 8000 ms = zobrazí sa na 8 sekúnd, ikona "Warning" = žltý trojuholník.
            notifyIcon.ShowBalloonTip(8000, "Blíži sa termín!", text, ToolTipIcon.Warning);

            // Zapamätáme si, že sme už upozornili, aby sa to neopakovalo každú minútu.
            foreach (Uloha u in naUpozornenie)
                u.PripomienkaOdoslana = true;

            UlozDoSuboru();
        }

        // =====================================================================
        //  MENU
        // =====================================================================

        /// <summary>
        /// Súbor → Exportovať do CSV. Uloží úlohy, ktoré sú práve zobrazené v tabuľke.
        /// </summary>
        private void menuExport_Click(object sender, EventArgs e)
        {
            List<Uloha> zobrazene = ZobrazeneUlohy();
            if (zobrazene.Count == 0)
            {
                MessageBox.Show("V tabuľke nie sú žiadne úlohy, ktoré by sa dali exportovať.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // "using" zabezpečí, že sa dialóg po použití správne uvoľní z pamäte.
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Exportovať úlohy";
                // Filter: text pred "|" vidí používateľ, za "|" je maska, ktoré súbory sa zobrazia.
                dialog.Filter = "CSV súbor (*.csv)|*.csv";
                dialog.FileName = "ulohy_" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return; // používateľ dialóg zavrel tlačidlom "Zrušiť"

                try
                {
                    spravca.ExportujDoCsv(dialog.FileName, zobrazene);
                    lblStav.Text = "Exportovaných " + zobrazene.Count + " úloh do " + Path.GetFileName(dialog.FileName) + ".";
                }
                catch (Exception ex)
                {
                    // Napr. súbor je otvorený v Exceli a nedá sa doň zapisovať.
                    MessageBox.Show("Export sa nepodaril.\n\n" + ex.Message,
                        "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Úlohy → Odstrániť všetky hotové úlohy (upratovanie zoznamu).
        /// </summary>
        private void menuOdstranitHotove_Click(object sender, EventArgs e)
        {
            int pocetHotovych = spravca.Ulohy.Count(u => u.Hotova);
            if (pocetHotovych == 0)
            {
                MessageBox.Show("Nemáte žiadne hotové úlohy.", "Upratovanie",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult odpoved = MessageBox.Show(
                "Odstrániť všetky hotové úlohy (" + pocetHotovych + ")?",
                "Upratovanie", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (odpoved != DialogResult.Yes)
                return;

            if (upravovanaUloha != null && upravovanaUloha.Hotova)
                VycistitFormular();

            // RemoveAll vymaže všetky prvky, ktoré spĺňajú podmienku.
            spravca.Ulohy.RemoveAll(u => u.Hotova);
            UlozDoSuboru();
            ObnovZobrazenie();
            lblStav.Text = "Odstránených hotových úloh: " + pocetHotovych + ".";
        }

        /// <summary>
        /// Pomoc → O aplikácii.
        /// </summary>
        private void menuOAplikacii_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Plánovač školských úloh\n\n" +
                "Pomáha žiakom nezabudnúť na domáce úlohy, testy a projekty.\n\n" +
                "Tipy:\n" +
                "• Dvojklik alebo Enter na riadku = úprava úlohy\n" +
                "• Delete = odstránenie úlohy\n" +
                "• Tučné dni v kalendári = termíny nesplnených úloh\n" +
                "• Po minimalizovaní beží aplikácia pri hodinách a pripomína termíny\n\n" +
                "Údaje sa ukladajú do:\n" + spravca.CestaKSuboru,
                "O aplikácii", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Súbor → Koniec. Close() spustí aj udalosť FormClosing, takže sa všetko uloží.
        /// </summary>
        private void menuKoniec_Click(object sender, EventArgs e)
        {
            Close();
        }

        // =====================================================================
        //  POMOCNÉ METÓDY
        // =====================================================================

        /// <summary>
        /// Kontrola vstupov od používateľa. Pri každom chybnom poli zobrazí
        /// ErrorProvider červený výkričník s vysvetlením (po podržaní myši).
        /// </summary>
        /// <param name="novaUloha">true pri pridávaní – vtedy nepovolíme termín v minulosti.</param>
        /// <returns>true, ak je všetko v poriadku.</returns>
        private bool OverVstupy(bool novaUloha)
        {
            errorProvider.Clear(); // zmažeme chyby z predchádzajúcej kontroly
            bool vsetkoOk = true;

            // --- Názov ---
            string nazov = txtNazov.Text.Trim(); // Trim() odstráni medzery na začiatku a na konci
            if (nazov.Length == 0)
            {
                errorProvider.SetError(txtNazov, "Zadajte názov úlohy.");
                vsetkoOk = false;
            }
            else if (nazov.Length < 3)
            {
                errorProvider.SetError(txtNazov, "Názov musí mať aspoň 3 znaky.");
                vsetkoOk = false;
            }

            // --- Predmet ---
            string predmet = cmbPredmet.Text.Trim();
            if (predmet.Length == 0)
            {
                errorProvider.SetError(cmbPredmet, "Vyberte alebo napíšte predmet.");
                vsetkoOk = false;
            }
            // Any(char.IsDigit) prejde všetky znaky textu a vráti true, ak je aspoň jeden číslica.
            else if (predmet.Any(char.IsDigit))
            {
                // Názov predmetu by nemal obsahovať čísla (zrejme preklep).
                errorProvider.SetError(cmbPredmet, "Názov predmetu nemá obsahovať číslice.");
                vsetkoOk = false;
            }

            // --- Typ ---
            if (cmbTyp.SelectedIndex < 0)
            {
                errorProvider.SetError(cmbTyp, "Vyberte typ úlohy.");
                vsetkoOk = false;
            }

            // --- Termín ---
            DateTime termin = dtpTermin.Value.Date;
            if (novaUloha && termin < DateTime.Today)
            {
                errorProvider.SetError(dtpTermin, "Termín novej úlohy nemôže byť v minulosti.");
                vsetkoOk = false;
            }
            else if (termin > DateTime.Today.AddYears(1))
            {
                errorProvider.SetError(dtpTermin, "Termín môže byť najviac rok dopredu.");
                vsetkoOk = false;
            }

            // --- Duplicita: rovnaká úloha z rovnakého predmetu s rovnakým termínom ---
            // Kontrolujeme iba vtedy, keď sú ostatné polia v poriadku.
            // Any(...) vráti true, ak v zozname existuje aspoň jedna úloha, ktorá spĺňa podmienku.
            // IgnoreCase = nezáleží na veľkých a malých písmenách ("Test" je to isté ako "test").
            if (vsetkoOk)
            {
                bool existuje = spravca.Ulohy.Any(u =>
                    u != upravovanaUloha && // pri úprave neporovnávame úlohu samu so sebou
                    string.Equals(u.Nazov, nazov, StringComparison.CurrentCultureIgnoreCase) &&
                    string.Equals(u.Predmet, predmet, StringComparison.CurrentCultureIgnoreCase) &&
                    u.Termin.Date == termin);

                if (existuje)
                {
                    errorProvider.SetError(txtNazov, "Rovnaká úloha s rovnakým termínom už existuje.");
                    vsetkoOk = false;
                }
            }

            if (!vsetkoOk)
            {
                lblStav.Text = "Opravte polia označené červeným výkričníkom.";
                System.Media.SystemSounds.Beep.Play(); // krátky zvuk upozorní na chybu
            }

            return vsetkoOk;
        }

        /// <summary>
        /// Skopíruje hodnoty z ovládacích prvkov formulára do objektu Uloha.
        /// Používa sa pri pridávaní aj pri úprave, aby sme kód nepísali dvakrát.
        /// </summary>
        private void PrenesFormularDoUlohy(Uloha uloha)
        {
            uloha.Nazov = txtNazov.Text.Trim();
            uloha.Predmet = UpravPrvePismeno(cmbPredmet.Text.Trim());
            uloha.Typ = cmbTyp.SelectedItem.ToString();
            uloha.Termin = dtpTermin.Value.Date;
            uloha.Priorita = (int)nudPriorita.Value; // NumericUpDown vracia decimal, preto pretypujeme na int
            uloha.Poznamka = txtPoznamka.Text.Trim();
        }

        /// <summary>
        /// Opak predchádzajúcej metódy: zobrazí údaje úlohy vo formulári
        /// a prepne formulár do režimu úpravy.
        /// </summary>
        private void NacitajUlohuDoFormulara(Uloha uloha)
        {
            errorProvider.Clear();
            upravovanaUloha = uloha;

            txtNazov.Text = uloha.Nazov;
            cmbPredmet.Text = uloha.Predmet;
            cmbTyp.SelectedItem = uloha.Typ;
            if (cmbTyp.SelectedIndex < 0)   // keby bol v súbore neznámy typ
                cmbTyp.SelectedIndex = 0;
            dtpTermin.Value = uloha.Termin;
            nudPriorita.Value = Math.Max(1, Math.Min(5, uloha.Priorita)); // istota, že číslo bude 1–5
            txtPoznamka.Text = uloha.Poznamka;

            // Vizuálne odlíšime, že ide o úpravu a nie o novú úlohu.
            grpUloha.Text = "Úprava úlohy: " + uloha.Nazov;
            grpUloha.ForeColor = FarbaUprava; // oranžový nadpis = režim úpravy
            btnPridat.Enabled = false;
            btnUlozitZmeny.Enabled = true;

            txtNazov.Focus();
            lblStav.Text = "Upravujete úlohu. Po zmene kliknite na \"Uložiť zmeny\".";
        }

        /// <summary>
        /// Vráti formulár do počiatočného stavu (režim pridávania novej úlohy).
        /// </summary>
        private void VycistitFormular()
        {
            upravovanaUloha = null;
            errorProvider.Clear();

            txtNazov.Clear();
            cmbPredmet.SelectedIndex = -1;
            cmbPredmet.Text = "";
            cmbTyp.SelectedIndex = 0;
            dtpTermin.Value = DateTime.Today.AddDays(1); // predvolene zajtra
            nudPriorita.Value = 3;
            txtPoznamka.Clear();

            grpUloha.Text = "Nová úloha";
            grpUloha.ForeColor = FarbaHlavna; // späť na bežnú farbu nadpisu
            btnPridat.Enabled = true;
            btnUlozitZmeny.Enabled = false;
        }

        /// <summary>
        /// Vráti úlohu z označeného riadku tabuľky, alebo null, ak nie je nič označené.
        /// Každý riadok má v sebe (vo vlastnosti Tag) uložený odkaz na svoju úlohu.
        /// </summary>
        private Uloha VybranaUloha()
        {
            if (dgvUlohy.SelectedRows.Count == 0)
                return null;

            return dgvUlohy.SelectedRows[0].Tag as Uloha;
        }

        /// <summary>
        /// Zobrazí upozornenie, keď používateľ klikne na Upraviť / Hotové / Odstrániť,
        /// ale v tabuľke nemá označenú žiadnu úlohu. Volá sa z viacerých miest,
        /// preto je v samostatnej metóde (aby sme text nepísali trikrát).
        /// </summary>
        private void OznamNevybranuUlohu()
        {
            MessageBox.Show("Najprv v tabuľke kliknite na úlohu, s ktorou chcete pracovať.",
                "Nie je vybraná úloha", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Vráti zoznam úloh podľa aktuálne nastavených filtrov
        /// (prepínače, hľadaný text, deň v kalendári), zoradený podľa dôležitosti.
        /// </summary>
        private List<Uloha> ZobrazeneUlohy()
        {
            // Začneme so všetkými úlohami a postupne podľa filtrov "odoberáme" tie, ktoré nechceme.
            // IEnumerable je všeobecná "postupnosť prvkov" – dá sa na ňu reťaziť viac Where za sebou.
            IEnumerable<Uloha> vysledok = spravca.Ulohy;

            // 1. Filter podľa stavu
            if (rbNesplnene.Checked)
                vysledok = vysledok.Where(u => !u.Hotova);
            else if (rbHotove.Checked)
                vysledok = vysledok.Where(u => u.Hotova);

            // 2. Hľadanie v názve a predmete (bez ohľadu na veľké/malé písmená)
            string hladat = txtHladat.Text.Trim();
            if (hladat.Length > 0)
            {
                vysledok = vysledok.Where(u =>
                    u.Nazov.Contains(hladat, StringComparison.CurrentCultureIgnoreCase) ||
                    u.Predmet.Contains(hladat, StringComparison.CurrentCultureIgnoreCase));
            }

            // 3. Filter podľa dňa vybraného v kalendári
            if (filterDatum.HasValue)
                vysledok = vysledok.Where(u => u.Termin.Date == filterDatum.Value);

            // Zoradenie: najprv nesplnené, potom podľa termínu, pri rovnakom termíne vyššia priorita skôr.
            return vysledok
                .OrderBy(u => u.Hotova)
                .ThenBy(u => u.Termin)
                .ThenByDescending(u => u.Priorita)
                .ToList();
        }

        /// <summary>
        /// Prekreslí celú tabuľku, ProgressBar, kalendár a stavový riadok.
        /// Voláme ju po každej zmene údajov alebo filtrov.
        /// </summary>
        /// <param name="zachovatVyber">true = po obnovení znovu označíme rovnakú úlohu ako predtým.</param>
        private void ObnovZobrazenie(bool zachovatVyber = false)
        {
            // Ak chceme zachovať výber, zapamätáme si, ktorá úloha bola označená pred prekreslením.
            Uloha predtymVybrana = zachovatVyber ? VybranaUloha() : null;
            List<Uloha> zobrazene = ZobrazeneUlohy();

            // Tabuľku vždy celú vymažeme a naplníme znova – je to jednoduché
            // a máme istotu, že zobrazuje presne aktuálne údaje.
            dgvUlohy.Rows.Clear();
            foreach (Uloha u in zobrazene)
            {
                // Rows.Add vráti index nového riadku, cez ktorý mu potom nastavíme farbu a Tag.
                int index = dgvUlohy.Rows.Add(
                    u.Nazov,
                    u.Predmet,
                    u.Typ,
                    u.Termin.ToString("dd.MM.yyyy"),
                    TextZostava(u),
                    new string('★', u.Priorita),  // priorita ako hviezdičky, napr. ★★★
                    u.Hotova ? "Hotové" : "Nesplnené");

                DataGridViewRow riadok = dgvUlohy.Rows[index];
                riadok.Tag = u; // zapamätáme si, ktorej úlohe riadok patrí
                riadok.DefaultCellStyle.BackColor = FarbaRiadku(u);

                if (u.Hotova)
                {
                    // Hotové úlohy sú sivé – už nás až tak nezaujímajú
                    riadok.DefaultCellStyle.ForeColor = FarbaTextSivy;
                }
                else if (u.ZostavaDni <= 0)
                {
                    // Úloha po termíne alebo na dnes: text "Zostáva" tučne a tmavočerveno
                    DataGridViewCellStyle stylZostava = riadok.Cells[colZostava.Index].Style;
                    stylZostava.ForeColor = FarbaCervenaTmava;
                    stylZostava.SelectionForeColor = FarbaCervenaTmava;
                    stylZostava.Font = PismoTucne;
                }

                // Ak je k úlohe poznámka, zobrazí sa po podržaní myši nad názvom.
                if (u.Poznamka.Length > 0)
                    riadok.Cells[colNazov.Index].ToolTipText = "Poznámka: " + u.Poznamka;
            }

            // Obnovenie výberu (iba ak bol vyžiadaný), inak nebude označené nič.
            dgvUlohy.ClearSelection();
            if (predtymVybrana != null)
            {
                foreach (DataGridViewRow riadok in dgvUlohy.Rows)
                {
                    if (riadok.Tag == predtymVybrana)
                    {
                        riadok.Selected = true;
                        break;
                    }
                }
            }

            AktualizujPostup();
            AktualizujKalendar();
            AktualizujHlavicku();

            Text = "Plánovač školských úloh – zobrazených " + zobrazene.Count + " z " + spravca.Ulohy.Count;
        }

        /// <summary>
        /// Nastaví ProgressBar a text podľa toho, koľko úloh je hotových.
        /// </summary>
        private void AktualizujPostup()
        {
            int spolu = spravca.Ulohy.Count;
            int hotove = spravca.Ulohy.Count(u => u.Hotova);

            // Pozor na delenie nulou, keď ešte nie je žiadna úloha.
            int percenta = spolu == 0 ? 0 : hotove * 100 / spolu;

            progressBar.Value = percenta; // ProgressBar má predvolene rozsah 0–100
            lblPostup.Text = "Splnené: " + hotove + " z " + spolu + " (" + percenta + " %)";
        }

        /// <summary>
        /// Do hlavičky vypíše dnešný dátum po slovensky a krátky prehľad úloh,
        /// napr. "Piatok, 18. decembra 2026   •   nesplnené: 4   •   po termíne: 1".
        /// </summary>
        private void AktualizujHlavicku()
        {
            // CultureInfo("sk-SK") zabezpečí slovenské názvy dní a mesiacov
            string datum = DateTime.Today.ToString("dddd, d. MMMM yyyy", new CultureInfo("sk-SK"));

            int nesplnene = spravca.Ulohy.Count(u => !u.Hotova);
            int poTermine = spravca.Ulohy.Count(u => !u.Hotova && u.ZostavaDni < 0);

            string text = UpravPrvePismeno(datum) + "   •   nesplnené: " + nesplnene;
            if (poTermine > 0)
                text += "   •   po termíne: " + poTermine;

            lblPodnadpis.Text = text;
        }

        /// <summary>
        /// V kalendári zvýrazní tučným písmom dni, keď je termín nejakej nesplnenej úlohy.
        /// </summary>
        private void AktualizujKalendar()
        {
            // BoldedDates očakáva pole dátumov. Vyberieme termíny nesplnených úloh,
            // Distinct() odstráni opakujúce sa dátumy a ToArray() z nich spraví pole.
            monthCalendar.BoldedDates = spravca.Ulohy
                .Where(u => !u.Hotova)
                .Select(u => u.Termin.Date)
                .Distinct()
                .ToArray();
        }

        /// <summary>
        /// Vyberie farbu riadku podľa toho, ako veľmi úloha "horí".
        /// </summary>
        private static Color FarbaRiadku(Uloha u)
        {
            // Farby sú definované v súbore HlavnyFormular.Vzhlad.cs (rovnaké ako v legende).
            if (u.Hotova)
                return FarbaRiadokHotovy;      // svetlozelená – hotovo
            if (u.ZostavaDni < 0)
                return FarbaRiadokPoTermine;   // červená – po termíne
            if (u.ZostavaDni <= 1)
                return FarbaRiadokSkoro;       // oranžová – dnes alebo zajtra
            if (u.ZostavaDni <= 3)
                return FarbaRiadok3Dni;        // žltá – do 3 dní
            return FarbaKarta;                 // biela – dosť času
        }

        /// <summary>
        /// Vráti text pre stĺpec "Zostáva" so správnym slovenským tvarom slova "deň".
        /// </summary>
        private static string TextZostava(Uloha u)
        {
            if (u.Hotova)
                return "—";

            int dni = u.ZostavaDni;
            if (dni < 0)
                return "po termíne " + (-dni) + " " + TvarDni(-dni);
            if (dni == 0)
                return "DNES!";
            if (dni == 1)
                return "zajtra";
            return "o " + dni + " " + TvarDni(dni);
        }

        /// <summary>
        /// Slovenčina: 1 deň, 2–4 dni, 5 a viac dní.
        /// </summary>
        private static string TvarDni(int pocet)
        {
            if (pocet == 1) return "deň";
            if (pocet >= 2 && pocet <= 4) return "dni";
            return "dní";
        }

        /// <summary>
        /// Ak používateľ napíše nový predmet, pridáme ho do rozbaľovacieho zoznamu,
        /// aby ho nabudúce nemusel písať znova.
        /// </summary>
        private void PridajPredmetDoZoznamu(string predmet)
        {
            if (string.IsNullOrWhiteSpace(predmet))
                return;

            // Items obsahuje položky typu object – Cast<string>() ich premení na texty,
            // aby sme ich mohli porovnať s názvom predmetu.
            bool uzJeVZozname = cmbPredmet.Items.Cast<string>()
                .Any(p => string.Equals(p, predmet, StringComparison.CurrentCultureIgnoreCase));

            if (!uzJeVZozname)
                cmbPredmet.Items.Add(predmet);
        }

        /// <summary>
        /// Zmení prvé písmeno na veľké (napr. "fyzika" → "Fyzika"),
        /// aby boli predmety v tabuľke jednotne napísané.
        /// </summary>
        private static string UpravPrvePismeno(string text)
        {
            if (text.Length == 0)
                return text;
            // text[0] = prvý znak (zväčšíme ho), Substring(1) = zvyšok textu od druhého znaku.
            return char.ToUpper(text[0]) + text.Substring(1);
        }

        /// <summary>
        /// Uloží úlohy do súboru. Ak sa to nepodarí (napr. plný disk),
        /// zobrazí chybu, ale aplikácia beží ďalej.
        /// </summary>
        private void UlozDoSuboru()
        {
            try
            {
                spravca.Uloz();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Úlohy sa nepodarilo uložiť.\n\n" + ex.Message,
                    "Chyba pri ukladaní", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Nastaví bublinkové nápovedy (ToolTip), ktoré sa zobrazia po podržaní myši nad prvkom.
        /// </summary>
        private void NastavTooltipy()
        {
            toolTip.SetToolTip(txtNazov, "Krátky popis úlohy, napr. \"Pracovný list – zlomky\" (3 až 80 znakov).");
            toolTip.SetToolTip(cmbPredmet, "Vyberte predmet zo zoznamu alebo napíšte vlastný.");
            toolTip.SetToolTip(cmbTyp, "O aký druh povinnosti ide.");
            toolTip.SetToolTip(dtpTermin, "Dátum, dokedy treba úlohu splniť.");
            toolTip.SetToolTip(nudPriorita, "1 = málo dôležité, 5 = veľmi dôležité.");
            toolTip.SetToolTip(txtPoznamka, "Napr. strany v učebnici, čo sa treba naučiť...");
            toolTip.SetToolTip(btnPridat, "Pridá novú úlohu do zoznamu.");
            toolTip.SetToolTip(btnUlozitZmeny, "Uloží zmeny v upravovanej úlohe.");
            toolTip.SetToolTip(btnUpravit, "Načíta vybranú úlohu do formulára vľavo (alebo dvojklik na riadok).");
            toolTip.SetToolTip(btnHotovo, "Označí vybranú úlohu ako hotovú, alebo ju vráti medzi nesplnené.");
            toolTip.SetToolTip(btnOdstranit, "Natrvalo odstráni vybranú úlohu (alebo klávesa Delete).");
            toolTip.SetToolTip(monthCalendar, "Tučné dni = termíny nesplnených úloh. Kliknutím zobrazíte úlohy z daného dňa.");
            toolTip.SetToolTip(txtHladat, "Hľadá v názve úlohy aj v predmete.");
            toolTip.SetToolTip(progressBar, "Koľko percent všetkých úloh je už hotových.");
        }
    }
}
