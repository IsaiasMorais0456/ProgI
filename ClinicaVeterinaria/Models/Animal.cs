using System.Globalization;

namespace ClinicaVeterinaria.Models
{
    public class Animals
    {
        public int _idAnimal { get; set; }
        public string? _nameAnimal  { get; set; }
        public string _especieAnimal  { get; set; }
        public string _racaAnimal { get; set; }
        public string _statusAnimal { get; set; }
        public double _pesoAnimal { get; set; }
        public string _sexAnimal { get; set; }
        public string _obserAnimal { get; set; }
    }
}
