using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Proyecto_Zofra.App_Code.BLL;
using Proyecto_Zofra.App_Code.DAL;
using Proyecto_Zofra.App_Code.Entities;

namespace Proyecto_Zofra.Pages.Auth
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Limpiamos siempre al llegar al login (seguridad de sesión)
                try { new SesionBLL().CerrarSesion(); } catch {}
            }
        }

        protected void cmdIngresar_Click(object sender, EventArgs e)
        {
            string usuarioSas = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuarioSas) || string.IsNullOrWhiteSpace(contrasena))
            {
                lblMensajeError.Text = "Debe ingresar sus credenciales para iniciar sesión.";
                lblMensajeError.Visible = true;
                return;
            }

            // Validar clave de prueba
            if (contrasena != "123")
            {
                lblMensajeError.Text = "Contraseña incorrecta. (Use la clave '123' para pruebas).";
                lblMensajeError.Visible = true;
                return;
            }

            // SIMULACIÓN TÉCNICA: Calculamos el rol según lo que escriba (Admin para admins, etc)
            string rolIdTemp = "FIRMADOR"; 
            if (usuarioSas.ToLower().Contains("admin")) rolIdTemp = "ADMIN";
            else if (usuarioSas.ToLower().Contains("reg")) rolIdTemp = "REGISTRADOR";
            else if (usuarioSas.ToLower().Contains("rev")) rolIdTemp = "REVISOR";

            SesionBLL sBll = new SesionBLL();
            sBll.IniciarSesion(usuarioSas, rolIdTemp);

            Response.Redirect("~/Pages/Bandeja/Bandeja.aspx", true);
        }
    }
}
