namespace RadioButtons
{
    public partial class MainPage : ContentPage
    {
        CurrencyConverter currencyConverter;
        bool cotacoesCarregadas;

        public MainPage()
        {
            InitializeComponent();

            currencyConverter = new CurrencyConverter();

            pickFrom.ItemsSource = CurrencyConverter.Moedas;
            pickTo.ItemsSource = CurrencyConverter.Moedas;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (cotacoesCarregadas)
                return;

            lbStatus.Text = "Atualizando cotações...";

            await currencyConverter.InicializarAsync();
            cotacoesCarregadas = true;

            lbStatus.Text = currencyConverter.UsandoDadosOffline
                ? "Sem conexão: usando as últimas cotações salvas."
                : "Cotações atualizadas.";
        }

        private async void RadioButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (!e.Value)
                return;

            RadioButton rb = sender as RadioButton;

            string moeda = rb.Content.ToString() switch
            {
                "Dolar" => "USD",
                "Euro" => "EUR",
                "Pesos" => "ARS",
                _ => null
            };

            if (moeda == null)
                return;

            if (!decimal.TryParse(txValor.Text, out decimal valor))
            {
                lbValorConvertido.Text = "Valor inválido";
                return;
            }

            try
            {
                decimal convertido = currencyConverter.ConvertValue(valor, "BRL", moeda);
                lbValorConvertido.Text = String.Format("{0:F2} {1}", convertido, moeda);
            }
            catch (InvalidOperationException)
            {
                await DisplayAlert("Cotação indisponível",
                    "Conecte-se à internet ao menos uma vez para baixar as cotações.", "OK");
            }
        }

        private async void btConverterPicker_Clicked(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txValor.Text, out decimal amount))
            {
                lbValorConvertidoPicker.Text = "Valor inválido";
                return;
            }

            string from = pickFrom.SelectedItem as string;
            string to = pickTo.SelectedItem as string;

            if (from == null || to == null)
            {
                lbValorConvertidoPicker.Text = "Escolha as duas moedas";
                return;
            }

            try
            {
                decimal convertedValue = currencyConverter.ConvertValue(amount, from, to);
                lbValorConvertidoPicker.Text = String.Format("{0:F2} {1}", convertedValue, to);
            }
            catch (InvalidOperationException)
            {
                await DisplayAlert("Cotação indisponível",
                    "Conecte-se à internet ao menos uma vez para baixar as cotações.", "OK");
            }
        }
    }
}