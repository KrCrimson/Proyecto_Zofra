using System;

namespace Proyecto_Zofra.App_Code.Entities
{
    /// <summary>
    /// Entidad que representa un Documento en el sistema de Firmador ZOFRATACNA.
    /// </summary>
    public class Documento
    {
        public int IdDocumento { get; set; }
        public string Asunto { get; set; }
        public string TipoDocumento { get; set; }
        public string AreaResponsable { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string CodigoDocumento { get; set; }
        public string RutaArchivoPDF { get; set; }
        public int? IdEstado { get; set; }
        public int Version { get; set; }
        public string CreadoPor { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public DateTime? FechaUltimaAccion { get; set; }
        public string Observaciones { get; set; }
    }
}
