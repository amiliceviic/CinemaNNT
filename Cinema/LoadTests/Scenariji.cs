using NBomber.Contracts;
using NBomber.CSharp;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace LoadTests
{
    public static class Scenariji
    {
        public const string ImeSlobodnaMesta = "slobodna_mesta";
        public const string ImeKupovina = "kupovina";

        public static ScenarioProps SlobodnaMesta(HttpClient http, int[] projekcije, int korisnika, TimeSpan trajanje)
            => Scenario.Create(ImeSlobodnaMesta, async context =>
            {
                var id = projekcije[Random.Shared.Next(projekcije.Length)];
                using var odgovor = await http.GetAsync($"/api/projekcije/{id}/slobodna-mesta");
                var velicina = (int)(odgovor.Content.Headers.ContentLength ?? 0);

                return odgovor.StatusCode == HttpStatusCode.OK
                ? Response.Ok(statusCode: "200", sizeBytes: velicina)
                : Response.Fail(statusCode: ((int)odgovor.StatusCode).ToString(), message: "Neocekivan odgovor");
            })
                .WithoutWarmUp() 
                .WithLoadSimulations(Simulation.KeepConstant(copies: korisnika, during: trajanje))
                .WithMaxFailCount(int.MaxValue);

        public static ScenarioProps Kupovina(HttpClient http, string[] tokeni, int projekcijaId, int[] sedista,
            int korisnika, TimeSpan trajanje)
            => Scenario.Create(ImeKupovina, async context =>
            {
                var sedisteId = sedista[Random.Shared.Next(sedista.Length)];

                using var zahtev = new HttpRequestMessage(HttpMethod.Post, "/api/karte")
                {
                    Content = JsonContent.Create(new { projekcijaId, sedisteId })
                };
                zahtev.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", tokeni[Random.Shared.Next(tokeni.Length)]);

                using var odgovor = await http.SendAsync(zahtev);
                var kod = (int)odgovor.StatusCode;

                return kod switch
                {
                    201 => Response.Ok(statusCode: "201"),
                    409 => Response.Ok(statusCode: "409"),
                    _ => Response.Fail(statusCode: kod.ToString(), message: "Neocekivan odgovor")
                };
            })
                .WithoutWarmUp()
                .WithLoadSimulations(Simulation.KeepConstant(copies: korisnika, during: trajanje))
                .WithMaxFailCount(int.MaxValue);
    }
}
