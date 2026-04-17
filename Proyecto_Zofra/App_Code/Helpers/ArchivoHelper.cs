using System;
using System.IO;
using System.Web;

namespace Proyecto_Zofra.App_Code.Helpers
{
    /// <summary>
    /// Utilidad para manejar el guardado y recuperación de archivos PDF (Uploads/Documentos y Uploads/Firmados).
    /// </summary>
    public static class ArchivoHelper
    {
        public static string GuardarDocumentoFisico(HttpPostedFile archivo, string carpetaDestino, string prefijo)
        {
            if (archivo == null || archivo.ContentLength == 0)
                throw new ArgumentException("No se ha proporcionado un archivo válido.");

            string extension = Path.GetExtension(archivo.FileName).ToLower();
            if (extension != ".pdf")
                throw new InvalidOperationException("Solo se permiten archivos PDF.");

            string nombreArchivo = string.Format("{0}_{1}{2}", prefijo, DateTime.Now.ToString("yyyyMMddHHmmss"), extension);
            string rutaVirtual = Path.Combine(carpetaDestino, nombreArchivo).Replace("\\", "/");
            string rutaFisica = HttpContext.Current.Server.MapPath(rutaVirtual);

            string directorio = Path.GetDirectoryName(rutaFisica);
            if (!Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
            }

            archivo.SaveAs(rutaFisica);
            return rutaVirtual;
        }
    }
}
