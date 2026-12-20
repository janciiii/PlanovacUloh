using System;
using System.Drawing;
using System.Windows.Forms;

namespace PlanovacUloh
{
    // Ďalšia časť triedy HlavnyFormular (vďaka slovu "partial" môže byť jedna trieda
    // rozdelená do viacerých súborov). Tu je IBA vzhľad: farby, písma a štýly prvkov.
    // Logika aplikácie zostáva v HlavnyFormular.cs, rozmiestnenie v HlavnyFormular.Designer.cs.
    public partial class HlavnyFormular
    {
        // =====================================================================
        //  FAREBNÁ PALETA
        //  Všetky farby sú na jednom mieste. Keď chceme zmeniť vzhľad celej
        //  aplikácie, stačí zmeniť farbu tu a prejaví sa všade.
        //  Color.FromArgb(červená, zelená, modrá) – každá zložka 0 až 255.
        // =====================================================================

        // Hlavná (fialovomodrá) farba aplikácie – hlavička, nadpisy, hlavné tlačidlá
        private static readonly Color FarbaHlavna = Color.FromArgb(79, 70, 229);
        // Svetlý odtieň hlavnej farby – vedľajšie tlačidlá, označený riadok
        private static readonly Color FarbaHlavnaSvetla = Color.FromArgb(224, 231, 255);
        // Oranžová – signalizuje, že práve upravujeme existujúcu úlohu
        private static readonly Color FarbaUprava = Color.FromArgb(217, 119, 6);

        // Pozadie okna (jemne sivé) a pozadie "kariet" (biele)
        private static readonly Color FarbaPozadie = Color.FromArgb(243, 244, 246);
        private static readonly Color FarbaKarta = Color.White;
        // Tenké čiary a neaktívne tlačidlá
        private static readonly Color FarbaOkraj = Color.FromArgb(229, 231, 235);

        // Farby textu – tmavý pre obsah, sivý pre popisy
        private static readonly Color FarbaText = Color.FromArgb(31, 41, 55);
        private static readonly Color FarbaTextSivy = Color.FromArgb(107, 114, 128);

        // Farby akcií
        private static readonly Color FarbaZelena = Color.FromArgb(16, 185, 129);   // hotovo
        private static readonly Color FarbaCervena = Color.FromArgb(239, 68, 68);   // odstrániť
        private static readonly Color FarbaZlta = Color.FromArgb(245, 158, 11);     // hviezdičky priority
        private static readonly Color FarbaCervenaTmava = Color.FromArgb(185, 28, 28); // text "po termíne"

        // Jemné pastelové farby riadkov tabuľky (aby text zostal dobre čitateľný)
        private static readonly Color FarbaRiadokPoTermine = Color.FromArgb(254, 226, 226);
        private static readonly Color FarbaRiadokSkoro = Color.FromArgb(255, 237, 213);
        private static readonly Color FarbaRiadok3Dni = Color.FromArgb(254, 249, 195);
        private static readonly Color FarbaRiadokHotovy = Color.FromArgb(220, 252, 231);

        // Písma používané na viacerých miestach (vytvoríme ich raz a používame opakovane)
        private static readonly Font PismoBezne = new Font("Segoe UI", 9.75F);
        private static readonly Font PismoTucne = new Font("Segoe UI Semibold", 9.75F);
        private static readonly Font PismoMale = new Font("Segoe UI", 9F);

