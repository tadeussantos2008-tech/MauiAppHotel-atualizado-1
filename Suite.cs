namespace MauiAppHotel
{
    // Classe Suite - representa os tipos de acomodação disponíveis no hotel
    // Aplica conceitos de POO: encapsulamento, propriedades com get/set
    public class Suite
    {
        // Atributos privados (encapsulamento)
        private string _nome;
        private string _descricao;
        private decimal _precoPorNoite;
        private int _capacidadeAdultos;
        private int _capacidadeCriancas;

        // Propriedades públicas com get/set
        public string Nome
        {
            get { return _nome; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _nome = value;
                else
                    throw new ArgumentException("Nome da suite não pode ser vazio.");
            }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public decimal PrecoPorNoite
        {
            get { return _precoPorNoite; }
            set
            {
                if (value > 0)
                    _precoPorNoite = value;
                else
                    throw new ArgumentException("Preço deve ser maior que zero.");
            }
        }

        public int CapacidadeAdultos
        {
            get { return _capacidadeAdultos; }
            set
            {
                if (value > 0)
                    _capacidadeAdultos = value;
                else
                    throw new ArgumentException("Capacidade deve ser maior que zero.");
            }
        }

        public int CapacidadeCriancas
        {
            get { return _capacidadeCriancas; }
            set
            {
                if (value >= 0)
                    _capacidadeCriancas = value;
                else
                    throw new ArgumentException("Capacidade de crianças não pode ser negativa.");
            }
        }

        // Construtor da classe
        public Suite(string nome, string descricao, decimal precoPorNoite,
                     int capacidadeAdultos, int capacidadeCriancas)
        {
            Nome = nome;
            Descricao = descricao;
            PrecoPorNoite = precoPorNoite;
            CapacidadeAdultos = capacidadeAdultos;
            CapacidadeCriancas = capacidadeCriancas;
        }

        // Método para calcular o total da estadia
        public decimal CalcularTotal(int diarias)
        {
            return _precoPorNoite * diarias;
        }

        // Override ToString para exibir no Picker
        public override string ToString()
        {
            return $"{_nome} — R$ {_precoPorNoite:F2}/noite";
        }
    }
}
