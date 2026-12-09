using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Karta
    {
        public int Id { get; set; }
        public int ProjekcijaId { get; set; }
        public Projekcija Projekcija { get; set; } = null!;
        public int SedisteId { get; set; }
        public Sediste Sediste { get; set; } = null!;
        public string KupacId { get; set; } = string.Empty;
        public decimal Cena { get; set; }
        public DateTime VremeKupovine { get; set; }
    }
}
