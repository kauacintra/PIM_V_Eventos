namespace PIM_V_Eventos.Models
{
    public class Inscricao
    {
        public int Id { get; set; }

        // Esta é a ponte! Anotamos o Id do Participante e o Id do Evento
        public int ParticipanteId { get; set; }
        public int EventoId { get; set; }

        // Registramos quando a inscrição foi feita
        public string DataInscricao { get; set; }
    }
}