using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ChytraDomacnost.Tridy
{
    public class Osvetleni : Zarizeni
    {
        public byte barva { get; private set; }
        public double intenzita { get; private set; }

        public void ZmenBarvu(byte b)
        {
            barva = b;
        }
        public void ZmenIntenzitu(double i)
        {
            intenzita = i;
        }
    }
}
