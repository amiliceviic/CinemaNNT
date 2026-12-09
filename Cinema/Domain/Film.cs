using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Film
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public int TrajanjeMinuta { get; set; }
        public string? Opis { get; set; }
        public List<Projekcija> Projekcije { get; set; } = [];
    }
}
