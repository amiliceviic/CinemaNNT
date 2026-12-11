using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace LoadTests
{
    public static class Zagrevanje
    {
        public static async Task ZagrejAsync(HttpClient http, string[] tokeni, int[] projekcije, int premijeraId, int[] sedista)
        {
            Console.WriteLine("Zagrevanje...");

            await Parallel.ForEachAsync(Enumerable.Range(0, 1000),
                new ParallelOptions { MaxDegreeOfParallelism = 50 },
                async (i, ct) =>
                {
                    using var citanje = await http.GetAsync($"/api/projekcije/{projekcije[i % projekcije.Length]}/slobodna-mesta", ct);

                    using var zahtev = new HttpRequestMessage(HttpMethod.Post, "/api/karte")
                    {
                        Content = JsonContent.Create(new { projekcijaId = premijeraId, sedisteId = sedista[i % sedista.Length] })
                    };
                    zahtev.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokeni[i % tokeni.Length]);
                    using var kupovina = await http.SendAsync(zahtev, ct);
                });

            await Baza.ObrisiKarteAsync();
        }
    }
}
