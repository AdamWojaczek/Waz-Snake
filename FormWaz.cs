using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;

namespace Waz
{
    public enum EKierunekWeza { GORA = 1, DOL = -1, PRAWO = 2, LEWO = -2 }
    public enum EStanGry { BRAK = 0, URUCHOMIONA, PAUZA, KONIEC_SOMOZJEDZENIE, KONIEC_ZAJETE_POLA }

    public partial class FormWaz : System.Windows.Forms.Form
    {        
        private CGra gra = new CGra();
        private EStanGry stanGry;
        private readonly double[] szybkoscGry = new double[] { 0.25, 0.5, 0.75, 1.0, 1.5, 2.0, 2.5, };
        private int szybkoscIdx;
        private int czasGry;

        public FormWaz()
        {
            InitializeComponent();

            stanGry = EStanGry.BRAK;
            szybkoscIdx = 3;
            gra.plansza = planszaGry;
            zegar.Enabled = false;
            UstawMenu(true, false, false, false);
            ZmienWymiaryPlanszy();
            UstawSzybkoscGry();
            WyswietlEtykiete("Naciśnij START [ENTER],\naby rozpocząć grę");
        }

        private void UstawMenu(bool start, bool pauza, bool wznow, bool restart)
        {
            menuStart.Enabled = start;
            menuPauza.Enabled = pauza;
            menuWznow.Enabled = wznow;
            menuRestart.Enabled = restart;
        }

        private void WyswietlEtykiete(String tekst = "")
        {
            if (tekst.Trim() != "")
                etykietaInfo.Text = tekst;

            Point p = new Point((ClientSize.Width / 2) - (etykietaInfo.Width / 2),
                                (ClientSize.Height / 2) - etykietaInfo.Height);

            etykietaInfo.Location = p;
            etykietaInfo.BringToFront();
            etykietaInfo.Visible = true;            
        }

        private void UkryjEtykiete()
        {
            etykietaInfo.Visible = false;
        }

        private void FormWaz_ResizeEnd(object sender, EventArgs e)
        {
            ZmienWymiaryPlanszy();
        }

        private void FormWaz_Resize(object sender, EventArgs e)
        {
            if ((this.WindowState == FormWindowState.Maximized) ||
                (this.WindowState == FormWindowState.Normal))
                ZmienWymiaryPlanszy();
        }

        private void ZmienWymiaryPlanszy()
        {
            gra.ZmienWymiaryPlanszy(ClientSize);
            info.Left = planszaGry.Left;

            if (etykietaInfo.Visible)
                WyswietlEtykiete();
        }

        private void MenuStart_Click(object sender, EventArgs e)
        {
            stanGry = EStanGry.URUCHOMIONA;
            czasGry = 0;
            UstawMenu(false, true, false, true);
            UkryjEtykiete();            
            zegar.Enabled = gra.Start();
        }

        private void MenuPauza_Click(object sender, EventArgs e)
        {
            stanGry = EStanGry.PAUZA;
            zegar.Enabled = false;
            UstawMenu(false, false, true, true);
            WyswietlEtykiete("Naciśnij WZNÓW [SPACJA],\naby wznowić grę");
        }

        private void MenuWznow_Click(object sender, EventArgs e)
        {
            stanGry = EStanGry.URUCHOMIONA;
            UstawMenu(false, true, false, true);
            UkryjEtykiete();
            zegar.Enabled = true;
        }

        private void MenuRestart_Click(object sender, EventArgs e)
        {
            zegar.Enabled = false;
            czasGry = 0;
            UstawMenu(false, true, false, true);
            UkryjEtykiete();
            stanGry = EStanGry.URUCHOMIONA;
            zegar.Enabled = gra.Restart();
        }

        private void Zegar_Tick(object sender, EventArgs e)
        {
            czasGry += zegar.Interval;
            TimeSpan ts = TimeSpan.FromMilliseconds(czasGry);
            int waga = (int)Math.Pow(2.0, szybkoscIdx);
            Tuple<int, int> wyniki = gra.Ruch(ref stanGry, waga);
            pasekStatusuSegmenty.Text = "Segmenty: " + wyniki.Item1.ToString();
            pasekStatusuPunkty.Text = "Punkty: " + wyniki.Item2.ToString();
            pasekStatusuCzas.Text = "Czas gry: " + ts.ToString(@"hh\:mm\:ss");

            if ((stanGry == EStanGry.KONIEC_SOMOZJEDZENIE) || (stanGry == EStanGry.KONIEC_ZAJETE_POLA))
            {                
                zegar.Enabled = false;
                string info = (stanGry == EStanGry.KONIEC_SOMOZJEDZENIE) ? "SAMOZJEDZENIE" : "WSZYSTKIE POLA ZAJĘTE";
                stanGry = EStanGry.BRAK;
                UstawMenu(true, false, false, false);                
                WyswietlEtykiete("KONIEC GRY\n" + info + "\n\nNaciśnij START [ENTER],\naby rozpocząć nową grę");
            }
        }

        private void FormWaz_KeyDown(object sender, KeyEventArgs e)
        {
            if (stanGry == EStanGry.URUCHOMIONA)
            {
                switch (e.KeyCode)
                {
                    case Keys.Up:       gra.ZmienKierunek(EKierunekWeza.GORA);  break;
                    case Keys.Down:     gra.ZmienKierunek(EKierunekWeza.DOL);   break;
                    case Keys.Right:    gra.ZmienKierunek(EKierunekWeza.PRAWO); break;
                    case Keys.Left:     gra.ZmienKierunek(EKierunekWeza.LEWO);  break;
                    case Keys.Space:    MenuPauza_Click(null, null);            break;
                }
            }
            else if ((stanGry == EStanGry.BRAK) && (e.KeyCode == Keys.Enter))
                MenuStart_Click(null, null);
            else if ((stanGry == EStanGry.PAUZA) && (e.KeyCode == Keys.Space))
                MenuWznow_Click(null, null);
        }

        private void MenuPodstawowa_Click(object sender, EventArgs e)
        {
            szybkoscIdx = 3;
            UstawSzybkoscGry();
        }

        private void MenuSzybciej_Click(object sender, EventArgs e)
        {
            if (szybkoscIdx < szybkoscGry.Count() - 1)
                szybkoscIdx++;
            UstawSzybkoscGry();
        }

        private void MenuWolniej_Click(object sender, EventArgs e)
        {
            if (szybkoscIdx > 0)
                szybkoscIdx--;
            UstawSzybkoscGry();
        }

        private void UstawSzybkoscGry()
        {
            zegar.Interval = (int)(200.0 / szybkoscGry[szybkoscIdx]);
            pasekStatusuSzybkosc.Text = "Szybkość x" + szybkoscGry[szybkoscIdx].ToString() + " (" +  zegar.Interval.ToString() + ")";
        }
    }
}
