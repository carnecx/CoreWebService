using System;

namespace CoreWebService.Modelos
{
    // modelo que representa un registro guardado en la tabla bitacora
    public class Bitacora
    {
        // identificador unico del registro
        public int IdBitacora { get; set; }

        // fecha y hora en que ocurrio la accion
        public DateTime Fecha { get; set; }

        // identificador del usuario que realizo la accion
        public int IdUsuario { get; set; }

        // descripcion de la accion realizada
        public string Descripcion { get; set; }
    }
}