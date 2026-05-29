namespace MauiAppHotel
{
    public partial class ConfirmacaoPage : ContentPage
    {
        public ConfirmacaoPage(Reserva reserva)
        {
            InitializeComponent();

            // BindingContext recebe o objeto Reserva completo
            BindingContext = reserva;

            // Preenche os dados acessando as propriedades dos objetos (POO)
            lbl_nome.Text = reserva.Hospede.Nome;

            string pessoas = $"{reserva.Hospede.Adultos} adulto(s)";
            if (reserva.Hospede.Criancas > 0)
                pessoas += $" e {reserva.Hospede.Criancas} criança(s)";
            lbl_pessoas.Text = pessoas;

            lbl_suite.Text = reserva.Suite.Nome;
            lbl_descricao.Text = reserva.Suite.Descricao;

            lbl_checkin.Text = reserva.CheckIn.ToString("dd/MM/yyyy");
            lbl_checkout.Text = reserva.CheckOut.ToString("dd/MM/yyyy");
            lbl_diarias.Text = reserva.Diarias == 1 ? "1 diária" : $"{reserva.Diarias} diárias";

            // Usa o método da classe Suite para calcular o total (POO - método de objeto)
            lbl_total.Text = $"R$ {reserva.TotalEstadia:F2}";
        }

        private void Button_Voltar_Clicked(object sender, EventArgs e)
        {
            Navigation.PopToRootAsync();
        }
    }
}
