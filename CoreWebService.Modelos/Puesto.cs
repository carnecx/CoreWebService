using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
namespace CoreWebService.Modelos
{
    [DataContract]
    public class Puesto
    {
        [DataMember(Order = 1)]
        public int IdPuesto { get; set; }

        [DataMember(Order = 2)]
        public string Codigo { get; set; }

        [DataMember(Order = 3)]
        public string Nombre { get; set; }
    }
}