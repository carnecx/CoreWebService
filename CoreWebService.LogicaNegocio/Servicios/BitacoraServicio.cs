using System;
using CoreWebService.AccesoDatos.Repositorios;

namespace CoreWebService.LogicaNegocio.Servicios
{
    // servicio encargado de manejar el registro de acciones
    public class BitacoraServicio
    {
        // repositorio utilizado para guardar los registros
        private readonly BitacoraRepositorio _bitacoraRepositorio;

        // recibe la cadena de conexion
        public BitacoraServicio(string cadenaConexion)
        {
            // crea una instancia del repositorio de bitacora
            _bitacoraRepositorio =
                new BitacoraRepositorio(cadenaConexion);
        }

        // registra una accion sin afectar el proceso principal
        public bool Registrar(
            int idUsuario,
            string descripcion)
        {
            // valida que el identificador sea correcto
            if (idUsuario <= 0)
            {
                return false;
            }

            // valida que la descripcion tenga contenido
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                return false;
            }

            try
            {
                // elimina espacios innecesarios
                descripcion = descripcion.Trim();

                // guarda el registro en la base de datos
                _bitacoraRepositorio.Registrar(
                    idUsuario,
                    descripcion
                );

                // indica que el registro fue exitoso
                return true;
            }
            catch (Exception)
            {
                // evita que un error en la bitacora detenga el proceso principal
                return false;
            }
        }
    }
}