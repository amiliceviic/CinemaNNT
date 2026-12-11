using NBomber.Contracts.Stats;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LoadTests
{
    public static class Rezultati
    {
        private const string Zaglavlje =
            "Verzija;Scenario;Korisnika;Ponavljanje;OkZahteva;FailZahteva;RPS;MeanMs;P50Ms;P95Ms;P99Ms;" +
            "Kod200;Kod201;Kod409;Karata;DuploProdatihSedista;VisakKarata;TrajanjeProdajeMs";

        public static void Upisi(string koren, string verzija, string scenario, int korisnika, int ponavljanje,
            ScenarioStats s, ProveraProdaje? prodaja)
        {
            Directory.CreateDirectory(koren);
            var fajl = Path.Combine(koren, "rezime.csv");
            if (!File.Exists(fajl))
                File.WriteAllText(fajl, Zaglavlje + Environment.NewLine);

            static string Broj(double x) => x.ToString("F1", CultureInfo.InvariantCulture);
            int Kod(string kod) => s.Ok.StatusCodes.Where(c => c.StatusCode == kod).Sum(c => c.Count);

            var red = string.Join(';',
                verzija, scenario, korisnika, ponavljanje,
                s.Ok.Request.Count, s.Fail.Request.Count,
                Broj(s.Ok.Request.RPS), Broj(s.Ok.Latency.MeanMs),
                Broj(s.Ok.Latency.Percent50), Broj(s.Ok.Latency.Percent95), Broj(s.Ok.Latency.Percent99),
                Kod("200"), Kod("201"), Kod("409"),
                prodaja?.Karata.ToString() ?? "",
                prodaja?.DuplihSedista.ToString() ?? "",
                prodaja?.VisakKarata.ToString() ?? "",
                prodaja?.TrajanjeProdajeMs?.ToString() ?? "");

            File.AppendAllText(fajl, red + Environment.NewLine);
        }
    }
}
