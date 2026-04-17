using System;
using Proyecto_Zofra.App_Code.DAL;
using Proyecto_Zofra.App_Code.Entities;

namespace Proyecto_Zofra.App_Code.BLL
{
    /// <summary>
    /// Capa de Lógica de Negocio (Business Logic Layer) para controlar la operativa de un Documento.
    /// Valida información y se comunica únicamente con el DAL.
    /// </summary>
    public class DocumentoBLL
    {
        private DocumentoDAL _dal;

        public DocumentoBLL()
        {
            _dal = new DocumentoDAL();
        }

        /// <summary>
        /// Aplica las reglas de negocio necesarias para registrar un documento.
        /// </summary>
        /// <param name="doc">La entidad documento a persistir.</param>
        /// <returns>El ID del nuevo documento generado en la base de datos, o '0' si hay un fallo de regla.</returns>
        public int RegistrarDocumento(Documento doc)
        {
            // Regla de Negocio: Validar que el objeto no esté nulo y que existan los datos clave
            if (doc == null)
            {
                throw new ArgumentNullException("doc", "El documento no puede ser nulo.");
            }
            if (string.IsNullOrWhiteSpace(doc.Asunto))
            {
                throw new ArgumentException("El asunto es obligatorio.", "Asunto");
            }
            if (string.IsNullOrWhiteSpace(doc.RutaArchivoPDF))
            {
                throw new ArgumentException("Debe adjuntarse siempre un archivo PDF.", "RutaArchivoPDF");
            }

            // Regla de Negocio: Forzar parámetros por defecto de registro base si no han sido establecidos
            if (!doc.IdEstado.HasValue)
            {
                doc.IdEstado = 1; // Suponemos que Estado '1' significa 'En revisión' en tabla EstadoDocumento
            }
            if (doc.Version <= 0)
            {
                doc.Version = 1; // La primera versión natural es 1
            }

            // Cumplidas las validaciones, enviamos a DAL para que lo invoque vía SP.
            return _dal.RegistrarDocumento(doc);
        }
    }
}
