using System.Collections.Generic;
using System.Drawing;

namespace Waz
{
    public class CWaz
    {
        private List<CSegment> segmenty = new List<CSegment>();
        private List<COwoc> zjedzone = new List<COwoc>();
        private readonly int rozmiarPlanszy;
        EKierunekWeza kierunek;

        public CWaz(int _rozmiarPlanszy)
        {
            rozmiarPlanszy = _rozmiarPlanszy;            
        }

        public void Usun()
        {
            segmenty.Clear();
            zjedzone.Clear();
        }

        public void Utworz(float wymiarSegmentu, int dlugoscPoczatkowa)
        {            
            Usun();

            kierunek = EKierunekWeza.PRAWO;
            int start = rozmiarPlanszy / 2;
            for (int i = 0; i < dlugoscPoczatkowa; i++)
            {
                CSegment s = new CSegment(i, new Point(start - i, start),
                                          (i == 0) ? Color.DarkBlue : Color.BlueViolet, wymiarSegmentu);
                segmenty.Add(s);
            }
        }

        public int Dlugosc()
        {
            return segmenty.Count;
        }

        public void DodajSegment(Point p)
        {
            CSegment s = new CSegment(segmenty.Count, new Point(p.X, p.Y), Color.BlueViolet, segmenty[0].Wymiar);
            segmenty.Add(s);
        }

        public void Rysuj(Graphics g)
        {
            for (int i = 0; i < segmenty.Count; i++)
                segmenty[i].Rysuj(g);
        }

        public void UstawWymiarSegmentow(float wymiar)
        {
            for (int i = 0; i < segmenty.Count; i++)
                segmenty[i].Wymiar = wymiar;
        }

        public void ZmienKierunek(EKierunekWeza kierunek)
        {
            if ((int)this.kierunek + (int)kierunek != 0)    // nie można zmienić kierunku o 180 stopni za jednum razem
                this.kierunek = kierunek;
        }

        public void Ruch()
        {
            for (int i = segmenty.Count - 1; i > 0; i--)
            {
                if (i == segmenty.Count - 1)
                {
                    bool dodac = false;
                    for (int j = 0; (j < zjedzone.Count) && !dodac; j++)
                    {
                        if (segmenty[i].Kolizja(zjedzone[j]))
                        {
                            dodac = true;
                            DodajSegment(new Point(segmenty[i].Pozycja.X, segmenty[i].Pozycja.Y));
                            zjedzone.RemoveAt(j);
                        }
                    }
                }

                CSegment prowadzacy = segmenty[i - 1];
                segmenty[i].Ruch(prowadzacy, kierunek, rozmiarPlanszy, rozmiarPlanszy);
            }

            CSegment glowa = segmenty[0];
            segmenty[0].Ruch(glowa, kierunek, rozmiarPlanszy, rozmiarPlanszy);
        }


        public bool SprawdzSamozjadanie()
        {
            bool samozjadanie = false;
            for (int i = 1; (i < segmenty.Count) && !samozjadanie; i++)
                samozjadanie = segmenty[0].Kolizja(segmenty[i]);
            return samozjadanie;
        }

        public bool SprawdzZjedzenieOwocu(COwoc owoc)
        {
            return segmenty[0].Kolizja(owoc);
        }

        public bool SprawdzZajetoscPola(Point p)
        {
            bool zajete = false;
            for (int i = 0; (i < segmenty.Count) && !zajete; i++)
                zajete = (segmenty[i].Pozycja == p);
            return zajete;
        }

        public void Zjadlem(COwoc owoc)
        {
            zjedzone.Add(new COwoc(new Point(owoc.Pozycja.X, owoc.Pozycja.Y), Color.DarkRed, owoc.Wymiar));
        }
    }
}
