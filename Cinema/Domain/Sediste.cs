using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public abstract class Sediste
    {
        public int Id { get; set; }
        public int SalaId { get; set; }
        public Sala Sala { get; set; } = null!;
        public int Red { get; set; }
        public int Broj { get; set; }
        public virtual decimal CenaZa(Projekcija projekcija) => projekcija.OsnovnaCena;
    }
}
