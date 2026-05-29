namespace MauiAppHotel
{
    // Classe Reserva - agrupa Hospede + Suite + datas
    // Demonstra composição de objetos (POO)
    public class Reserva
    {
        public Hospede Hospede { get; set; }
        public Suite Suite { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        // Propriedade somente leitura - calculada automaticamente
        public int Diarias
        {
            get { return (CheckOut - CheckIn).Days; }
        }

        public decimal TotalEstadia
        {
            get { return Suite != null ? Suite.CalcularTotal(Diarias) : 0; }
        }

        public Reserva(Hospede hospede, Suite suite, DateTime checkIn, DateTime checkOut)
        {
            Hospede = hospede;
            Suite = suite;
            CheckIn = checkIn;
            CheckOut = checkOut;
        }
    }
}
