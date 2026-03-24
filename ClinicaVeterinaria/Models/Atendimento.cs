namespace ClinicaVeterinaria.Models
{
    public class Atendimento
    {
        public int _idAtendimento { get; set; }
        public int _idAnimal { get; set; }
        public DateTime _dataEntrada { get; set; }
        public DateTime _dataFecha { get; set; }
        public string? _observacao { get; set; }
        public double _pesoAtualAnimal { get; set; }
        public int _idVeterinario { get; set; }
        public int _idClinica { get; set; }

    }
}
