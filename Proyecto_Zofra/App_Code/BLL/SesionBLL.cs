using System;
using System.Web;

namespace Proyecto_Zofra.App_Code.BLL
{
    /// <summary>
    /// Lógica de negocio para manejar la sesión del sistema (INT-2).
    /// Envoltorio seguro para no usar Magic Strings y centralizar la autenticación base.
    /// </summary>
    public class SesionBLL
    {
        private const string KEY_USUARIO = "strUsuario";
        private const string KEY_ROL = "strRol";

        /// <summary>
        /// Inicia la sesión almacenando los datos en HttpContext.
        /// </summary>
        public void IniciarSesion(string loginUsuario, string rol)
        {
            if (string.IsNullOrWhiteSpace(loginUsuario) || string.IsNullOrWhiteSpace(rol))
                throw new ArgumentException("El usuario y rol son obligatorios para iniciar sesión.");

            HttpContext.Current.Session[KEY_USUARIO] = loginUsuario.Trim();
            HttpContext.Current.Session[KEY_ROL] = rol.Trim().ToUpper();
        }

        /// <summary>
        /// Destruye la sesión actual.
        /// </summary>
        public void CerrarSesion()
        {
            if (HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session.Clear();
                HttpContext.Current.Session.Abandon();
            }
        }

        public string ObtenerLoginActual()
        {
            return HttpContext.Current.Session[KEY_USUARIO] as string;
        }

        public string ObtenerRolActual()
        {
            return HttpContext.Current.Session[KEY_ROL] as string;
        }

        /// <summary>
        /// Verifica si el usuario activo tiene el rol especificado. 
        /// Útil para las MasterPages y validaciones de carga de página.
        /// </summary>
        public bool ValidarAcceso(string rolRequerido)
        {
            string rolActual = ObtenerRolActual();
            if (string.IsNullOrEmpty(rolActual)) return false;

            return string.Equals(rolActual, rolRequerido, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Verifica si el usuario actual está logueado en el sistema.
        /// </summary>
        public bool EstaLogueado()
        {
            return !string.IsNullOrEmpty(ObtenerLoginActual());
        }
    }
}
