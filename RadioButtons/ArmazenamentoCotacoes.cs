using System.Text.Json;

namespace RadioButtons
{
    public class ArmazenamentoCotacoes
    {
        private readonly string _pasta = FileSystem.AppDataDirectory;

        private string Caminho(string moeda)
        {
            return Path.Combine(_pasta, $"cotacoes_{moeda}.json");
        }

        public async Task SalvarAsync(string moeda, CurrencyRates taxas)
        {
            string json = JsonSerializer.Serialize(taxas);
            await File.WriteAllTextAsync(Caminho(moeda), json);
        }

        public async Task<CurrencyRates> LerAsync(string moeda)
        {
            string caminho = Caminho(moeda);

            if (!File.Exists(caminho))
                return null;

            string json = await File.ReadAllTextAsync(caminho);
            return JsonSerializer.Deserialize<CurrencyRates>(json);
        }
    }
}