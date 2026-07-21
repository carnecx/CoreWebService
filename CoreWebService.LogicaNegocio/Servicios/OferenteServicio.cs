using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    // servicio encargado de manejar la logica de los oferentes
    public class OferenteServicio
    {
        // usuario temporal utilizado mientras el servicio no reciba el usuario autenticado
        private const int IdUsuarioSistema = 1;

        // repositorio utilizado para consultar y guardar oferentes
        private readonly OferenteRepositorio repositorio;

        // servicio utilizado para registrar acciones en la bitacora
        private readonly BitacoraServicio bitacoraServicio;

        // ruta donde se guardan los archivos de curriculum
        private readonly string rutaFisicaCurriculums;

        // extensiones permitidas para el curriculum
        private static readonly string[] ExtensionesPermitidas =
        {
            ".pdf",
            ".doc",
            ".docx"
        };

        // tamano maximo permitido para el curriculum
        private const long TamanoMaximoBytes =
            5 * 1024 * 1024;

        // constructor del servicio
        public OferenteServicio(
            string cadenaConexion,
            string rutaFisicaCurriculums)
        {
            // crea el repositorio de oferentes
            repositorio =
                new OferenteRepositorio(cadenaConexion);

            // crea el servicio de bitacora
            bitacoraServicio =
                new BitacoraServicio(cadenaConexion);

            // guarda la ruta fisica de los curriculums
            this.rutaFisicaCurriculums =
                rutaFisicaCurriculums;
        }

        // obtiene los oferentes elegibles para un puesto
        public List<OferenteElegible> ObtenerElegiblesPorPuesto(
            string codigoPuesto)
        {
            try
            {
                // consulta los oferentes elegibles
                List<OferenteElegible> oferentes =
                    repositorio.ObtenerElegiblesPorPuesto(
                        codigoPuesto
                    );

                // registra la consulta segun el formato solicitado
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "El usuario consulta oferentes elegibles por puesto."
                );

                // devuelve los oferentes encontrados
                return oferentes;
            }
            catch (Exception ex)
            {
                // crea el json con la informacion del error
                string jsonError =
                    CrearJsonError(
                        "OferenteServicio",
                        "ObtenerElegiblesPorPuesto",
                        ex,
                        "\"codigoPuesto\":\""
                        + EscaparJson(codigoPuesto)
                        + "\""
                    );

                // registra el error tecnico
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico al consultar oferentes elegibles. "
                    + jsonError
                );

                // vuelve a lanzar el error para que el servicio lo controle
                throw;
            }
        }

        // obtiene el detalle de un oferente
        public OferenteDetalle ObtenerDetalle(
            string identificacion)
        {
            try
            {
                // consulta el detalle del oferente
                OferenteDetalle oferente =
                    repositorio.ObtenerDetallePorIdentificacion(
                        identificacion
                    );

                // registra la consulta segun el formato solicitado
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "El usuario consulta detalle del oferente."
                );

                // devuelve el detalle encontrado
                return oferente;
            }
            catch (Exception ex)
            {
                // crea el json con la informacion del error
                string jsonError =
                    CrearJsonError(
                        "OferenteServicio",
                        "ObtenerDetalle",
                        ex,
                        "\"identificacion\":\""
                        + EscaparJson(identificacion)
                        + "\""
                    );

                // registra el error tecnico
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico al consultar el detalle del oferente. "
                    + jsonError
                );

                // vuelve a lanzar el error para que el servicio lo controle
                throw;
            }
        }

        // registra o actualiza un oferente
        public OferenteRegistroResultado RegistrarOferente(
            OferenteRegistro datos)
        {
            // valida que los datos principales tengan contenido
            if (datos == null ||
                string.IsNullOrWhiteSpace(datos.Identificacion))
            {
                // registra la validacion fallida
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - registro de oferente rechazado. "
                    + "{\"motivo\":\"datos incompletos\"}"
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje = "Datos incompletos."
                };
            }

            // elimina espacios innecesarios de la identificacion
            datos.Identificacion =
                datos.Identificacion.Trim();

            // busca si el oferente ya existe antes de guardar
            OferenteDetalle oferenteAnterior = null;

            try
            {
                // obtiene la informacion anterior para registrar actualizaciones
                oferenteAnterior =
                    repositorio.ObtenerDetallePorIdentificacion(
                        datos.Identificacion
                    );
            }
            catch (Exception ex)
            {
                // crea el json con el error de consulta
                string jsonErrorConsulta =
                    CrearJsonError(
                        "OferenteServicio",
                        "RegistrarOferente",
                        ex,
                        "\"identificacion\":\""
                        + EscaparJson(datos.Identificacion)
                        + "\","
                        + "\"proceso\":\"consulta del registro anterior\""
                    );

                // registra el error tecnico
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico al consultar la informacion anterior del oferente. "
                    + jsonErrorConsulta
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje = "Ocurrió un error al consultar la información del oferente."
                };
            }

            // valida que el curriculum haya sido enviado
            if (string.IsNullOrWhiteSpace(datos.CurriculumBase64) ||
                string.IsNullOrWhiteSpace(datos.CurriculumNombreArchivo))
            {
                // crea el json de la validacion
                string jsonValidacion =
                    "{"
                    + "\"identificacion\":\""
                    + EscaparJson(datos.Identificacion)
                    + "\","
                    + "\"motivo\":\"curriculum no adjuntado\""
                    + "}";

                // registra la validacion fallida
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - registro de oferente rechazado. "
                    + jsonValidacion
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje = "Debe adjuntar el curriculum."
                };
            }

            // obtiene la extension del archivo
            string extension =
                Path.GetExtension(
                    datos.CurriculumNombreArchivo
                ).ToLowerInvariant();

            // valida la extension del archivo
            if (Array.IndexOf(
                    ExtensionesPermitidas,
                    extension) < 0)
            {
                // crea el json de la validacion
                string jsonExtension =
                    "{"
                    + "\"identificacion\":\""
                    + EscaparJson(datos.Identificacion)
                    + "\","
                    + "\"nombreArchivo\":\""
                    + EscaparJson(datos.CurriculumNombreArchivo)
                    + "\","
                    + "\"extension\":\""
                    + EscaparJson(extension)
                    + "\","
                    + "\"motivo\":\"extension no permitida\""
                    + "}";

                // registra la validacion fallida
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - registro de oferente rechazado. "
                    + jsonExtension
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje =
                        "El curriculum debe ser un archivo PDF o Word (.pdf, .doc, .docx)."
                };
            }

            // variable utilizada para guardar el archivo convertido
            byte[] contenidoCurriculum;

            try
            {
                // convierte el contenido base64 en bytes
                contenidoCurriculum =
                    Convert.FromBase64String(
                        datos.CurriculumBase64
                    );
            }
            catch (FormatException ex)
            {
                // crea el json con la informacion del error
                string jsonError =
                    CrearJsonError(
                        "OferenteServicio",
                        "RegistrarOferente",
                        ex,
                        "\"identificacion\":\""
                        + EscaparJson(datos.Identificacion)
                        + "\","
                        + "\"proceso\":\"conversion del curriculum\""
                    );

                // registra el error tecnico
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico al convertir el curriculum. "
                    + jsonError
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje =
                        "El archivo del curriculum no es válido."
                };
            }

            // valida el tamano maximo del archivo
            if (contenidoCurriculum.Length >
                TamanoMaximoBytes)
            {
                // crea el json de la validacion
                string jsonTamano =
                    "{"
                    + "\"identificacion\":\""
                    + EscaparJson(datos.Identificacion)
                    + "\","
                    + "\"nombreArchivo\":\""
                    + EscaparJson(datos.CurriculumNombreArchivo)
                    + "\","
                    + "\"tamanoBytes\":"
                    + contenidoCurriculum.Length
                    + ","
                    + "\"tamanoMaximoBytes\":"
                    + TamanoMaximoBytes
                    + ","
                    + "\"motivo\":\"archivo demasiado grande\""
                    + "}";

                // registra la validacion fallida
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - registro de oferente rechazado. "
                    + jsonTamano
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje =
                        "El archivo del curriculum no debe superar 5 MB."
                };
            }

            try
            {
                // crea la carpeta si no existe
                if (!Directory.Exists(
                        rutaFisicaCurriculums))
                {
                    Directory.CreateDirectory(
                        rutaFisicaCurriculums
                    );
                }
            }
            catch (Exception ex)
            {
                // crea el json con el error de carpeta
                string jsonError =
                    CrearJsonError(
                        "OferenteServicio",
                        "RegistrarOferente",
                        ex,
                        "\"identificacion\":\""
                        + EscaparJson(datos.Identificacion)
                        + "\","
                        + "\"proceso\":\"creacion de carpeta de curriculums\""
                    );

                // registra el error tecnico
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico al preparar la carpeta de curriculums. "
                    + jsonError
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje =
                        "No fue posible preparar la carpeta del curriculum."
                };
            }

            // crea un nombre seguro para el archivo
            string identificacionSegura =
                Regex.Replace(
                    datos.Identificacion,
                    "[^A-Za-z0-9]",
                    string.Empty
                );

            // crea el nombre final del curriculum
            string nombreArchivo =
                "cv_"
                + identificacionSegura
                + "_"
                + DateTime.Now.Ticks
                + extension;

            // crea la ruta completa del archivo
            string rutaFisicaCompleta =
                Path.Combine(
                    rutaFisicaCurriculums,
                    nombreArchivo
                );

            try
            {
                // guarda el curriculum en la carpeta
                File.WriteAllBytes(
                    rutaFisicaCompleta,
                    contenidoCurriculum
                );
            }
            catch (Exception ex)
            {
                // crea el json con la informacion del error
                string jsonError =
                    CrearJsonError(
                        "OferenteServicio",
                        "RegistrarOferente",
                        ex,
                        "\"identificacion\":\""
                        + EscaparJson(datos.Identificacion)
                        + "\","
                        + "\"nombreArchivo\":\""
                        + EscaparJson(nombreArchivo)
                        + "\","
                        + "\"proceso\":\"guardar curriculum\""
                    );

                // registra el error tecnico
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico al guardar el archivo del curriculum. "
                    + jsonError
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje =
                        "No fue posible guardar el archivo del curriculum."
                };
            }

            // guarda la ruta relativa del archivo
            datos.RutaCurriculum =
                "uploads/curriculums/"
                + nombreArchivo;

            // variable utilizada para guardar el id del oferente
            int idOferente;

            try
            {
                // guarda el oferente y sus relaciones
                idOferente =
                    repositorio.GuardarOferenteYRelaciones(
                        datos
                    );
            }
            catch (Exception ex)
            {
                // intenta eliminar el archivo si fallo la base de datos
                try
                {
                    if (File.Exists(rutaFisicaCompleta))
                    {
                        File.Delete(rutaFisicaCompleta);
                    }
                }
                catch (Exception exEliminarArchivo)
                {
                    // crea el json del error al eliminar el archivo
                    string jsonErrorArchivo =
                        CrearJsonError(
                            "OferenteServicio",
                            "RegistrarOferente",
                            exEliminarArchivo,
                            "\"identificacion\":\""
                            + EscaparJson(datos.Identificacion)
                            + "\","
                            + "\"proceso\":\"eliminar curriculum despues de un error\""
                        );

                    // registra el error tecnico
                    bitacoraServicio.Registrar(
                        IdUsuarioSistema,
                        "CORE - error tecnico al eliminar el curriculum. "
                        + jsonErrorArchivo
                    );
                }

                // crea el json del error de base de datos
                string jsonError =
                    CrearJsonError(
                        "OferenteServicio",
                        "RegistrarOferente",
                        ex,
                        "\"identificacion\":\""
                        + EscaparJson(datos.Identificacion)
                        + "\","
                        + "\"proceso\":\"guardar oferente y relaciones\""
                    );

                // registra el error tecnico
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico al guardar la informacion del oferente. "
                    + jsonError
                );

                return new OferenteRegistroResultado
                {
                    Exito = false,
                    Mensaje =
                        "Ocurrió un error al guardar la información."
                };
            }

            // crea el json con la informacion actual
            string jsonActual =
                CrearJsonOferenteActual(
                    idOferente,
                    datos
                );

            // valida si se creo un registro nuevo
            if (oferenteAnterior == null)
            {
                // registra el nuevo oferente con su json
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - registro de nuevo oferente. "
                    + jsonActual
                );
            }
            else
            {
                // crea el json con la informacion anterior
                string jsonAnterior =
                    CrearJsonOferenteAnterior(
                        oferenteAnterior
                    );

                // registra la actualizacion con ambos json
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - actualización de oferente. "
                    + "Anterior: "
                    + jsonAnterior
                    + " Actual: "
                    + jsonActual
                );
            }

            // registra la inscripcion al concurso cuando se envio un codigo
            if (!string.IsNullOrWhiteSpace(
                    datos.CodigoConcurso))
            {
                // crea el json de la inscripcion
                string jsonConcurso =
                    "{"
                    + "\"idOferente\":"
                    + idOferente
                    + ","
                    + "\"identificacion\":\""
                    + EscaparJson(datos.Identificacion)
                    + "\","
                    + "\"codigoConcurso\":\""
                    + EscaparJson(datos.CodigoConcurso)
                    + "\""
                    + "}";

                // registra la inscripcion
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - inscripción de oferente en concurso. "
                    + jsonConcurso
                );
            }

            // devuelve el resultado exitoso
            return new OferenteRegistroResultado
            {
                Exito = true,
                Mensaje =
                    "El oferente ha sido registrado correctamente.",
                IdOferente = idOferente
            };
        }

        // crea el json de un oferente antes de actualizarlo
        private string CrearJsonOferenteAnterior(
            OferenteDetalle oferente)
        {
            // evita errores si no existe el oferente
            if (oferente == null)
            {
                return "null";
            }

            // construye el json manualmente
            StringBuilder json =
                new StringBuilder();

            json.Append("{");
            json.Append("\"idOferente\":");
            json.Append(oferente.IdOferente);
            json.Append(",");
            json.Append("\"identificacion\":\"");
            json.Append(
                EscaparJson(
                    oferente.Identificacion
                )
            );
            json.Append("\",");
            json.Append("\"tipoIdentificacion\":\"");
            json.Append(
                EscaparJson(
                    oferente.TipoIdentificacion
                )
            );
            json.Append("\",");
            json.Append("\"nombreCompleto\":\"");
            json.Append(
                EscaparJson(
                    oferente.NombreCompleto
                )
            );
            json.Append("\",");
            json.Append("\"fechaNacimiento\":\"");
            json.Append(
                EscaparJson(
                    oferente.FechaNacimiento
                )
            );
            json.Append("\",");
            json.Append("\"correos\":");
            json.Append(
                CrearJsonLista(
                    oferente.Correos
                )
            );
            json.Append(",");
            json.Append("\"telefonos\":");
            json.Append(
                CrearJsonLista(
                    oferente.Telefonos
                )
            );
            json.Append("}");

            return json.ToString();
        }

        // crea el json de los datos actuales del oferente
        private string CrearJsonOferenteActual(
            int idOferente,
            OferenteRegistro datos)
        {
            // construye el json sin guardar el curriculum en base64
            StringBuilder json =
                new StringBuilder();

            json.Append("{");
            json.Append("\"idOferente\":");
            json.Append(idOferente);
            json.Append(",");
            json.Append("\"identificacion\":\"");
            json.Append(
                EscaparJson(
                    datos.Identificacion
                )
            );
            json.Append("\",");
            json.Append("\"tipoIdentificacion\":\"");
            json.Append(
                EscaparJson(
                    datos.TipoIdentificacion
                )
            );
            json.Append("\",");
            json.Append("\"nombreCompleto\":\"");
            json.Append(
                EscaparJson(
                    datos.NombreCompleto
                )
            );
            json.Append("\",");
            json.Append("\"fechaNacimiento\":\"");
            json.Append(
                EscaparJson(
                    Convert.ToString(
                        datos.FechaNacimiento
                    )
                )
            );
            json.Append("\",");
            json.Append("\"rutaCurriculum\":\"");
            json.Append(
                EscaparJson(
                    datos.RutaCurriculum
                )
            );
            json.Append("\",");
            json.Append("\"correos\":");
            json.Append(
                CrearJsonLista(
                    datos.Correos
                )
            );
            json.Append(",");
            json.Append("\"telefonos\":");
            json.Append(
                CrearJsonLista(
                    datos.Telefonos
                )
            );
            json.Append(",");
            json.Append("\"codigoConcurso\":\"");
            json.Append(
                EscaparJson(
                    datos.CodigoConcurso
                )
            );
            json.Append("\"");
            json.Append("}");

            return json.ToString();
        }

        // convierte una lista de textos en un arreglo json
        private string CrearJsonLista(
            IEnumerable<string> valores)
        {
            // devuelve un arreglo vacio si la lista es nula
            if (valores == null)
            {
                return "[]";
            }

            // crea el arreglo json
            StringBuilder json =
                new StringBuilder();

            json.Append("[");

            bool primerValor = true;

            foreach (string valor in valores)
            {
                // agrega una coma despues del primer valor
                if (!primerValor)
                {
                    json.Append(",");
                }

                json.Append("\"");
                json.Append(
                    EscaparJson(valor)
                );
                json.Append("\"");

                primerValor = false;
            }

            json.Append("]");

            return json.ToString();
        }

        // crea el json utilizado para registrar errores tecnicos
        private string CrearJsonError(
            string modulo,
            string metodo,
            Exception excepcion,
            string datosAdicionales)
        {
            // crea la informacion basica del error
            StringBuilder json =
                new StringBuilder();

            json.Append("{");
            json.Append("\"modulo\":\"");
            json.Append(
                EscaparJson(modulo)
            );
            json.Append("\",");
            json.Append("\"metodo\":\"");
            json.Append(
                EscaparJson(metodo)
            );
            json.Append("\",");
            json.Append("\"tipoError\":\"");
            json.Append(
                EscaparJson(
                    excepcion == null
                        ? string.Empty
                        : excepcion.GetType().Name
                )
            );
            json.Append("\",");
            json.Append("\"mensaje\":\"");
            json.Append(
                EscaparJson(
                    excepcion == null
                        ? string.Empty
                        : excepcion.Message
                )
            );
            json.Append("\"");

            // agrega datos adicionales cuando existen
            if (!string.IsNullOrWhiteSpace(
                    datosAdicionales))
            {
                json.Append(",");
                json.Append(datosAdicionales);
            }

            json.Append("}");

            return json.ToString();
        }

        // escapa caracteres especiales para crear un json valido
        private string EscaparJson(
            string valor)
        {
            // devuelve una cadena vacia si el valor es nulo
            if (valor == null)
            {
                return string.Empty;
            }

            // reemplaza los caracteres especiales
            return valor
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
        }
    }
}