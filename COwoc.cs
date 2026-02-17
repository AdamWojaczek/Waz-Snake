using System.Collections.Generic;
using System.Drawing;

namespace Waz
{
    public class COwoc : CElement
    {
        public COwoc(Point _pozycja, Color _kolor, float _wymiar) : base(_pozycja, _kolor, _wymiar)
        {
        }

        public override void Rysuj(Graphics g)
        {
            base.Rysuj(g);
/*
            Brush b = new SolidBrush(Color.White);
            float x = (float)Pozycja.X * Wymiar;
            float y = (float)Pozycja.Y * Wymiar - Przerwa * 3.0f;
            Font f = new Font(new FontFamily("Arial"), Wymiar * 0.9f);
            g.DrawString(znak, f, b, x, y);
*/
        }
    }
}
