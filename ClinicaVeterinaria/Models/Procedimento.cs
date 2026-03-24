namespace ClinicaVeterinaria.Models
{
    public class Procedimento
    {
        public int _idProcedimento { get; set; }
        public string _name { get; set; }
        public string _descrição { get; set; }
        public double _valor { get; set; }
        public string _duração { get; set; }
        public int _idVeterinário { get; set; }
        public int _idAnimal { get; set; }
        public int _idAtendimento { get; set; }
    }
}
