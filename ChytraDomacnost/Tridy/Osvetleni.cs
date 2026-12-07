using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ChytraDomacnost.Tridy
{
    public class Osvetleni : Zarizeni
    {
        public byte barva { get; private set; }
        public float intenzita { get; private set; }

        public void ZmenBarvu(byte b)
        {
            barva = b;
        }
        public void ZmenIntenzitu(float i)
        {
            intenzita = i;
        }
    }
}
