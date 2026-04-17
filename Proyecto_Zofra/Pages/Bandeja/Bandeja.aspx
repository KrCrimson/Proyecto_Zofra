<%@ Page Title="Bandeja Principal" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Bandeja.aspx.cs" Inherits="Proyecto_Zofra.Pages.Bandeja.Bandeja" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphPrincipal" runat="server">
    <h2>Mi Bandeja de Trabajo</h2>
    <p>Documentos que requieren tu atención o seguimiento según tu rol.</p>
    <hr />

    <asp:GridView ID="grdDocumentos" runat="server" AutoGenerateColumns="False" 
                  Width="100%" CssClass="table" GridLines="Horizontal" CellPadding="10" 
                  EmptyDataText="Actualmente no tienes documentos pendientes en tu bandeja.">
        <HeaderStyle BackColor="#0b3d91" ForeColor="White" />
        <RowStyle BackColor="#f9f9f9" />
        <AlternatingRowStyle BackColor="White" />
        <Columns>
            <asp:BoundField DataField="CodigoDocumento" HeaderText="Cód. Documento">
                <HeaderStyle Width="15%" />
            </asp:BoundField>

            <asp:BoundField DataField="Asunto" HeaderText="Asunto">
                <ItemStyle Font-Bold="true" />
                <HeaderStyle Width="30%" />
            </asp:BoundField>

            <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo" />

            <asp:BoundField DataField="Estado" HeaderText="Estado Actual" />

            <asp:BoundField DataField="FechaRegistro" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />

            <asp:TemplateField HeaderText="Acción">
                <ItemTemplate>
                    <asp:Button ID="cmdVer" runat="server" Text="Gestionar" 
                                CommandName="VerDetalle" 
                                CommandArgument='<%# Eval("IdDocumento") %>' 
                                CssClass="btn-gestionar" 
                                BackColor="#e1b12c" ForeColor="White" BorderStyle="None" Padding="5" Cursor="pointer"/>
                </ItemTemplate>
                <HeaderStyle Width="10%" />
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
