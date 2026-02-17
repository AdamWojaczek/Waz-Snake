using System;
using System.Drawing;

namespace Waz
{
    public class CSegment : CElement
    {          
        public int Numer { get; set; }
              
        public CSegment(int _numer, Point _pozycja, Color _kolor, float _wymiar) : base(_pozycja, _kolor, _wymiar)
        {
            Numer = _numer;            
        }

        public void Ruch(CSegment prowadzacy, EKierunekWeza kierunek, int maxX, int maxY)
        {
            if (Numer > 0)            
                Pozycja = prowadzacy.Pozycja;
            else
            {
                Point p = new Point(Pozycja.X, Pozycja.Y);
                switch (kierunek)
                {
                    case EKierunekWeza.GORA:    p.Y--;  break;
                    case EKierunekWeza.DOL:     p.Y++;  break;
                    case EKierunekWeza.LEWO:    p.X--;  break;
                    case EKierunekWeza.PRAWO:   p.X++;  break;
                }

                if      (p.X > maxX - 1)    p.X = 0;
                else if (p.X < 0)           p.X = maxX - 1;

                if      (p.Y > maxY - 1)    p.Y = 0;
                else if (p.Y < 0)           p.Y = maxY - 1;

                Pozycja = p;
            }
        }
    }
}
