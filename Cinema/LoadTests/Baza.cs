using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace LoadTests
{
    public static class Baza
    {
        public static async Task ObrisiKarteAsync()
        {
            await using var konekcija = new SqlConnection(Podesavanja.ConnectionString);
            await konekcija.OpenAsync();
            await using var komanda = new SqlCommand("TRUNCATE TABLE Karte;", konekcija);
            await komanda.ExecuteNonQueryAsync();
        }

        public static async Task<int[]> ProjekcijeZaCitanjeAsync(int broj)
        {
            var lista = new List<int>();
            await using var konekcija = new SqlConnection(Podesavanja.ConnectionString);
            await konekcija.OpenAsync();
            await using var komanda = new SqlCommand(
                "SELECT TOP (@broj) Id " +
                "FROM Projekcije " +
                "WHERE Pocetak > DATEADD(HOUR, 2, GETDATE()) " +
                "ORDER BY Pocetak DESC, Id DESC;",
                konekcija);
            komanda.Parameters.AddWithValue("@broj", broj);

            await using var citac = await komanda.ExecuteReaderAsync();
            while (await citac.ReadAsync())
                lista.Add(citac.GetInt32(0));

            if (lista.Count == 0)
                throw new InvalidOperationException("Nema buducih projekcija. Ponovo napuni bazu.");
            return lista.ToArray();
        }

        public static async Task<(int ProjekcijaId, int[] Sedista)> PremijeraAsync()
        {
            await using var konekcija = new SqlConnection(Podesavanja.ConnectionString);
            await konekcija.OpenAsync();

            int projekcijaId, salaId;
            await using (var komanda = new SqlCommand(
                "SELECT TOP (1) Id, SalaId " +
                "FROM Projekcije " +
                "WHERE Pocetak > DATEADD(HOUR, 2, GETDATE()) " +
                "ORDER BY Pocetak DESC, Id DESC;",
                konekcija))
            await using (var citac = await komanda.ExecuteReaderAsync())
            {
                if (!await citac.ReadAsync())
                    throw new InvalidOperationException("Nema buducih projekcija. Ponovo napuni bazu.");
                projekcijaId = citac.GetInt32(0);
                salaId = citac.GetInt32(1);
            }

            var sedista = new List<int>();
            await using (var komanda = new SqlCommand(
                "SELECT Id " +
                "FROM Sedista " +
                "WHERE SalaId = @salaId;",
                konekcija))
            {
                komanda.Parameters.AddWithValue("@salaId", salaId);
                await using var citac = await komanda.ExecuteReaderAsync();
                while (await citac.ReadAsync())
                    sedista.Add(citac.GetInt32(0));
            }

            return (projekcijaId, sedista.ToArray());
        }

        public static async Task<ProveraProdaje> ProveriProdajuAsync(int projekcijaId)
        {
            const string sql = """
            SELECT
                (SELECT COUNT(*) FROM Karte WHERE ProjekcijaId = @id),
                (SELECT COUNT(DISTINCT SedisteId) FROM Karte WHERE ProjekcijaId = @id),
                (SELECT COUNT(*) FROM (
                    SELECT SedisteId FROM Karte WHERE ProjekcijaId = @id
                    GROUP BY SedisteId HAVING COUNT(*) > 1) AS d),
                (SELECT DATEDIFF_BIG(MILLISECOND, MIN(VremeKupovine), MAX(VremeKupovine))
                 FROM Karte WHERE ProjekcijaId = @id);
            """;

            await using var konekcija = new SqlConnection(Podesavanja.ConnectionString);
            await konekcija.OpenAsync();
            await using var komanda = new SqlCommand(sql, konekcija);
            komanda.Parameters.AddWithValue("@id", projekcijaId);

            await using var citac = await komanda.ExecuteReaderAsync();
            await citac.ReadAsync();

            return new ProveraProdaje(
                Karata: citac.GetInt32(0),
                RazlicitihSedista: citac.GetInt32(1),
                DuplihSedista: citac.GetInt32(2),
                TrajanjeProdajeMs: citac.IsDBNull(3) ? null : citac.GetInt64(3));
        }
    }

    public record ProveraProdaje(int Karata, int RazlicitihSedista, int DuplihSedista, long? TrajanjeProdajeMs)
    {
        public int VisakKarata => Karata - RazlicitihSedista;
    }
}
