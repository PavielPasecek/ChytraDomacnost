using System;
using System.Collections.Generic;
using System.Text;

namespace ChytraDomacnost.Tridy
{
    public interface IZarizeni
    {
        public bool Aktivovano { get; }
        public void Aktivovat();
        public void Deaktivovat();
    }
}
