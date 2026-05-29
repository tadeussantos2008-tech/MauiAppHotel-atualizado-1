namespace MauiAppHotel
{
    // Classe Hospede - representa o hóspede que faz a reserva
    // Aplica encapsulamento e validação nos setters
    public class Hospede
    {
        private string _nome;
        private int _adultos;
        private int _criancas;

        public string Nome
        {
            get { return _nome; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _nome = value;
                else
                    throw new ArgumentException("Nome do hóspede não pode ser vazio.");
            }
        }

        public int Adultos
        {
            get { return _adultos; }
            set
            {
                if (value >= 1)
                    _adultos = value;
                else
                    throw new ArgumentException("Deve haver pelo menos 1 adulto.");
            }
        }

        public int Criancas
        {
            get { return _criancas; }
            set
            {
                if (value >= 0)
                    _criancas = value;
                else
                    throw new ArgumentException("Número de crianças não pode ser negativo.");
            }
        }

        public Hospede(string nome, int adultos, int criancas)
        {
            Nome = nome;
            Adultos = adultos;
            Criancas = criancas;
        }
    }
}
