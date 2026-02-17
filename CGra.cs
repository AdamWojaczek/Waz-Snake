using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Media;

namespace Waz
{
    public class CGra
    {
        public Panel plansza = null;           // plansza - panel graficzny dla rysowania elementów gry
        private int rozmiarPlanszy;             // rozmiarPlanszy - logiczny = liczba pól; wymiarPlanszy = aktualna liczba pikseli
        private CWaz waz;                       // poruszający się po planszy wąż
        private COwoce owoce;                   // lista owoców
        Random los;                             // generator losowy
        private int punkty;                     // liczba zdobytych punktów suma: segment * waga

/*        public Panel PlanszaGry
        {
            get => plansza;
            set => plansza = value;
        }
*/
        public CGra()
        {
            rozmiarPlanszy = 20;
            los = new Random(Environment.TickCount);
            waz = new CWaz(rozmiarPlanszy);
            owoce = new COwoce(rozmiarPlanszy);            
        }

        public void ZmienWymiaryPlanszy(Size r)
        {                       
            int goraDol = 70, lewoPrawo = 0;
            int x = r.Width - lewoPrawo;
            int y = r.Height - goraDol;

            if (x > y)
                x = y;
            else
                y = x;

            plansza.Width = x;
            plansza.Height = y;
            plansza.Location = new Point((r.Width - plansza.Width) / 2, (r.Height - plansza.Height) / 2);

            float wymiar = ObliczWymiarElementuPola();
            owoce.UstawWymiarOwocow(wymiar);
            waz.UstawWymiarSegmentow(wymiar);            

            Rysuj();
        }

        private void Rysuj()
        {
            Graphics g = plansza.CreateGraphics();
            g.Clear(plansza.BackColor);
            owoce.Rysuj(g);
            waz.Rysuj(g);            
            g.Dispose();
        }

        public void WyczyscGre()
        {
            punkty = 0;
            owoce.Usun();
            waz.Usun();
            Rysuj();
        }

        public bool Start()
        {
            WyczyscGre();            
            waz.Utworz(ObliczWymiarElementuPola(), 3);            
            LosujOwoc();
            LosujOwoc();
            Rysuj();
            return true;
        }

        public bool Restart()
        {
            return Start();
        }

        public Tuple<int, int> Ruch(ref EStanGry stan, int waga)
        {
            waz.Ruch();

            if (waz.SprawdzSamozjadanie())
            {
                SystemSounds.Beep.Play();
                SystemSounds.Beep.Play();
                SystemSounds.Beep.Play();
                stan = EStanGry.KONIEC_SOMOZJEDZENIE;
            }
            else
            {
                bool zjedzenieOwocu = false;
                for (int i = 0; (i < owoce.Count) && !zjedzenieOwocu; i++)
                {
                    zjedzenieOwocu = waz.SprawdzZjedzenieOwocu(owoce[i]);
                    if (zjedzenieOwocu)
                    {
                        SystemSounds.Beep.Play();
                        waz.Zjadlem(owoce[i]);
                        owoce.Usun(owoce[i]);
                        punkty += waga;
                        if (!LosujOwoc())
                            stan = EStanGry.KONIEC_ZAJETE_POLA;
                    }
                }
            }

            Rysuj();
            return new Tuple<int, int>(waz.Dlugosc(), punkty);
        }

        public void ZmienKierunek(EKierunekWeza kierunek)
        {
            waz.ZmienKierunek(kierunek);
        }

        private float ObliczWymiarElementuPola()
        {
            return (float)plansza.Width / (float)rozmiarPlanszy;
        }

        private bool LosujOwoc()
        {
            bool czyOwoc = false, zapelnienie = false, konflikt;            
            Point p = new Point();
            int licznikProb = 10;

            while (!czyOwoc && !zapelnienie)
            {
                konflikt = false;
                if (licznikProb > 0)
                {
                    p.X = los.Next(0, rozmiarPlanszy - 1);
                    p.Y = los.Next(0, rozmiarPlanszy - 1);                    
                    for (int i = 0; (i < owoce.Count) && !konflikt; i++)
                        konflikt = owoce.SprawdzZajetoscPola(p) || waz.SprawdzZajetoscPola(p);

                    if (konflikt)
                        licznikProb--;
                }
                else if (licznikProb == 0)
                {
                    konflikt = true;
                    for (int i = 0; (i < rozmiarPlanszy) && konflikt; i++)
                        for (int j = 0; (j < rozmiarPlanszy) && konflikt; j++)
                        {
                            p.X = i; p.Y = j;
                            konflikt = owoce.SprawdzZajetoscPola(p) || waz.SprawdzZajetoscPola(p);
                        }

                    if (konflikt)
                        zapelnienie = true;
                }
                else
                    zapelnienie = true;

                if (!zapelnienie && !konflikt)
                {
                    czyOwoc = true;
                    owoce.Dodaj(p, ObliczWymiarElementuPola());
                }
            }

            return czyOwoc;
        }
    }
}
