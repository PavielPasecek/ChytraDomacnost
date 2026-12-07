using System;
using System.Collections.Generic;
using System.Text;

namespace ChytraDomacnost.Tridy
{
    public class Klimatizace : Zarizeni
    {
        //| Klimatizace | Aktuální a požadovaná teplota | Nastavení požadované teploty |

        public float teplota {  get; set; }
        public float pozadovanaTeplota {  get; private set; }

        public void ZmenTeplotu(float t)
        {
            pozadovanaTeplota = t;
        }
    }
}
