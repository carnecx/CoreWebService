using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreWebService.Modelos
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        public string UsuarioLogin { get; set; }

        public string NombreCompleto { get; set; }

        public string Contrasena { get; set; }

        public string Rol { get; set; }

        public bool Activo { get; set; }

        public int Intentos { get; set; }
    }
}
