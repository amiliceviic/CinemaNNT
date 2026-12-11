using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace LoadTests
{
    public static class Prijava
    {
        private record PrijavaOdgovor(string AccessToken);

        public static async Task<string[]> PrijaviTestKupceAsync(HttpClient http)
        {
            var zadaci = Enumerable.Range(1, Podesavanja.BrojTestKupaca).Select(async i =>
            {
                var odgovor = await http.PostAsJsonAsync("/api/auth/prijava", new
                {
                    email = $"kupac{i:000}@test.rs",
                    lozinka = Podesavanja.LozinkaTestKupaca
                });
                odgovor.EnsureSuccessStatusCode();

                var telo = await odgovor.Content.ReadFromJsonAsync<PrijavaOdgovor>();
                return telo!.AccessToken;
            });

            return await Task.WhenAll(zadaci);
        }
    }
}
