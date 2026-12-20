namespace PlanovacUloh
{
    // Táto časť triedy HlavnyFormular obsahuje iba VZHĽAD okna:
    // vytvorenie ovládacích prvkov, ich polohu, veľkosť, texty a prepojenie s udalosťami.
    // Bežne ju generuje Visual Studio (návrhár formulárov), preto je oddelená
    // od logiky aplikácie, ktorá je v súbore HlavnyFormular.cs.
    partial class HlavnyFormular
    {
        // Kontajner pre "neviditeľné" komponenty (Timer, ToolTip, ErrorProvider, NotifyIcon),
        // aby sa pri zatvorení okna správne uvoľnili z pamäte.
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvoľní všetky použité prostriedky pri zatváraní formulára.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód generovaný návrhárom formulárov

        /// <summary>
        /// Vytvorí a nastaví všetky ovládacie prvky okna.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle stylHlavicky = new System.Windows.Forms.DataGridViewCellStyle();

            // ---------- Vytvorenie všetkých komponentov ----------
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuSubor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOddelovac = new System.Windows.Forms.ToolStripSeparator();
            this.menuKoniec = new System.Windows.Forms.ToolStripMenuItem();
            this.menuUlohy = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOdstranitHotove = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPomoc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOAplikacii = new System.Windows.Forms.ToolStripMenuItem();
            this.grpUloha = new System.Windows.Forms.GroupBox();
            this.lblNazov = new System.Windows.Forms.Label();
            this.txtNazov = new System.Windows.Forms.TextBox();
            this.lblPredmet = new System.Windows.Forms.Label();
            this.cmbPredmet = new System.Windows.Forms.ComboBox();
            this.lblTyp = new System.Windows.Forms.Label();
            this.cmbTyp = new System.Windows.Forms.ComboBox();
            this.lblTermin = new System.Windows.Forms.Label();
            this.dtpTermin = new System.Windows.Forms.DateTimePicker();
            this.lblPriorita = new System.Windows.Forms.Label();
            this.nudPriorita = new System.Windows.Forms.NumericUpDown();
            this.lblPoznamka = new System.Windows.Forms.Label();
            this.txtPoznamka = new System.Windows.Forms.TextBox();
            this.btnPridat = new System.Windows.Forms.Button();
            this.btnUlozitZmeny = new System.Windows.Forms.Button();
            this.btnVycistit = new System.Windows.Forms.Button();
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            this.btnVsetkyDni = new System.Windows.Forms.Button();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.rbVsetky = new System.Windows.Forms.RadioButton();
            this.rbNesplnene = new System.Windows.Forms.RadioButton();
            this.rbHotove = new System.Windows.Forms.RadioButton();
            this.lblHladat = new System.Windows.Forms.Label();
            this.txtHladat = new System.Windows.Forms.TextBox();
            this.dgvUlohy = new System.Windows.Forms.DataGridView();
            this.colNazov = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPredmet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTyp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTermin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZostava = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriorita = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStav = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnUpravit = new System.Windows.Forms.Button();
            this.btnHotovo = new System.Windows.Forms.Button();
            this.btnOdstranit = new System.Windows.Forms.Button();
            this.lblPostup = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStav = new System.Windows.Forms.ToolStripStatusLabel();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.timerPripomienky = new System.Windows.Forms.Timer(this.components);
            this.pnlHlavicka = new System.Windows.Forms.Panel();
            this.lblNadpis = new System.Windows.Forms.Label();
            this.lblPodnadpis = new System.Windows.Forms.Label();
            this.lblLegPoTermine = new System.Windows.Forms.Label();
            this.lblLegSkoro = new System.Windows.Forms.Label();
            this.lblLeg3Dni = new System.Windows.Forms.Label();
            this.lblLegHotove = new System.Windows.Forms.Label();

            this.pnlHlavicka.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.grpUloha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPriorita)).BeginInit();
            this.grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUlohy)).BeginInit();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();

            // ---------- MenuStrip – horné menu ----------
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuSubor,
                this.menuUlohy,
                this.menuPomoc});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1180, 24);
            this.menuStrip.TabIndex = 0;

            // Menu "Súbor"
            this.menuSubor.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuExport,
                this.menuOddelovac,
                this.menuKoniec});
            this.menuSubor.Name = "menuSubor";
            this.menuSubor.Text = "&Súbor";

            this.menuExport.Name = "menuExport";
            this.menuExport.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.menuExport.Text = "&Exportovať do CSV...";
            this.menuExport.Click += new System.EventHandler(this.menuExport_Click);

            this.menuOddelovac.Name = "menuOddelovac";

            this.menuKoniec.Name = "menuKoniec";
            this.menuKoniec.Text = "&Koniec";
            this.menuKoniec.Click += new System.EventHandler(this.menuKoniec_Click);

            // Menu "Úlohy"
            this.menuUlohy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuOdstranitHotove});
            this.menuUlohy.Name = "menuUlohy";
            this.menuUlohy.Text = "Ú&lohy";

            this.menuOdstranitHotove.Name = "menuOdstranitHotove";
            this.menuOdstranitHotove.Text = "Odstrániť všetky &hotové úlohy";
            this.menuOdstranitHotove.Click += new System.EventHandler(this.menuOdstranitHotove_Click);

            // Menu "Pomoc"
            this.menuPomoc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuOAplikacii});
            this.menuPomoc.Name = "menuPomoc";
            this.menuPomoc.Text = "&Pomoc";

            this.menuOAplikacii.Name = "menuOAplikacii";
            this.menuOAplikacii.Text = "&O aplikácii";
            this.menuOAplikacii.Click += new System.EventHandler(this.menuOAplikacii_Click);

            // ---------- Panel – farebná hlavička okna s nadpisom a legendou farieb ----------
            // Dock = Top: panel sa prilepí hore (pod menu) a roztiahne sa na celú šírku okna.
            this.pnlHlavicka.Controls.Add(this.lblNadpis);
            this.pnlHlavicka.Controls.Add(this.lblPodnadpis);
            this.pnlHlavicka.Controls.Add(this.lblLegPoTermine);
            this.pnlHlavicka.Controls.Add(this.lblLegSkoro);
            this.pnlHlavicka.Controls.Add(this.lblLeg3Dni);
            this.pnlHlavicka.Controls.Add(this.lblLegHotove);
            this.pnlHlavicka.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHlavicka.Location = new System.Drawing.Point(0, 24);
            this.pnlHlavicka.Name = "pnlHlavicka";
            this.pnlHlavicka.Size = new System.Drawing.Size(1180, 70);
            this.pnlHlavicka.TabIndex = 11;

            // Veľký nadpis aplikácie
            this.lblNadpis.AutoSize = true;
            this.lblNadpis.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblNadpis.Location = new System.Drawing.Point(14, 8);
            this.lblNadpis.Name = "lblNadpis";
            this.lblNadpis.Text = "Plánovač školských úloh";

            // Podnadpis – dnešný dátum a počty úloh (text sa mení v kóde)
            this.lblPodnadpis.AutoSize = true;
            this.lblPodnadpis.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPodnadpis.Location = new System.Drawing.Point(17, 42);
            this.lblPodnadpis.Name = "lblPodnadpis";
            this.lblPodnadpis.Text = "dnešný dátum";

            // Legenda – vysvetľuje, čo znamenajú farby riadkov v tabuľke.
            // Anchor = Top | Right: pri zväčšení okna sa legenda drží pri pravom okraji.
            this.lblLegPoTermine.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegPoTermine.Location = new System.Drawing.Point(742, 23);
            this.lblLegPoTermine.Name = "lblLegPoTermine";
            this.lblLegPoTermine.Size = new System.Drawing.Size(100, 24);
            this.lblLegPoTermine.Text = "Po termíne";
            this.lblLegPoTermine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblLegSkoro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegSkoro.Location = new System.Drawing.Point(850, 23);
            this.lblLegSkoro.Name = "lblLegSkoro";
            this.lblLegSkoro.Size = new System.Drawing.Size(100, 24);
            this.lblLegSkoro.Text = "Dnes / zajtra";
            this.lblLegSkoro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblLeg3Dni.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLeg3Dni.Location = new System.Drawing.Point(958, 23);
            this.lblLeg3Dni.Name = "lblLeg3Dni";
            this.lblLeg3Dni.Size = new System.Drawing.Size(100, 24);
            this.lblLeg3Dni.Text = "Do 3 dní";
            this.lblLeg3Dni.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblLegHotove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegHotove.Location = new System.Drawing.Point(1066, 23);
            this.lblLegHotove.Name = "lblLegHotove";
            this.lblLegHotove.Size = new System.Drawing.Size(100, 24);
            this.lblLegHotove.Text = "Hotové";
            this.lblLegHotove.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ---------- GroupBox – formulár na zadanie úlohy ----------
            this.grpUloha.Controls.Add(this.lblNazov);
            this.grpUloha.Controls.Add(this.txtNazov);
            this.grpUloha.Controls.Add(this.lblPredmet);
            this.grpUloha.Controls.Add(this.cmbPredmet);
            this.grpUloha.Controls.Add(this.lblTyp);
            this.grpUloha.Controls.Add(this.cmbTyp);
            this.grpUloha.Controls.Add(this.lblTermin);
            this.grpUloha.Controls.Add(this.dtpTermin);
            this.grpUloha.Controls.Add(this.lblPriorita);
            this.grpUloha.Controls.Add(this.nudPriorita);
            this.grpUloha.Controls.Add(this.lblPoznamka);
            this.grpUloha.Controls.Add(this.txtPoznamka);
            this.grpUloha.Controls.Add(this.btnPridat);
            this.grpUloha.Controls.Add(this.btnUlozitZmeny);
            this.grpUloha.Controls.Add(this.btnVycistit);
            this.grpUloha.Location = new System.Drawing.Point(12, 105);
            this.grpUloha.Name = "grpUloha";
            this.grpUloha.Size = new System.Drawing.Size(345, 390);
            this.grpUloha.TabIndex = 1;
            this.grpUloha.TabStop = false;
            this.grpUloha.Text = "Nová úloha";

            // Názov úlohy (TextBox)
            this.lblNazov.AutoSize = true;
            this.lblNazov.Location = new System.Drawing.Point(15, 28);
            this.lblNazov.Name = "lblNazov";
            this.lblNazov.Text = "Názov úlohy: *";

            this.txtNazov.Location = new System.Drawing.Point(15, 48);
            this.txtNazov.MaxLength = 80;
            this.txtNazov.Name = "txtNazov";
            this.txtNazov.Size = new System.Drawing.Size(305, 23);
            this.txtNazov.TabIndex = 0;

            // Predmet (ComboBox – dá sa vybrať zo zoznamu aj napísať vlastný)
            this.lblPredmet.AutoSize = true;
            this.lblPredmet.Location = new System.Drawing.Point(15, 82);
            this.lblPredmet.Name = "lblPredmet";
            this.lblPredmet.Text = "Predmet: *";

            this.cmbPredmet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbPredmet.Location = new System.Drawing.Point(15, 102);
            this.cmbPredmet.MaxLength = 40;
            this.cmbPredmet.Name = "cmbPredmet";
            this.cmbPredmet.Size = new System.Drawing.Size(145, 23);
            this.cmbPredmet.TabIndex = 1;

            // Typ povinnosti (ComboBox – iba výber zo zoznamu)
            this.lblTyp.AutoSize = true;
            this.lblTyp.Location = new System.Drawing.Point(175, 82);
            this.lblTyp.Name = "lblTyp";
            this.lblTyp.Text = "Typ: *";

            this.cmbTyp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTyp.Location = new System.Drawing.Point(175, 102);
            this.cmbTyp.Name = "cmbTyp";
            this.cmbTyp.Size = new System.Drawing.Size(145, 23);
            this.cmbTyp.TabIndex = 2;

            // Termín (DateTimePicker – výber dátumu)
            this.lblTermin.AutoSize = true;
            this.lblTermin.Location = new System.Drawing.Point(15, 136);
            this.lblTermin.Name = "lblTermin";
            this.lblTermin.Text = "Termín: *";

            this.dtpTermin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTermin.Location = new System.Drawing.Point(15, 156);
            this.dtpTermin.Name = "dtpTermin";
            this.dtpTermin.Size = new System.Drawing.Size(145, 23);
            this.dtpTermin.TabIndex = 3;

            // Priorita (NumericUpDown – číslo 1 až 5)
            this.lblPriorita.AutoSize = true;
            this.lblPriorita.Location = new System.Drawing.Point(175, 136);
            this.lblPriorita.Name = "lblPriorita";
            this.lblPriorita.Text = "Priorita (1 – 5):";

            this.nudPriorita.Location = new System.Drawing.Point(175, 156);
            this.nudPriorita.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudPriorita.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudPriorita.Name = "nudPriorita";
            this.nudPriorita.Size = new System.Drawing.Size(70, 23);
            this.nudPriorita.TabIndex = 4;
            this.nudPriorita.Value = new decimal(new int[] { 3, 0, 0, 0 });

            // Poznámka (viacriadkový TextBox)
            this.lblPoznamka.AutoSize = true;
            this.lblPoznamka.Location = new System.Drawing.Point(15, 190);
            this.lblPoznamka.Name = "lblPoznamka";
            this.lblPoznamka.Text = "Poznámka (nepovinné):";

            this.txtPoznamka.Location = new System.Drawing.Point(15, 210);
            this.txtPoznamka.MaxLength = 500;
            this.txtPoznamka.Multiline = true;
            this.txtPoznamka.Name = "txtPoznamka";
            this.txtPoznamka.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPoznamka.Size = new System.Drawing.Size(305, 80);
            this.txtPoznamka.TabIndex = 5;

            // Tlačidlá formulára
            this.btnPridat.Location = new System.Drawing.Point(15, 302);
            this.btnPridat.Name = "btnPridat";
            this.btnPridat.Size = new System.Drawing.Size(145, 32);
            this.btnPridat.TabIndex = 6;
            this.btnPridat.Text = "Pridať úlohu";
            this.btnPridat.UseVisualStyleBackColor = true;
            this.btnPridat.Click += new System.EventHandler(this.btnPridat_Click);

            this.btnUlozitZmeny.Enabled = false;
            this.btnUlozitZmeny.Location = new System.Drawing.Point(175, 302);
            this.btnUlozitZmeny.Name = "btnUlozitZmeny";
            this.btnUlozitZmeny.Size = new System.Drawing.Size(145, 32);
            this.btnUlozitZmeny.TabIndex = 7;
            this.btnUlozitZmeny.Text = "Uložiť zmeny";
            this.btnUlozitZmeny.UseVisualStyleBackColor = true;
            this.btnUlozitZmeny.Click += new System.EventHandler(this.btnUlozitZmeny_Click);

            this.btnVycistit.Location = new System.Drawing.Point(15, 342);
            this.btnVycistit.Name = "btnVycistit";
            this.btnVycistit.Size = new System.Drawing.Size(305, 30);
            this.btnVycistit.TabIndex = 8;
            this.btnVycistit.Text = "Vyčistiť formulár / zrušiť úpravu";
            this.btnVycistit.UseVisualStyleBackColor = true;
            this.btnVycistit.Click += new System.EventHandler(this.btnVycistit_Click);

            // ---------- MonthCalendar – kalendár s vyznačenými termínmi ----------
            this.monthCalendar.Location = new System.Drawing.Point(12, 507);
            this.monthCalendar.MaxSelectionCount = 1;
            this.monthCalendar.Name = "monthCalendar";
            this.monthCalendar.TabIndex = 2;
            this.monthCalendar.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar_DateSelected);

            this.btnVsetkyDni.Enabled = false;
            this.btnVsetkyDni.Location = new System.Drawing.Point(12, 680);
            this.btnVsetkyDni.Name = "btnVsetkyDni";
            this.btnVsetkyDni.Size = new System.Drawing.Size(345, 28);
            this.btnVsetkyDni.TabIndex = 3;
            this.btnVsetkyDni.Text = "Zobraziť úlohy zo všetkých dní";
            this.btnVsetkyDni.UseVisualStyleBackColor = true;
            this.btnVsetkyDni.Click += new System.EventHandler(this.btnVsetkyDni_Click);

            // ---------- GroupBox – filtrovanie a hľadanie ----------
            this.grpFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFilter.Controls.Add(this.rbVsetky);
            this.grpFilter.Controls.Add(this.rbNesplnene);
            this.grpFilter.Controls.Add(this.rbHotove);
            this.grpFilter.Controls.Add(this.lblHladat);
            this.grpFilter.Controls.Add(this.txtHladat);
            this.grpFilter.Location = new System.Drawing.Point(370, 105);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(798, 58);
            this.grpFilter.TabIndex = 4;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Zobraziť";

            // RadioButtony – dá sa vybrať vždy iba jeden
            this.rbVsetky.AutoSize = true;
            this.rbVsetky.Location = new System.Drawing.Point(15, 24);
            this.rbVsetky.Name = "rbVsetky";
            this.rbVsetky.TabIndex = 0;
            this.rbVsetky.Text = "Všetky";
            this.rbVsetky.UseVisualStyleBackColor = true;
            this.rbVsetky.CheckedChanged += new System.EventHandler(this.Filter_CheckedChanged);

            this.rbNesplnene.AutoSize = true;
            this.rbNesplnene.Checked = true;
            this.rbNesplnene.Location = new System.Drawing.Point(95, 24);
            this.rbNesplnene.Name = "rbNesplnene";
            this.rbNesplnene.TabIndex = 1;
            this.rbNesplnene.TabStop = true;
            this.rbNesplnene.Text = "Nesplnené";
            this.rbNesplnene.UseVisualStyleBackColor = true;
            this.rbNesplnene.CheckedChanged += new System.EventHandler(this.Filter_CheckedChanged);

            this.rbHotove.AutoSize = true;
            this.rbHotove.Location = new System.Drawing.Point(195, 24);
            this.rbHotove.Name = "rbHotove";
            this.rbHotove.TabIndex = 2;
            this.rbHotove.Text = "Hotové";
            this.rbHotove.UseVisualStyleBackColor = true;
            this.rbHotove.CheckedChanged += new System.EventHandler(this.Filter_CheckedChanged);

            this.lblHladat.AutoSize = true;
            this.lblHladat.Location = new System.Drawing.Point(300, 26);
            this.lblHladat.Name = "lblHladat";
            this.lblHladat.Text = "Hľadať:";

            this.txtHladat.Location = new System.Drawing.Point(355, 22);
            this.txtHladat.Name = "txtHladat";
            this.txtHladat.PlaceholderText = "názov alebo predmet...";
            this.txtHladat.Size = new System.Drawing.Size(250, 23);
            this.txtHladat.TabIndex = 3;
            this.txtHladat.TextChanged += new System.EventHandler(this.txtHladat_TextChanged);

            // ---------- DataGridView – tabuľka so zoznamom úloh ----------
            this.dgvUlohy.AllowUserToAddRows = false;
            this.dgvUlohy.AllowUserToDeleteRows = false;
            this.dgvUlohy.AllowUserToResizeRows = false;
            this.dgvUlohy.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUlohy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUlohy.BackgroundColor = System.Drawing.Color.White;
            stylHlavicky.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvUlohy.ColumnHeadersDefaultCellStyle = stylHlavicky;
            this.dgvUlohy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUlohy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colNazov,
                this.colPredmet,
                this.colTyp,
                this.colTermin,
                this.colZostava,
                this.colPriorita,
                this.colStav});
            this.dgvUlohy.Location = new System.Drawing.Point(370, 173);
            this.dgvUlohy.MultiSelect = false;
            this.dgvUlohy.Name = "dgvUlohy";
            this.dgvUlohy.ReadOnly = true;
            this.dgvUlohy.RowHeadersVisible = false;
            this.dgvUlohy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUlohy.Size = new System.Drawing.Size(798, 435);
            this.dgvUlohy.TabIndex = 5;
            this.dgvUlohy.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUlohy_CellDoubleClick);
            this.dgvUlohy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvUlohy_KeyDown);

            // Stĺpce tabuľky (FillWeight = pomer šírky stĺpcov)
            this.colNazov.HeaderText = "Názov";
            this.colNazov.Name = "colNazov";
            this.colNazov.FillWeight = 190F;
            this.colNazov.ReadOnly = true;

            this.colPredmet.HeaderText = "Predmet";
            this.colPredmet.Name = "colPredmet";
            this.colPredmet.FillWeight = 110F;
            this.colPredmet.ReadOnly = true;

            this.colTyp.HeaderText = "Typ";
            this.colTyp.Name = "colTyp";
            this.colTyp.FillWeight = 100F;
            this.colTyp.ReadOnly = true;

            this.colTermin.HeaderText = "Termín";
            this.colTermin.Name = "colTermin";
            this.colTermin.FillWeight = 80F;
            this.colTermin.ReadOnly = true;

            this.colZostava.HeaderText = "Zostáva";
            this.colZostava.Name = "colZostava";
            this.colZostava.FillWeight = 100F;
            this.colZostava.ReadOnly = true;

            this.colPriorita.HeaderText = "Priorita";
            this.colPriorita.Name = "colPriorita";
            this.colPriorita.FillWeight = 70F;
            this.colPriorita.ReadOnly = true;

            this.colStav.HeaderText = "Stav";
            this.colStav.Name = "colStav";
            this.colStav.FillWeight = 75F;
            this.colStav.ReadOnly = true;

            // ---------- Tlačidlá pod tabuľkou ----------
            this.btnUpravit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUpravit.Location = new System.Drawing.Point(370, 616);
            this.btnUpravit.Name = "btnUpravit";
            this.btnUpravit.Size = new System.Drawing.Size(160, 32);
            this.btnUpravit.TabIndex = 6;
            this.btnUpravit.Text = "Upraviť vybranú";
            this.btnUpravit.UseVisualStyleBackColor = true;
            this.btnUpravit.Click += new System.EventHandler(this.btnUpravit_Click);

            this.btnHotovo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHotovo.Location = new System.Drawing.Point(540, 616);
            this.btnHotovo.Name = "btnHotovo";
            this.btnHotovo.Size = new System.Drawing.Size(200, 32);
            this.btnHotovo.TabIndex = 7;
            this.btnHotovo.Text = "Hotové / nehotové";
            this.btnHotovo.UseVisualStyleBackColor = true;
            this.btnHotovo.Click += new System.EventHandler(this.btnHotovo_Click);

            this.btnOdstranit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOdstranit.Location = new System.Drawing.Point(750, 616);
            this.btnOdstranit.Name = "btnOdstranit";
            this.btnOdstranit.Size = new System.Drawing.Size(160, 32);
            this.btnOdstranit.TabIndex = 8;
            this.btnOdstranit.Text = "Odstrániť";
            this.btnOdstranit.UseVisualStyleBackColor = true;
            this.btnOdstranit.Click += new System.EventHandler(this.btnOdstranit_Click);

            // ---------- ProgressBar – koľko úloh je hotových ----------
            this.lblPostup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPostup.AutoSize = true;
            this.lblPostup.Location = new System.Drawing.Point(370, 660);
            this.lblPostup.Name = "lblPostup";
            this.lblPostup.Text = "Splnené: 0 z 0 (0 %)";

            this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar.Location = new System.Drawing.Point(370, 680);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(798, 28);
            this.progressBar.TabIndex = 9;

            // ---------- StatusStrip – stavový riadok dole ----------
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblStav});
            this.statusStrip.Location = new System.Drawing.Point(0, 723);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1180, 22);
            this.statusStrip.TabIndex = 10;

            this.lblStav.Name = "lblStav";
            this.lblStav.Text = "Pripravené";

            // ---------- ErrorProvider – červený výkričník pri chybnom vstupe ----------
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;

            // ---------- ToolTip – nápoveda po podržaní myši ----------
            this.toolTip.AutoPopDelay = 6000;
            this.toolTip.InitialDelay = 400;
            this.toolTip.ReshowDelay = 100;

            // ---------- NotifyIcon – ikona v oblasti oznámení (pri hodinách) ----------
            this.notifyIcon.Text = "Plánovač úloh";
            this.notifyIcon.Visible = true;
            this.notifyIcon.DoubleClick += new System.EventHandler(this.notifyIcon_DoubleClick);

            // ---------- Timer – každú minútu skontroluje blížiace sa termíny ----------
            this.timerPripomienky.Interval = 60000;
            this.timerPripomienky.Tick += new System.EventHandler(this.timerPripomienky_Tick);

            // ---------- Samotné okno (formulár) ----------
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 745);
            this.Controls.Add(this.grpUloha);
            this.Controls.Add(this.monthCalendar);
            this.Controls.Add(this.btnVsetkyDni);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.dgvUlohy);
            this.Controls.Add(this.btnUpravit);
            this.Controls.Add(this.btnHotovo);
            this.Controls.Add(this.btnOdstranit);
            this.Controls.Add(this.lblPostup);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlHlavicka);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1100, 784);
            this.Name = "HlavnyFormular";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Plánovač školských úloh";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.HlavnyFormular_FormClosing);
            this.Load += new System.EventHandler(this.HlavnyFormular_Load);
            this.Resize += new System.EventHandler(this.HlavnyFormular_Resize);

            this.pnlHlavicka.ResumeLayout(false);
            this.pnlHlavicka.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.grpUloha.ResumeLayout(false);
            this.grpUloha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPriorita)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUlohy)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // ---------- Deklarácie všetkých ovládacích prvkov ----------
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuSubor;
        private System.Windows.Forms.ToolStripMenuItem menuExport;
        private System.Windows.Forms.ToolStripSeparator menuOddelovac;
        private System.Windows.Forms.ToolStripMenuItem menuKoniec;
        private System.Windows.Forms.ToolStripMenuItem menuUlohy;
        private System.Windows.Forms.ToolStripMenuItem menuOdstranitHotove;
        private System.Windows.Forms.ToolStripMenuItem menuPomoc;
        private System.Windows.Forms.ToolStripMenuItem menuOAplikacii;
        private System.Windows.Forms.GroupBox grpUloha;
        private System.Windows.Forms.Label lblNazov;
        private System.Windows.Forms.TextBox txtNazov;
        private System.Windows.Forms.Label lblPredmet;
        private System.Windows.Forms.ComboBox cmbPredmet;
        private System.Windows.Forms.Label lblTyp;
        private System.Windows.Forms.ComboBox cmbTyp;
        private System.Windows.Forms.Label lblTermin;
        private System.Windows.Forms.DateTimePicker dtpTermin;
        private System.Windows.Forms.Label lblPriorita;
        private System.Windows.Forms.NumericUpDown nudPriorita;
        private System.Windows.Forms.Label lblPoznamka;
        private System.Windows.Forms.TextBox txtPoznamka;
        private System.Windows.Forms.Button btnPridat;
        private System.Windows.Forms.Button btnUlozitZmeny;
        private System.Windows.Forms.Button btnVycistit;
        private System.Windows.Forms.MonthCalendar monthCalendar;
        private System.Windows.Forms.Button btnVsetkyDni;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.RadioButton rbVsetky;
        private System.Windows.Forms.RadioButton rbNesplnene;
        private System.Windows.Forms.RadioButton rbHotove;
        private System.Windows.Forms.Label lblHladat;
        private System.Windows.Forms.TextBox txtHladat;
        private System.Windows.Forms.DataGridView dgvUlohy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNazov;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPredmet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTyp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTermin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZostava;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriorita;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStav;
        private System.Windows.Forms.Button btnUpravit;
        private System.Windows.Forms.Button btnHotovo;
        private System.Windows.Forms.Button btnOdstranit;
        private System.Windows.Forms.Label lblPostup;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStav;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.Timer timerPripomienky;
        private System.Windows.Forms.Panel pnlHlavicka;
        private System.Windows.Forms.Label lblNadpis;
        private System.Windows.Forms.Label lblPodnadpis;
        private System.Windows.Forms.Label lblLegPoTermine;
        private System.Windows.Forms.Label lblLegSkoro;
        private System.Windows.Forms.Label lblLeg3Dni;
        private System.Windows.Forms.Label lblLegHotove;
    }
}
