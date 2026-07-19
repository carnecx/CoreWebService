using System.Collections.Generic;
using System.Runtime.Serialization;

namespace CoreWebService.Modelos
{
    [DataContract]
    public class OferenteRegistro
    {
        [DataMember(Order = 1)] public string Identificacion { get; set; }
        [DataMember(Order = 2)] public string TipoIdentificacion { get; set; }
        [DataMember(Order = 3)] public string NombreCompleto { get; set; }
        [DataMember(Order = 4)] public string FechaNacimiento { get; set; }
        [DataMember(Order = 5)] public List<string> Correos { get; set; } = new List<string>();
        [DataMember(Order = 6)] public List<string> Telefonos { get; set; } = new List<string>();
        [DataMember(Order = 7)] public string RutaCurriculum { get; set; }
        [DataMember(Order = 8)] public string CodigoConcurso { get; set; }

        [DataMember(Order = 9)] public string CurriculumBase64 { get; set; }
        [DataMember(Order = 10)] public string CurriculumNombreArchivo { get; set; }
    }

    [DataContract]
    public class OferenteRegistroResultado
    {
        [DataMember(Order = 1)] public bool Exito { get; set; }
        [DataMember(Order = 2)] public string Mensaje { get; set; }
        [DataMember(Order = 3)] public int IdOferente { get; set; }
    }
}