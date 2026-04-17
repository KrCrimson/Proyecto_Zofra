using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Proyecto_Zofra.App_Code.DAL
{
    /// <summary>
    /// Clase centralizada para manejar la conexión a la base de datos de ZOFRATACNA.
    /// </summary>
    public abstract class ConexionDB
    {
        private readonly string _cadenaConexion;

        protected ConexionDB()
        {
            // Se asume que en el Web.config existirá una cadena de conexión llamada "cnFirmador"
            _cadenaConexion = ConfigurationManager.ConnectionStrings["cnFirmador"].ConnectionString;
        }

        /// <summary>
        /// Obtiene una nueva instancia de SqlConnection usando la cadena de conexión configurada.
        /// </summary>
        /// <returns>Objeto SqlConnection listo para abrirse.</returns>
        protected SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}
