namespace MauiAppHotel
{
    public partial class MainPage : ContentPage
    {
        // Array de objetos Suite (List) - conceito de POO da Agenda 14
        private List<Suite> _suites;

        public MainPage()
        {
            InitializeComponent();
            CarregarSuites();

            dp_checkin.Date = DateTime.Today;
            dp_checkout.Date = DateTime.Today.AddDays(1);
        }

        // Carrega as suites usando List<Suite> - array de objetos
        private void CarregarSuites()
        {
            _suites = new List<Suite>
            {
                new Suite("Solteiro Standard",  "Quarto individual com cama de solteiro e Wi-Fi.",        180m, 1, 0),
                new Suite("Casal Standard",     "Quarto duplo com cama de casal e varanda.",              250m, 2, 1),
                new Suite("Família",            "Quarto amplo com duas camas e área de lazer.",           380m, 2, 3),
                new Suite("Luxo",               "Suíte com jacuzzi, frigobar e vista panorâmica.",        550m, 2, 1),
                new Suite("Suíte Master",       "Suíte presidencial com sala, cozinha e 2 banheiros.",    900m, 4, 2),
            };

            // Vincula a List ao Picker
            pk_suite.ItemsSource = _suites;
        }

        // Atualiza label de adultos
        private void OnAdultosChanged(object sender, ValueChangedEventArgs e)
        {
            int v = (int)e.NewValue;
            lbl_adultos.Text = v == 1 ? "1 adulto" : $"{v} adultos";
        }

        // Atualiza label de crianças
        private void OnCriancasChanged(object sender, ValueChangedEventArgs e)
        {
            int v = (int)e.NewValue;
            lbl_criancas.Text = v == 0 ? "0 crianças" : v == 1 ? "1 criança" : $"{v} crianças";
        }

        // Mostra descrição e total ao escolher suite ou mudar data
        private void OnSuiteChanged(object sender, EventArgs e)
        {
            AtualizarTotal();
        }

        private void OnDataChanged(object sender, DateChangedEventArgs e)
        {
            AtualizarTotal();
        }

        private void AtualizarTotal()
        {
            if (pk_suite.SelectedIndex == -1) return;

            Suite suiteSelecionada = _suites[pk_suite.SelectedIndex];
            int diarias = (dp_checkout.Date - dp_checkin.Date).Days;

            // Exibe descrição
            lbl_descricao_suite.Text = suiteSelecionada.Descricao;
            lbl_descricao_suite.IsVisible = true;

            if (diarias > 0)
            {
                decimal total = suiteSelecionada.CalcularTotal(diarias);
                lbl_total.Text = $"R$ {total:F2} ({diarias} diária{(diarias > 1 ? "s" : "")})";
                border_total.IsVisible = true;
            }
            else
            {
                border_total.IsVisible = false;
            }
        }

        // Validação e navegação para a tela de confirmação
        private void Button_Avancar_Clicked(object sender, EventArgs e)
        {
            try
            {
                // Validação do nome
                if (string.IsNullOrWhiteSpace(txt_nome.Text))
                {
                    DisplayAlert("Atenção", "Informe o nome do hóspede.", "OK");
                    return;
                }

                // Validação da suite
                if (pk_suite.SelectedIndex == -1)
                {
                    DisplayAlert("Atenção", "Selecione uma acomodação.", "OK");
                    return;
                }

                // Validação das datas
                if (dp_checkout.Date <= dp_checkin.Date)
                {
                    DisplayAlert("Atenção", "A data de check-out deve ser posterior ao check-in.", "OK");
                    return;
                }

                // Cria objetos usando POO
                var hospede = new Hospede(
                    txt_nome.Text,
                    (int)stp_adultos.Value,
                    (int)stp_criancas.Value
                );

                Suite suiteSelecionada = _suites[pk_suite.SelectedIndex];

                // Valida capacidade
                int totalHospedes = hospede.Adultos + hospede.Criancas;
                int capacidadeTotal = suiteSelecionada.CapacidadeAdultos + suiteSelecionada.CapacidadeCriancas;

                if (totalHospedes > capacidadeTotal)
                {
                    DisplayAlert("Atenção",
                        $"A suite '{suiteSelecionada.Nome}' comporta no máximo {capacidadeTotal} pessoa(s).", "OK");
                    return;
                }

                // Cria objeto Reserva (composição de objetos - POO)
                var reserva = new Reserva(hospede, suiteSelecionada, dp_checkin.Date, dp_checkout.Date);

                Navigation.PushAsync(new ConfirmacaoPage(reserva));
            }
            catch (Exception ex)
            {
                DisplayAlert("Ops", ex.Message, "Fechar");
            }
        }

        private void Button_Sobre_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new SobrePage());
        }
    }
}