        /// <summary>
        /// Nastaví farby a štýly všetkých ovládacích prvkov.
        /// Volá sa raz v konštruktore, hneď po InitializeComponent().
        /// </summary>
        private void NastavVzhlad()
        {
            // --- Okno ---
            BackColor = FarbaPozadie;
            ForeColor = FarbaText;

            // --- Menu a stavový riadok – biele, aby splývali s kartami ---
            menuStrip.BackColor = FarbaKarta;
            statusStrip.BackColor = FarbaKarta;
            lblStav.ForeColor = FarbaTextSivy;

            // --- Hlavička ---
            pnlHlavicka.BackColor = FarbaHlavna;
            lblNadpis.ForeColor = Color.White;
            lblPodnadpis.ForeColor = FarbaHlavnaSvetla;

            // Legenda farieb – rovnaké farby ako riadky v tabuľke
            NastavLegendu(lblLegPoTermine, FarbaRiadokPoTermine);
            NastavLegendu(lblLegSkoro, FarbaRiadokSkoro);
            NastavLegendu(lblLeg3Dni, FarbaRiadok3Dni);
            NastavLegendu(lblLegHotove, FarbaRiadokHotovy);

            // --- Skupiny (GroupBox) ako biele karty ---
            NastavKartu(grpUloha);
            NastavKartu(grpFilter);

            // Textové polia s tenkým rámikom pôsobia modernejšie ako 3D rámik
            txtNazov.BorderStyle = BorderStyle.FixedSingle;
            txtPoznamka.BorderStyle = BorderStyle.FixedSingle;
            txtHladat.BorderStyle = BorderStyle.FixedSingle;

            // --- Tlačidlá: farba podľa toho, čo tlačidlo robí ---
            // hlavné akcie = fialová, bezpečné/vedľajšie = svetlé, hotovo = zelená, mazanie = červená
            NastavTlacidlo(btnPridat, FarbaHlavna, Color.White);
            NastavTlacidlo(btnUlozitZmeny, FarbaUprava, Color.White);
            NastavTlacidlo(btnVycistit, FarbaOkraj, FarbaText);
            NastavTlacidlo(btnVsetkyDni, FarbaHlavnaSvetla, FarbaHlavna);
            NastavTlacidlo(btnUpravit, FarbaHlavnaSvetla, FarbaHlavna);
            NastavTlacidlo(btnHotovo, FarbaZelena, Color.White);
            NastavTlacidlo(btnOdstranit, FarbaCervena, Color.White);

            // --- Ukazovateľ postupu ---
            lblPostup.Font = PismoTucne;
            lblPostup.ForeColor = FarbaText;

            // --- Kalendár vycentrujeme pod kartu "Nová úloha" ---
            // (jeho šírku určuje Windows podľa písma, preto ju počítame až za behu)
            monthCalendar.Left = grpUloha.Left + (grpUloha.Width - monthCalendar.Width) / 2;

            NastavTabulku();
        }

        /// <summary>
        /// Štýl tabuľky: bez zbytočných čiar, farebná hlavička, vyššie riadky.
        /// </summary>
        private void NastavTabulku()
        {
            dgvUlohy.BorderStyle = BorderStyle.None;
            dgvUlohy.BackgroundColor = FarbaKarta;
            dgvUlohy.GridColor = FarbaOkraj;
            // Iba vodorovné čiary medzi riadkami – tabuľka je vzdušnejšia
            dgvUlohy.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Bez tohto riadku by Windows kreslil hlavičku po svojom a ignoroval naše farby.
            dgvUlohy.EnableHeadersVisualStyles = false;
            dgvUlohy.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUlohy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUlohy.ColumnHeadersHeight = 38;

            // Hlavička stĺpcov
            DataGridViewCellStyle hlavicka = dgvUlohy.ColumnHeadersDefaultCellStyle;
            hlavicka.BackColor = FarbaHlavna;
            hlavicka.ForeColor = Color.White;
            hlavicka.SelectionBackColor = FarbaHlavna; // hlavička sa pri kliknutí nemá prefarbiť
            hlavicka.Font = PismoTucne;
            hlavicka.Padding = new Padding(6, 0, 0, 0);

            // Bežné bunky
            DataGridViewCellStyle bunky = dgvUlohy.DefaultCellStyle;
            bunky.Font = PismoBezne;
            bunky.ForeColor = FarbaText;
            bunky.SelectionBackColor = FarbaHlavnaSvetla; // označený riadok = svetlofialový
            bunky.SelectionForeColor = FarbaText;
            bunky.Padding = new Padding(6, 0, 0, 0);       // malá medzera od ľavého okraja bunky

            dgvUlohy.RowTemplate.Height = 34; // vyššie riadky sa lepšie čítajú aj klikajú

            // Stĺpce s krátkymi údajmi budú presne také široké ako ich obsah (AllCells),
            // aby sa nič neorezávalo. Zvyšné miesto si rozdelia Názov, Predmet a Typ (Fill).
            foreach (DataGridViewColumn stlpec in new DataGridViewColumn[] { colTermin, colZostava, colPriorita, colStav })
                stlpec.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            // Najmenšia šírka dlhších stĺpcov, aby ich ostatné úplne nestlačili
            colNazov.MinimumWidth = 150;
            colPredmet.MinimumWidth = 120;
            colTyp.MinimumWidth = 100;

            // Krátke údaje zarovnáme na stred stĺpca
            colTermin.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPriorita.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStav.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Hviezdičky priority budú zlaté (aj keď je riadok označený)
            colPriorita.DefaultCellStyle.ForeColor = FarbaZlta;
            colPriorita.DefaultCellStyle.SelectionForeColor = FarbaZlta;
        }

