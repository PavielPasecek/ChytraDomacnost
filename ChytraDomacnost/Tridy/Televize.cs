using System;
using System.Collections.Generic;
using System.Text;

namespace ChytraDomacnost.Tridy
{
    public class Televize : Zarizeni
    {
        public string znacka {  get; private set; }
        public byte hlasitost { get; private set; }
        public byte kanal { get; private set; }

        public void ZmenZnacku(string z)
        {
            znacka = z;
        }
        public void ZmenHlasitost(byte h)
        {
            hlasitost = h;
        }
        public void ZmenKanal(byte k)
        {
            kanal = k;
        }

        public Televize(string znak)
        {
            znacka = znak;
        }
    }
}
