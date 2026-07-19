using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    public class OferenteServicio
    {
        private readonly OferenteRepositorio repositorio;
        private readonly BitacoraServicio bitacoraServicio;
        private readonly string rutaFisicaCurriculums;

        private static readonly string[] ExtensionesPermitidas = { ".pdf", ".doc", ".docx" };
        private const long TamanoMaximoBytes = 5 * 1024 * 1024; 

        public OferenteServicio(string cadenaConexion, string rutaFisicaCurriculums)
        {
            repositorio = new OferenteRepositorio(cadenaConexion);
            bitacoraServicio = new BitacoraServicio(cadenaConexion);
            this.rutaFisicaCurriculums = rutaFisicaCurriculums;
        }

        public List<OferenteElegible> ObtenerElegiblesPorPuesto(string codigoPuesto)
        {
            return repositorio.ObtenerElegiblesPorPuesto(codigoPuesto);
        }

        public OferenteDetalle ObtenerDetalle(string identificacion)
        {
            return repositorio.ObtenerDetallePorIdentificacion(identificacion);
        }

        public OferenteRegistroResultado RegistrarOferente(OferenteRegistro datos)
        {
            if (datos == null || string.IsNullOrWhiteSpace(datos.Identificacion))
            {
                return new OferenteRegistroResultado { Exito = false, Mensaje = "Datos incompletos." };
            }

            if (string.IsNullOrWhiteSpace(datos.CurriculumBase64) || string.IsNullOrWhiteSpace(datos.CurriculumNombreArchivo))
            {
                return new OferenteRegistroResultado { Exito = false, Mensaje = "Debe adjuntar el curriculum." };
            }

            string extension = Path.GetExtension(datos.CurriculumNombreArchivo).ToLowerInvariant();
            if (Array.IndexOf(ExtensionesPermitidas, extension) < 0)
            {
                return new OferenteRegistroResultado { Exito = false, Mensaje = "El curriculum debe ser un archivo PDF o Word (.pdf, .doc, .docx)." };
            }

            byte[] contenidoCurriculum;
            try
            {
                contenidoCurriculum = Convert.FromBase64String(datos.CurriculumBase64);
            }
            catch (FormatException)
            {
                return new OferenteRegistroResultado { Exito = false, Mensaje = "El archivo del curriculum no es válido." };
            }

            if (contenidoCurriculum.Length > TamanoMaximoBytes)
            {
                return new OferenteRegistroResultado { Exito = false, Mensaje = "El archivo del curriculum no debe superar 5 MB." };
            }

            if (!Directory.Exists(rutaFisicaCurriculums))
            {
                Directory.CreateDirectory(rutaFisicaCurriculums);
            }

            string nombreArchivo = "cv_" + Regex.Replace(datos.Identificacion, "[^A-Za-z0-9]", "")
                + "_" + DateTime.Now.Ticks + extension;
            string rutaFisicaCompleta = Path.Combine(rutaFisicaCurriculums, nombreArchivo);

            try
            {
                File.WriteAllBytes(rutaFisicaCompleta, contenidoCurriculum);
            }
            catch (Exception)
            {
                return new OferenteRegistroResultado { Exito = false, Mensaje = "No fue posible guardar el archivo del curriculum." };
            }

            datos.RutaCurriculum = "uploads/curriculums/" + nombreArchivo;

            int idOferente;
            try
            {
                idOferente = repositorio.GuardarOferenteYRelaciones(datos);
            }
            catch (Exception)
            {
                if (File.Exists(rutaFisicaCompleta))
                {
                    File.Delete(rutaFisicaCompleta);
                }
                return new OferenteRegistroResultado { Exito = false, Mensaje = "Ocurrió un error al guardar la información." };
            }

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