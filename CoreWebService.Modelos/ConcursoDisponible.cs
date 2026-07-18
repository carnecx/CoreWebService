using System.Runtime.Serialization;

namespace CoreWebService.Modelos
{
    [DataContract]
    public class ConcursoDisponible
    {
        [DataMember(Order = 1)] public int IdConcurso { get; set; }
        [DataMember(Order = 2)] public string CodigoConcurso { get; set; }
        [DataMember(Order = 3)] public string NombrePuesto { get; set; }
        [DataMember(Order = 4)] public string Estado { get; set; }
    }
}