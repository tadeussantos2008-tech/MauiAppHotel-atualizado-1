namespace MauiAppHotel
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ConfirmacaoPage), typeof(ConfirmacaoPage));
            Routing.RegisterRoute(nameof(SobrePage), typeof(SobrePage));
        }
    }
}
