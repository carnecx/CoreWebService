// importa las clases necesarias para trabajar con contratos de datos
using System.Runtime.Serialization;

// importa las clases para crear servicios wcf
using System.ServiceModel;

// importa las clases para trabajar con servicios web
using System.ServiceModel.Web;

namespace CoreWebService.Servicio
{
    // define el contrato del servicio de autenticacion
    [ServiceContract]
    public interface IServicioAutenticacion
    {
        // indica que este metodo estara disponible para los clientes
        [OperationContract]

        // configura el metodo para recibir y devolver datos en formato json
        [WebInvoke(
            Method = "POST",
            UriTemplate = "/Autenticar",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare)]

        // metodo que recibe la solicitud y devuelve la respuesta de autenticacion
        RespuestaAutenticacion Autenticar(
            SolicitudAutenticacion solicitud);
    }

    // representa los datos que el cliente envia al servicio
    [DataContract]
    public class SolicitudAutenticacion
    {
        // nombre de usuario ingresado
        [DataMember]
        public string Usuario { get; set; }

        // contrasena ingresada
        [DataMember]
        public string Contrasena { get; set; }
    }

    // representa la respuesta que devuelve el servicio
    [DataContract]
    public class RespuestaAutenticacion
    {
        // indica si la autenticacion fue exitosa o no
        [DataMember]
        public bool Exito { get; set; }

        // mensaje que se mostrara al usuario
        [DataMember]
        public string Mensaje { get; set; }

        // identificador del usuario autenticado
        [DataMember]
        public int IdUsuario { get; set; }

        // nombre completo del usuario autenticado
        [DataMember]
        public string NombreCompleto { get; set; }

        // rol asignado al usuario autenticado
        [DataMember]
        public string Rol { get; set; }
    }
}