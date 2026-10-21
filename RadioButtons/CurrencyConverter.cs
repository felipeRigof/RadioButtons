using System.Text.Json;

namespace RadioButtons
{
    public class CurrencyConverter
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly ArmazenamentoCotacoes _armazenamento = new ArmazenamentoCotacoes();
        private readonly Dictionary<string, CurrencyRates> _cotacoes = new Dictionary<string, CurrencyRates>();

        public static readonly string[] Moedas = { "USD", "BRL", "EUR", "ARS" };

        public bool UsandoDadosOffline { get; private set; }

        public async Task InicializarAsync()
        {
            UsandoDadosOffline = false;

            foreach (string moeda in Moedas)
            {
                try
                {
                    CurrencyRates taxas = await GetRatesAsync(moeda);
                    _cotacoes[moeda] = taxas;
                    await _armazenamento.SalvarAsync(moeda, taxas);
                }
                catch
                {
                    CurrencyRates salvas = await _armazenamento.LerAsync(moeda);

                    if (salvas != null)
                    {
                        _cotacoes[moeda] = salvas;
                        UsandoDadosOffline = true;
                    }
                }
            }
        }

        public async Task<CurrencyRates> GetRatesAsync(string baseCurrency)
        {
            var url = $"https://open.er-api.com/v6/latest/{baseCurrency}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<CurrencyRates>(jsonString);
        }

        public decimal ConvertValue(decimal amount, string from, string to)
        {
            if (from == to)
                return amount;

            if (!_cotacoes.TryGetValue(from, out CurrencyRates taxas) ||
                !taxas.rates.TryGetValue(to, out decimal taxa))
                throw new InvalidOperationException($"Cotação de {from} para {to} indisponível.");

            return amount * taxa;
        }
    }
}