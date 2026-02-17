namespace Waz
{
    partial class FormWaz
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormWaz));
            this.menuGlowne = new System.Windows.Forms.MenuStrip();
            this.menuStart = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPauza = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWznow = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRestart = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSzybkoscGry = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSzybciej = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPodstawowa = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWolniej = new System.Windows.Forms.ToolStripMenuItem();
            this.zegar = new System.Windows.Forms.Timer(this.components);
            this.etykietaInfo = new System.Windows.Forms.Label();
            this.planszaGry = new System.Windows.Forms.Panel();
            this.info = new System.Windows.Forms.Label();
            this.pasekStatusu = new System.Windows.Forms.StatusStrip();
            this.pasekStatusuSegmenty = new System.Windows.Forms.ToolStripStatusLabel();
            this.pasekStatusuPunkty = new System.Windows.Forms.ToolStripStatusLabel();
            this.pasekStatusuSzybkosc = new System.Windows.Forms.ToolStripStatusLabel();
            this.pasekStatusuCzas = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuGlowne.SuspendLayout();
            this.pasekStatusu.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuGlowne
            // 
            this.menuGlowne.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuStart,
            this.menuPauza,
            this.menuWznow,
            this.menuRestart,
            this.menuSzybkoscGry});
            this.menuGlowne.Location = new System.Drawing.Point(0, 0);
            this.menuGlowne.Name = "menuGlowne";
            this.menuGlowne.Size = new System.Drawing.Size(540, 28);
            this.menuGlowne.TabIndex = 0;
            this.menuGlowne.Text = "menuStrip1";
            // 
            // menuStart
            // 
            this.menuStart.Name = "menuStart";
            this.menuStart.ShortcutKeyDisplayString = "F5";
            this.menuStart.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.menuStart.Size = new System.Drawing.Size(52, 24);
            this.menuStart.Text = "&Start";
            this.menuStart.Click += new System.EventHandler(this.MenuStart_Click);
            // 
            // menuPauza
            // 
            this.menuPauza.Name = "menuPauza";
            this.menuPauza.ShortcutKeyDisplayString = "F8";
            this.menuPauza.ShortcutKeys = System.Windows.Forms.Keys.F8;
            this.menuPauza.Size = new System.Drawing.Size(60, 24);
            this.menuPauza.Text = "&Pauza";
            this.menuPauza.Click += new System.EventHandler(this.MenuPauza_Click);
            // 
            // menuWznow
            // 
            this.menuWznow.Name = "menuWznow";
            this.menuWznow.ShortcutKeyDisplayString = "F6";
            this.menuWznow.ShortcutKeys = System.Windows.Forms.Keys.F6;
            this.menuWznow.Size = new System.Drawing.Size(70, 24);
            this.menuWznow.Text = "&Wznów";
            this.menuWznow.Click += new System.EventHandler(this.MenuWznow_Click);
            // 
            // menuRestart
            // 
            this.menuRestart.Name = "menuRestart";
            this.menuRestart.Size = new System.Drawing.Size(67, 24);
            this.menuRestart.Text = "&Restart";
            this.menuRestart.Click += new System.EventHandler(this.MenuRestart_Click);
            // 
            // menuSzybkoscGry
            // 
            this.menuSzybkoscGry.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSzybciej,
            this.menuPodstawowa,
            this.menuWolniej});
            this.menuSzybkoscGry.Name = "menuSzybkoscGry";
            this.menuSzybkoscGry.Size = new System.Drawing.Size(106, 24);
            this.menuSzybkoscGry.Text = "Szybkość &gry";
            // 
            // menuSzybciej
            // 
            this.menuSzybciej.Name = "menuSzybciej";
            this.menuSzybciej.ShortcutKeyDisplayString = "";
            this.menuSzybciej.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.menuSzybciej.Size = new System.Drawing.Size(214, 24);
            this.menuSzybciej.Text = "Szybciej";
            this.menuSzybciej.Click += new System.EventHandler(this.MenuSzybciej_Click);
            // 
            // menuPodstawowa
            // 
            this.menuPodstawowa.Name = "menuPodstawowa";
            this.menuPodstawowa.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.menuPodstawowa.Size = new System.Drawing.Size(214, 24);
            this.menuPodstawowa.Text = "Podstawowa";
            this.menuPodstawowa.Click += new System.EventHandler(this.MenuPodstawowa_Click);
            // 
            // menuWolniej
            // 
            this.menuWolniej.Name = "menuWolniej";
            this.menuWolniej.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.menuWolniej.Size = new System.Drawing.Size(214, 24);
            this.menuWolniej.Text = "Wolniej";
            this.menuWolniej.Click += new System.EventHandler(this.MenuWolniej_Click);
            // 
            // zegar
            // 
            this.zegar.Interval = 200;
            this.zegar.Tick += new System.EventHandler(this.Zegar_Tick);
            // 
            // etykietaInfo
            // 
            this.etykietaInfo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.etykietaInfo.AutoSize = true;
            this.etykietaInfo.BackColor = System.Drawing.Color.LavenderBlush;
            this.etykietaInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.etykietaInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.etykietaInfo.Font = new System.Drawing.Font("Calibri", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.etykietaInfo.ForeColor = System.Drawing.Color.DarkRed;
            this.etykietaInfo.Location = new System.Drawing.Point(170, 245);
            this.etykietaInfo.Margin = new System.Windows.Forms.Padding(3);
            this.etykietaInfo.Name = "etykietaInfo";
            this.etykietaInfo.Size = new System.Drawing.Size(179, 35);
            this.etykietaInfo.TabIndex = 3;
            this.etykietaInfo.Text = "Naciśnij START";
            this.etykietaInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // planszaGry
            // 
            this.planszaGry.BackColor = System.Drawing.Color.Black;
            this.planszaGry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.planszaGry.Location = new System.Drawing.Point(10, 35);
            this.planszaGry.Name = "planszaGry";
            this.planszaGry.Size = new System.Drawing.Size(520, 520);
            this.planszaGry.TabIndex = 4;
            // 
            // info
            // 
            this.info.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.info.AutoSize = true;
            this.info.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.info.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.info.Location = new System.Drawing.Point(33, 562);
            this.info.Name = "info";
            this.info.Size = new System.Drawing.Size(95, 19);
            this.info.TabIndex = 5;
            this.info.Text = "Informacje...";
            // 
            // pasekStatusu
            // 
            this.pasekStatusu.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.pasekStatusu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.pasekStatusu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pasekStatusuSegmenty,
            this.pasekStatusuPunkty,
            this.pasekStatusuSzybkosc,
            this.pasekStatusuCzas});
            this.pasekStatusu.Location = new System.Drawing.Point(0, 562);
            this.pasekStatusu.Name = "pasekStatusu";
            this.pasekStatusu.Size = new System.Drawing.Size(540, 26);
            this.pasekStatusu.TabIndex = 6;
            this.pasekStatusu.Text = "statusStrip1";
            // 
            // pasekStatusuSegmenty
            // 
            this.pasekStatusuSegmenty.Name = "pasekStatusuSegmenty";
            this.pasekStatusuSegmenty.Size = new System.Drawing.Size(104, 21);
            this.pasekStatusuSegmenty.Text = "Segmenty: 0";
            // 
            // pasekStatusuPunkty
            // 
            this.pasekStatusuPunkty.Name = "pasekStatusuPunkty";
            this.pasekStatusuPunkty.Size = new System.Drawing.Size(81, 21);
            this.pasekStatusuPunkty.Text = "Punkty: 0";
            // 
            // pasekStatusuSzybkosc
            // 
            this.pasekStatusuSzybkosc.Name = "pasekStatusuSzybkosc";
            this.pasekStatusuSzybkosc.Size = new System.Drawing.Size(129, 21);
            this.pasekStatusuSzybkosc.Text = "Szybkość: 100%";
            // 
            // pasekStatusuCzas
            // 
            this.pasekStatusuCzas.Name = "pasekStatusuCzas";
            this.pasekStatusuCzas.Size = new System.Drawing.Size(143, 21);
            this.pasekStatusuCzas.Text = "Czas gry: 00:00:00";
            // 
            // FormWaz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGreen;
            this.ClientSize = new System.Drawing.Size(540, 588);
            this.Controls.Add(this.etykietaInfo);
            this.Controls.Add(this.pasekStatusu);
            this.Controls.Add(this.info);
            this.Controls.Add(this.planszaGry);
            this.Controls.Add(this.menuGlowne);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuGlowne;
            this.MinimumSize = new System.Drawing.Size(516, 586);
            this.Name = "FormWaz";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Wąż";
            this.ResizeEnd += new System.EventHandler(this.FormWaz_ResizeEnd);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormWaz_KeyDown);
            this.Resize += new System.EventHandler(this.FormWaz_Resize);
            this.menuGlowne.ResumeLayout(false);
            this.menuGlowne.PerformLayout();
            this.pasekStatusu.ResumeLayout(false);
            this.pasekStatusu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuGlowne;
        private System.Windows.Forms.ToolStripMenuItem menuStart;
        private System.Windows.Forms.ToolStripMenuItem menuPauza;
        private System.Windows.Forms.ToolStripMenuItem menuRestart;
        private System.Windows.Forms.ToolStripMenuItem menuSzybkoscGry;
        private System.Windows.Forms.ToolStripMenuItem menuWolniej;
        private System.Windows.Forms.ToolStripMenuItem menuSzybciej;
        private System.Windows.Forms.Timer zegar;
        private System.Windows.Forms.ToolStripMenuItem menuWznow;
        private System.Windows.Forms.Label etykietaInfo;
        private System.Windows.Forms.Panel planszaGry;
        private System.Windows.Forms.Label info;
        private System.Windows.Forms.StatusStrip pasekStatusu;
        private System.Windows.Forms.ToolStripStatusLabel pasekStatusuPunkty;
        private System.Windows.Forms.ToolStripStatusLabel pasekStatusuSegmenty;
        private System.Windows.Forms.ToolStripStatusLabel pasekStatusuSzybkosc;
        private System.Windows.Forms.ToolStripStatusLabel pasekStatusuCzas;
        private System.Windows.Forms.ToolStripMenuItem menuPodstawowa;
    }
}

