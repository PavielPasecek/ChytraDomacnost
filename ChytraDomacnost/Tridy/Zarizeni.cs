using System;
using System.Collections.Generic;
using System.Text;

namespace ChytraDomacnost.Tridy
{
    public abstract class Zarizeni : IZarizeni
    {
        public bool Aktivovano { get; private set; }
        public void Aktivovat()
        {
            Aktivovano = true;
        }
        public void Deaktivovat()
        {
            Aktivovano = false;
        }
    }
}
