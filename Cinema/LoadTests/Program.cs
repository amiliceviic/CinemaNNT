using LoadTests;
using NBomber.Contracts.Stats;
using NBomber.CSharp;

var verzija = args.Length > 0 ? args[0].ToUpperInvariant() : "A";
var proba = args.Contains("proba");

var nivoi = proba ? new[] { 5 } : Podesavanja.NivoiKorisnika;
var ponavljanja = proba ? 1 : Podesavanja.BrojPonavljanja;
var trajanje = proba ? TimeSpan.FromSeconds(10) : Podesavanja.TrajanjeMerenja;
var koren = Path.Combine("results", proba ? "proba" : verzija);

using var http = new HttpClient(new SocketsHttpHandler
{
    PooledConnectionLifetime = TimeSpan.FromMinutes(10),
    MaxConnectionsPerServer = int.MaxValue
})
{
    BaseAddress = new Uri(Podesavanja.ApiUrl),
    Timeout = TimeSpan.FromSeconds(60)
};

try
{
    using var provera = await http.GetAsync("/api/sale");
}
catch (HttpRequestException)
{
    Console.WriteLine($"API ne odgovara na {Podesavanja.ApiUrl}. Pokreni ga sa profilom loadtest.");
    return;
}

Console.WriteLine($"Verzija {verzija}{(proba ? " (proba)" : "")}: priprema...");
var tokeni = await Prijava.PrijaviTestKupceAsync(http);
var projekcije = await Baza.ProjekcijeZaCitanjeAsync(Podesavanja.BrojProjekcijaZaCitanje);
var (premijeraId, sedista) = await Baza.PremijeraAsync();
Console.WriteLine($"Tokena: {tokeni.Length}, projekcija za citanje: {projekcije.Length}, premijera: {premijeraId} ({sedista.Length} sedista)");

await Zagrevanje.ZagrejAsync(http, tokeni, projekcije, premijeraId, sedista);

for (int p = 1; p <= ponavljanja; p++)
{
    foreach (var scenario in new[] { Scenariji.ImeSlobodnaMesta, Scenariji.ImeKupovina })
    {
        foreach (var korisnika in nivoi)
        {
            await Baza.ObrisiKarteAsync();               // isto pocetno stanje za svako merenje
            await Task.Delay(Podesavanja.PauzaIzmeduMerenja);

            var props = scenario == Scenariji.ImeSlobodnaMesta
                ? Scenariji.SlobodnaMesta(http, projekcije, korisnika, trajanje)
                : Scenariji.Kupovina(http, tokeni, premijeraId, sedista, korisnika, trajanje);

            var naziv = $"{scenario}_{korisnika}_r{p}";
            var rezultat = NBomberRunner
                .RegisterScenarios(props)
                .WithTestSuite("bioskop")
                .WithTestName($"{verzija}_{naziv}")
                .WithReportFolder(Path.Combine(koren, naziv))
                .WithReportFormats(ReportFormat.Html, ReportFormat.Md, ReportFormat.Csv)
                .Run();

            var stats = rezultat.ScenarioStats.First(s => s.ScenarioName == scenario);
            var prodaja = scenario == Scenariji.ImeKupovina
                ? await Baza.ProveriProdajuAsync(premijeraId)
                : null;

            Rezultati.Upisi(koren, verzija, scenario, korisnika, p, stats, prodaja);
            Console.WriteLine($">>> {naziv}: RPS {stats.Ok.Request.RPS:F0}, p95 {stats.Ok.Latency.Percent95:F0} ms"
                + (prodaja is null ? "" : $", karata {prodaja.Karata}, duplo prodatih sedista {prodaja.DuplihSedista}"));
        }
    }
}

await Baza.ObrisiKarteAsync();
Console.WriteLine($"Gotovo. Rezime: {Path.Combine(koren, "rezime.csv")}");