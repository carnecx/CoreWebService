using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Hosting;
using CoreWebService.LogicaNegocio.Servicios;
using CoreWebService.Modelos;

namespace CoreWebService.Servicio
{
    // servicio wcf encargado de las operaciones de oferentes
    public class ServicioOferentes : IServicioOferentes
    {
        // servicio que contiene la logica de negocio
        private readonly OferenteServicio oferenteServicio;

        // constructor del servicio
        public ServicioOferentes()
        {
            // obtiene la cadena de conexion
            var cadenaConexion =
                ConfigurationManager
                    .ConnectionStrings["CoreWebServiceDb"]
                    .ConnectionString;

            // obtiene la ruta configurada para los curriculums
            var rutaVirtualCurriculums =
                ConfigurationManager.AppSettings["RutaCurriculums"]
                ?? "~/uploads/curriculums/";

            // convierte la ruta virtual en una ruta fisica
            var rutaFisicaCurriculums =
                HostingEnvironment.MapPath(rutaVirtualCurriculums);

            // crea el servicio de oferentes
            oferenteServicio =
                new OferenteServicio(
                    cadenaConexion,
                    rutaFisicaCurriculums
                );
        }

        // obtiene los oferentes elegibles para un puesto
        public List<OferenteElegible> ObtenerElegiblesPorPuesto(
            string codigoPuesto)
        {
            try
            {
                return oferenteServicio.ObtenerElegiblesPorPuesto(
                    codigoPuesto
                );
            }
            catch
            {
                throw;
            }
        }

        // obtiene el detalle de un oferente
        public OferenteDetalle ObtenerDetalle(
            string identificacion)
        {
            try
            {
                return oferenteServicio.ObtenerDetalle(
                    identificacion
                );
            }
            catch
            {
                throw;
            }
        }

        // registra un nuevo oferente
        public OferenteRegistroResultado RegistrarOferente(
            OferenteRegistro datos)
        {
            try
            {
                return oferenteServicio.RegistrarOferente(
                    datos
                );
            }
            catch (Exception ex)
            {
                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje = "Error interno del servicio: " + ex.Message
                };
            }
        }
    }
}