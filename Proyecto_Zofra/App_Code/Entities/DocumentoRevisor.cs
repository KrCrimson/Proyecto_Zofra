using System;

namespace Proyecto_Zofra.App_Code.Entities
{
    /// <summary>
    /// Entidad que representa a un Revisor asignado a un Documento (CU05).
    /// </summary>
    public class DocumentoRevisor
    {
        public int IdDocumentoRevisor { get; set; }
        public int IdDocumento { get; set; }
        public string UsuarioSAS { get; set; }
        public string NombreRevisor { get; set; }
        public string CorreoRevisor { get; set; }
        public int DiasMaxRevision { get; set; }
        public DateTime? FechaLimite { get; set; }
        public bool Completado { get; set; }

        /// <summary>
        /// Resultado de la revisión: Ej. 'Conforme', 'Observado', o null si está pendiente.
        /// </summary>
        public string Resultado { get; set; }

        public DateTime? FechaRevision { get; set; }
        public int Version { get; set; }
    }
}