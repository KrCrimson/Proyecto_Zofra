using System;

namespace Proyecto_Zofra.App_Code.Helpers
{
    /// <summary>
    /// Utilidad que actúa como puente / Bridge para integrarse con FirmaPerú / ReFirma (Java).
    /// </summary>
    public static class FirmaHelper
    {
        /// <summary>
        /// Genera argumentos y validaciones base antes de invocar el motor de firma.
        /// </summary>
        public static string PrepararArgumentosFirma(string rutaDocumento, string motivo)
        {
            // Lógica base: Retorna estructura JSON o argumentos por consola que requiere ReFirma.
            return string.Format("{{\"ruta\":\"{0}\", \"motivo\":\"{1}\"}}", rutaDocumento, motivo);
        }
    }
}