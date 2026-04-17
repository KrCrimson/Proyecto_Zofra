using System;

namespace Proyecto_Zofra.App_Code.Entities
{
    /// <summary>
    /// Entidad que representa a un Firmante asignado a un Documento (CU06).
    /// </summary>
    public class DocumentoFirmante
    {
        public int IdDocumentoFirmante { get; set; }
        public int IdDocumento { get; set; }
        public string UsuarioSAS { get; set; }
        public string NombreFirmante { get; set; }
        public string CorreoFirmante { get; set; }

        /// <summary>
        /// Orden en el cual el documento le será habilitado para su firma.
        /// </summary>
        public int OrdenFirma { get; set; }

        public bool Firmado { get; set; }
        public DateTime? FechaFirma { get; set; }
        public string RutaFirmaParcial { get; set; }

        /// <summary>
        /// Habilitado será True cuando sea el turno del firmante según el OrdenFirma.
        /// </summary>
        public bool Habilitado { get; set; }
    }
}