using System;
using System.Drawing;

namespace Waz
{
    public class CElement
    {
        public Point Pozycja { get; set; }      // współrzędne położenia na planszy (logiczne X, Y), nie piksele!
        public Color Kolor { get; set; }
        public float Wymiar { get; set; }      // aktualny wymiar w pikselach

        public CElement(Point _pozycja, Color _kolor, float _wymiar)
        {
            Pozycja = _pozycja;
            Kolor = _kolor;
            Wymiar = _wymiar;
        }

        public bool Kolizja(CElement e)
        {
            return (Pozycja == e.Pozycja);
        }

        public virtual void Rysuj(Graphics g)
        {
            Brush b = new SolidBrush(Kolor);
            RectangleF r = new RectangleF(Pozycja.X * Wymiar, Pozycja.Y * Wymiar, Wymiar - 1, Wymiar - 1);
            g.FillRectangle(b, r);
        }

        #region ZAKOMENTOWANE
        /*
        public static bool operator ==(CElement e1, CElement e2)
        {
            return (e1.Pozycja == e2.Pozycja);
        }
        public static bool operator !=(CElement e1, CElement e2)
        {
            return (e1.Pozycja != e2.Pozycja);
        }
        public override bool Equals(object obj)
        {
            bool wynik;

            if ((obj == null) || (GetType() != obj.GetType()))
                wynik = false;
            else
                wynik = (Pozycja == ((CElement)obj).Pozycja);

            return wynik;
        }
        public override int GetHashCode()
        {
            return Pozycja.GetHashCode();
        }
        */
        #endregion
    }
}
