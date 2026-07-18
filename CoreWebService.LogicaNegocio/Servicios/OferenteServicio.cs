using System.Collections.Generic;
using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    public class OferenteServicio
    {
        private readonly OferenteRepositorio repositorio;
        private readonly BitacoraServicio bitacoraServicio;  // Nuevo campo

        public OferenteServicio(string cadenaConexion)
        {
            repositorio = new OferenteRepositorio(cadenaConexion);
            bitacoraServicio = new BitacoraServicio(cadenaConexion);  // Inicialización
        }

        public List<OferenteElegible> ObtenerElegiblesPorPuesto(string codigoPuesto)
        {
            return repositorio.ObtenerElegiblesPorPuesto(codigoPuesto);
        }

        public OferenteDetalle ObtenerDetalle(string identificacion)
        {
            return repositorio.ObtenerDetallePorIdentificacion(identificacion);
        }

        // Nuevo método para registrar un oferente
        public OferenteRegistroResultado RegistrarOferente(OferenteRegistro datos)
        {
            if (datos == null || string.IsNullOrWhiteSpace(datos.Identificacion))
            {
                return new OferenteRegistroResultado { Exito = false, Mensaje = "Datos incompletos." };
            }

            int idOferente = repositorio.GuardarOferenteYRelaciones(datos);

            bitacoraServicio.Registrar(1, "Registro de oferente (Identificacion=" + datos.Identificacion + ")");

            return new OferenteRegistroResultado
            {
                Exito = true,
                Mensaje = "El oferente ha sido registrado correctamente.",
                IdOferente = idOferente
            };
        }
    }
}