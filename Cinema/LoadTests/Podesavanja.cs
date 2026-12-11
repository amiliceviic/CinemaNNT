using System;
using System.Collections.Generic;
using System.Text;

namespace LoadTests
{
    public static class Podesavanja
    {
        public const string ApiUrl = "http://localhost:5249";

        public const string ConnectionString =
            "Server=(localdb)\\mssqllocaldb;Database=Cinema;Trusted_Connection=True;TrustServerCertificate=True";

        public static readonly int[] NivoiKorisnika = [5, 100, 1000];
        public const int BrojPonavljanja = 3;
        public static readonly TimeSpan TrajanjeMerenja = TimeSpan.FromSeconds(30);
        public static readonly TimeSpan PauzaIzmeduMerenja = TimeSpan.FromSeconds(5);

        public const int BrojTestKupaca = 100;
        public const string LozinkaTestKupaca = "Test123!";
        public const int BrojProjekcijaZaCitanje = 50;
    }
}
