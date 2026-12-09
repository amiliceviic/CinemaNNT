using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class VipSediste : Sediste
    {
        public decimal Doplata { get; set; }
        public override decimal CenaZa(Projekcija projekcija) => projekcija.OsnovnaCena + Doplata;
    }
}
