using System;
using Proyecto_Zofra.App_Code.BLL;

namespace Proyecto_Zofra.MasterPages
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected global::System.Web.UI.WebControls.Label lblUsuarioMenu;
        protected global::System.Web.UI.WebControls.Label lblRolMenu;
        protected global::System.Web.UI.WebControls.HyperLink lnkRegistro;
        protected global::System.Web.UI.WebControls.HyperLink lnkAdmin;

        protected void Page_Load(object sender, EventArgs e)
        {
            SesionBLL sesion = new SesionBLL();

            // 1. Verificar Autenticación (INT-2)
            if (!sesion.EstaLogueado())
            {
                Response.Redirect("~/Pages/Auth/Login.aspx", true);
                return;
            }

            // 2. Cargar Menú (INT-3)
            if (!IsPostBack)
            {
                string rolActual = sesion.ObtenerRolActual();
                lblUsuarioMenu.Text = sesion.ObtenerLoginActual();
                lblRolMenu.Text = rolActual;

                // 3. Menú Dinámico según roles
                // Si el web.config de sesión dice que es un registrante, le damos permiso a subir DOCs
                if (rolActual == App_Code.Entities.Enums.TipoRol.REGISTRADOR)
                {
                    lnkRegistro.Visible = true;
                }
                if (rolActual == App_Code.Entities.Enums.TipoRol.ADMIN)
                {
                    lnkAdmin.Visible = true;
                }
            }
        }

        protected void cmdSalir_Click(object sender, EventArgs e)
        {
            new SesionBLL().CerrarSesion();
            Response.Redirect("~/Pages/Auth/Login.aspx", true);
        }
    }
}