        /// <summary>
        /// Z GroupBoxu spraví bielu "kartu" s farebným nadpisom.
        /// Nadpis má tučné písmo, ale prvky vo vnútri dostanú späť obyčajné písmo,
        /// lebo inak by ho zdedili od GroupBoxu.
        /// </summary>
        private static void NastavKartu(GroupBox skupina)
        {
            skupina.BackColor = FarbaKarta;
            skupina.ForeColor = FarbaHlavna;
            skupina.Font = PismoTucne;

            foreach (Control prvok in skupina.Controls)
            {
                prvok.Font = PismoMale;
                // Popisky (Label) sú sivé, aby vynikli samotné vstupné polia
                prvok.ForeColor = prvok is Label ? FarbaTextSivy : FarbaText;
            }
        }

        /// <summary>
        /// Jedna "kartička" legendy – farebný obdĺžnik s textom.
        /// </summary>
        private static void NastavLegendu(Label stitok, Color farba)
        {
            stitok.BackColor = farba;
            stitok.ForeColor = FarbaText;
            stitok.Font = PismoMale;
        }

        /// <summary>
        /// Moderné ploché tlačidlo bez rámika, ktoré pri prejdení myšou stmavne.
        /// </summary>
        private static void NastavTlacidlo(Button tlacidlo, Color pozadie, Color text)
        {
            tlacidlo.FlatStyle = FlatStyle.Flat;          // ploché namiesto 3D
            tlacidlo.FlatAppearance.BorderSize = 0;       // bez rámika
            tlacidlo.UseVisualStyleBackColor = false;     // inak by Windows ignoroval našu farbu
            tlacidlo.ForeColor = text;
            tlacidlo.Font = PismoTucne;
            tlacidlo.Cursor = Cursors.Hand;               // kurzor "ruka" naznačí, že sa dá kliknúť

            // Farba pri prejdení myšou a pri stlačení – o niečo tmavšia
            tlacidlo.FlatAppearance.MouseOverBackColor = Stmav(pozadie, 0.08);
            tlacidlo.FlatAppearance.MouseDownBackColor = Stmav(pozadie, 0.16);

            // Neaktívne tlačidlo (Enabled = false) má byť sivé, aby bolo jasné, že sa nedá použiť.
            // Lambda výraz (s, e) => ... je krátka nepomenovaná metóda, ktorá sa spustí
            // vždy, keď sa zmení vlastnosť Enabled.
            tlacidlo.BackColor = tlacidlo.Enabled ? pozadie : FarbaOkraj;
            tlacidlo.EnabledChanged += (s, e) =>
                tlacidlo.BackColor = tlacidlo.Enabled ? pozadie : FarbaOkraj;
        }

        /// <summary>
        /// Vráti tmavší odtieň farby. Napr. o = 0.1 znamená o 10 % tmavšiu.
        /// </summary>
        private static Color Stmav(Color farba, double o)
        {
            return Color.FromArgb(
                (int)(farba.R * (1 - o)),
                (int)(farba.G * (1 - o)),
                (int)(farba.B * (1 - o)));
        }
    }
}
