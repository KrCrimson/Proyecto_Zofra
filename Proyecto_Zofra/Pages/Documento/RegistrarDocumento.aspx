<%@ Page Title="Registrar Documento" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="RegistrarDocumento.aspx.cs" Inherits="Proyecto_Zofra.Pages.Documento.RegistrarDocumento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphPrincipal" runat="server">
    <h2 class="page-title">Registrar Nuevo Documento</h2>

    <div class="card" style="max-width: 600px;">
        <p style="color:#666; margin-bottom: 20px;">Complete la información a continuación y seleccione el archivo PDF que desea enviar para la revisión y firma por las gerencias.</p>

        <div class="form-group">
            <label>Asunto / Título del Documento:</label>
            <asp:TextBox ID="txtAsunto" runat="server" CssClass="form-control" placeholder="Ej. Resolución Gerencial N° 123-2024"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Tipo de Documento:</label>
            <asp:DropDownList ID="ddlTipoInterno" runat="server" CssClass="form-control">
                <asp:ListItem Value="RESOLUCION">Resolución</asp:ListItem>
                <asp:ListItem Value="MEMORANDUM">Memorándum</asp:ListItem>
                <asp:ListItem Value="INFORME">Informe</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="form-group">
            <label>Archivo PDF (Requerido):</label>
            <asp:FileUpload ID="fileUploadPDF" runat="server" CssClass="form-control" accept=".pdf" />
        </div>

        <div style="margin-top: 30px; text-align: right;">
            <asp:Button ID="btnRegistrar" runat="server" Text="?? Guardar y Enviar a Revisión" CssClass="btn" />
        </div>
    </div>
</asp:Content>