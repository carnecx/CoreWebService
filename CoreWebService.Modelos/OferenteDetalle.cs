using System.Collections.Generic;
using System.Runtime.Serialization;

namespace CoreWebService.Modelos
{
    [DataContract]
    public class OferenteDetalle
    {
        [DataMember(Order = 1)]
        public int IdOferente { get; set; }

        [DataMember(Order = 2)]
        public string Identificacion { get; set; }

        [DataMember(Order = 3)]
        public string TipoIdentificacion { get; set; }

        [DataMember(Order = 4)]
        public string NombreCompleto { get; set; }

        [DataMember(Order = 5)]
        public string FechaNacimiento { get; set; }

        [DataMember(Order = 6)]
        public List<string> Correos { get; set; } = new List<string>();

        [DataMember(Order = 7)]
        public List<string> Telefonos { get; set; } = new List<string>();

        [DataMember(Order = 8)]
        public List<PreparacionAcademicaDto> PreparacionAcademica { get; set; } = new List<PreparacionAcademicaDto>();

        [DataMember(Order = 9)]
        public List<ExperienciaLaboralDto> ExperienciaLaboral { get; set; } = new List<ExperienciaLaboralDto>();
    }

    [DataContract]
    public class PreparacionAcademicaDto
    {
        [DataMember(Order = 1)]
        public string Institucion { get; set; }

        [DataMember(Order = 2)]
        public string Titulo { get; set; }

        [DataMember(Order = 3)]
        public string FechaInicio { get; set; }

        [DataMember(Order = 4)]
        public string FechaFin { get; set; }
    }

    [DataContract]
    public class ExperienciaLaboralDto
    {
        [DataMember(Order = 1)]
        public string Empresa { get; set; }

        [DataMember(Order = 2)]
        public string PuestoDesempenado { get; set; }

        [DataMember(Order = 3)]
        public string FechaInicio { get; set; }

        [DataMember(Order = 4)]
        public string FechaFin { get; set; }
    }
}