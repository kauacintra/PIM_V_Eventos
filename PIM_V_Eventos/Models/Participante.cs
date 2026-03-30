namespace PIM_V_Eventos.Models
{
    public class Participante
    {
        // O Id é como se fosse o CPF ou número de matrícula único no banco de dados
        public int Id { get; set; }

        // Aqui guardamos os textos
        public string Nome { get; set; }
        public string Email { get; set; }

        // O bool é o famoso True ou False do Python. Perfeito para a nossa regra de acessibilidade!
        public bool NecessitaInterpreteLibras { get; set; }
    }
}
