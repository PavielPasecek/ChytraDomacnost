using System;
using System.Collections.Generic;
using System.Text;

namespace ChytraDomacnost.Tridy
{
    public class Zaluzie : Zarizeni
    {
        //| Žaluzie | Šířka, poloha | Změna polohy |

        public float sirka {  get; private set; }

        public string poloha { get; private set; }

        public void ZmenPolohu(string p)
        {
            poloha = p;
        }

        public Zaluzie(float _sirka)
        {
            sirka = _sirka;
        }
    }
}
