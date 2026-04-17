<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Proyecto_Zofra.Pages.Auth.Login" %>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Acceso al Sistema - Firmador ZOFRATACNA</title>
    <style>
        body { 
            font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; 
            background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%); 
            display: flex; 
            justify-content: center; 
            align-items: center; 
            height: 100vh; 
            margin: 0; 
        }
        .login-box { 
            background: #ffffff; 
            padding: 40px; 
            border-radius: 12px; 
            box-shadow: 0 8px 30px rgba(0,0,0,0.15); 
            width: 100%; 
            max-width: 360px; 
            text-align: center; 
            border-top: 5px solid #0b3d91;
            transition: transform 0.3s ease;
        }
        .login-box:hover { transform: translateY(-3px); }
        .login-box h2 { margin-top: 0; margin-bottom: 25px; color: #1e272e; font-weight: 600; }
        .form-group { text-align: left; margin-bottom: 20px; }
        .form-group label { display: block; margin-bottom: 8px; font-weight: 600; color: #485460; font-size: 14px; }
        .form-control { 
            width: 100%; 
            padding: 12px; 
            border: 1px solid #d2dae2; 
            border-radius: 6px; 
            box-sizing: border-box; 
            font-size: 14px; 
            transition: border-color 0.3s, box-shadow 0.3s;
            color: #2f3542;
            background-color: #f8f9fa;
        }
        .form-control:focus {
            border-color: #0b3d91;
            box-shadow: 0 0 0 3px rgba(11, 61, 145, 0.2);
            outline: none;
            background-color: #ffffff;
        }
        .btn-ingresar { 
            background-color: #0b3d91; 
            color: #ffffff; 
            border: none; 
            padding: 14px; 
            width: 100%; 
            border-radius: 6px; 
            cursor: pointer; 
            font-weight: 600; 
            font-size: 15px; 
            margin-top: 15px;
            transition: background-color 0.3s, box-shadow 0.3s;
        }
        .btn-ingresar:hover { 
            background-color: #082d6b; 
            box-shadow: 0 4px 12px rgba(8, 45, 107, 0.3);
        }
        .alert { color: #e74c3c; font-size: 13px; font-weight: 600; margin-bottom: 20px; display: block; }
    </style>
</head>
<body>
    <form id="frmLogin" runat="server">
        <div class="login-box">
            <img src="../../Content/images/logo_zofra.png" alt="Logo" style="max-height:60px; margin-bottom:15px; display:none;" />
            <h2>Ingresar al Firmador</h2>
            <asp:Label ID="lblMensajeError" runat="server" CssClass="alert" Visible="false"></asp:Label>

            <div class="form-group">
                <label>Nombre de Usuario:</label>
                <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Ej. jperez"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Contraseña:</label>
                <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-control" TextMode="Password" placeholder="******"></asp:TextBox>
            </div>

            <asp:Button ID="cmdIngresar" runat="server" CssClass="btn-ingresar" Text="Acceder al Sistema" OnClick="cmdIngresar_Click" />

            <div style="margin-top: 20px; padding: 15px; background: #f8f9fa; border-radius: 6px; font-size: 13px; color: #555; text-align: left; border: 1px dashed #b2bec3;">
                <strong style="color: #2d3436; display:block; margin-bottom:5px;">Credenciales de Prueba (Clave: 123)</strong>
                ?? User: <b style="color:#0b3d91;">admin</b> (Acceso total)<br/>
                ?? User: <b style="color:#0b3d91;">registrador</b> (Sube documentos)<br/>
                ?? User: <b style="color:#0b3d91;">revisor</b> (Evalúa documentos)<br/>
                ?? User: <b style="color:#0b3d91;">firmador</b> (Firma documentos)
            </div>
        </div>
    </form>
</body>
</html>
