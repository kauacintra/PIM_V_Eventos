namespace PIM_V_Eventos.Models
{
    public class Evento
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Descricao { get; set; }

        // Aqui guardamos a data e a hora em que o evento vai acontecer
        public string DataHora { get; set; }

        // Esta propriedade diz-nos se o evento tem ou não suporte para Libras
        public bool PossuiAcessibilidadeLibras { get; set; }
    }
}