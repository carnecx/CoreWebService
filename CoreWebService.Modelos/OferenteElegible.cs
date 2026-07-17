using System.Runtime.Serialization;

namespace CoreWebService.Modelos
{
    [DataContract]
    public class OferenteElegible
    {
        [DataMember(Order = 1)]
        public int IdOferente { get; set; }

        [DataMember(Order = 2)]
        public string Identificacion { get; set; }

        [DataMember(Order = 3)]
        public string NombreCompleto { get; set; }
    }
}