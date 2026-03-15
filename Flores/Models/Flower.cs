namespace Flores.Models
{
    // Criando enums para evitar que ocorra erros de digitação
    public enum HabitoCrescimento { Herbacea, Arbustiva, Arborea, Trepadeira, Epifita }
    public enum CicloVida { Anual, Perene, Bienal }
    public enum IntensidadeAroma { Inodora, Suave, Moderada, Intensa, Relaxante}

    public class Flower
    {
        public string NomeComum { get; set; }
        public string NomeCientifico { get; set; }
        public string Cor { get; set; }
        public string TamanhoFlorCm { get; set; } 
        //public string Aroma { get; set; }
        public double PrecoMedio { get; set; }

        // Usando as enums 
        public HabitoCrescimento Habito { get; set; }
        public CicloVida Ciclo { get; set; }
        public IntensidadeAroma Aroma { get; set; }

        public Flower(string nome, string cientifico, double preco, string cor, IntensidadeAroma aroma, string tamanho)// Executado ao criar o objeto
        {
            NomeComum = nome;
            NomeCientifico = cientifico;
            PrecoMedio = preco;
            Cor = cor;
            Aroma = aroma;
            TamanhoFlorCm = tamanho;
        }


    }


}
