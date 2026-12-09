using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.WebRequestMethods;

namespace Domain
{
    public class Projekcija
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public Film Film { get; set; } = null!;
        public int SalaId { get; set; }
        public Sala Sala { get; set; } = null!;
        public DateTime Pocetak { get; set; }
        public decimal OsnovnaCena { get; set; }
        public List<Karta> Karte { get; set; } = [];
    }
}
