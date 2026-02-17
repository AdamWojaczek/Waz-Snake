using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;

namespace Waz
{
    public class COwoce : List<COwoc>
    {
        private readonly int rozmiarPlanszy;

        public COwoce(int _rozmiarPlanszy)
        {
            rozmiarPlanszy = _rozmiarPlanszy;                       
        }

        public void Usun()
        {
            this.Clear();
        }

        public void UstawWymiarOwocow(float wymiar)
        {
            for (int i = 0; i < this.Count; i++)
                this[i].Wymiar = wymiar;
        }

        public void Dodaj(Point p, float wymiar)
        {
            this.Add(new COwoc(p, Color.Green, wymiar));
        }

        public void Rysuj(Graphics g)
        {
            for (int i = 0; i < this.Count; i++)
                this[i].Rysuj(g);
        }

        public void Usun(COwoc owoc)
        {
            this.Remove(owoc);
        }

        public bool SprawdzZajetoscPola(Point p)
        {
            bool zajete = false;
            for (int i = 0; (i < this.Count) && !zajete; i++)
                zajete = (this[i].Pozycja == p);
            return zajete;
        }
    }

}
