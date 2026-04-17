using System;
using System.Net.Mail;

namespace Proyecto_Zofra.App_Code.Helpers
{
    /// <summary>
    /// Utilidad para enviar correos electrónicos basándose en el Web.config (SMTP).
    /// </summary>
    public static class CorreoHelper
    {
        public static bool EnviarCorreo(string destinatario, string asunto, string cuerpoHtml)
        {
            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.To.Add(new MailAddress(destinatario));
                    mail.Subject = asunto;
                    mail.Body = cuerpoHtml;
                    mail.IsBodyHtml = true;

                    // Toma la configuración nativa de <system.net><mailSettings> del Web.config
                    using (SmtpClient smtp = new SmtpClient())
                    {
                        smtp.Send(mail);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                // En un entorno de producción se loguea el error en Application Insights, Event Viewer o BD.
                System.Diagnostics.Debug.WriteLine("Error al enviar correo: " + ex.Message);
                return false;
            }
        }
    }
}
