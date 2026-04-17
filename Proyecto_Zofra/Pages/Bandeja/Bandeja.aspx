<%@ Page Title="Bandeja Principal" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Bandeja.aspx.cs" Inherits="Proyecto_Zofra.Pages.Bandeja.Bandeja" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphPrincipal" runat="server">
    <h2 class="page-title">Mi Bandeja de Trabajo</h2>

    <div class="card">
        <p style="color:#666; margin-bottom: 20px;">Documentos que requieren tu atención o seguimiento según tu rol operativo.</p>

        <asp:GridView ID="grdDocumentos" runat="server" AutoGenerateColumns="False" 
            Width="100%" CssClass="table-modern" GridLines="None" 
            EmptyDataText="Actualmente no tienes documentos pendientes en tu bandeja."
            OnRowCommand="grdDocumentos_RowCommand">
            <Columns>
                <asp:BoundField DataField="CodigoDocumento" HeaderText="Cód. Documento">
                    <HeaderStyle Width="15%" />
                </asp:BoundField>

                <asp:BoundField DataField="Asunto" HeaderText="Asunto">
                    <ItemStyle Font-Bold="true" ForeColor="#0b3d91" />
                    <HeaderStyle Width="35%" />
                </asp:BoundField>

                <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo" />

                <asp:TemplateField HeaderText="Estado Actual">
                    <ItemTemplate>
                        <span class="badge" style="background-color: #3498db;"><%# Eval("Estado") %></span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="FechaRegistro" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                <asp:TemplateField HeaderText="Acción">
                    <ItemTemplate>
                        <asp:Button ID="cmdVer" runat="server" Text='<%# TextoBotonAccion %>' 
                                    CommandName="VerDetalle" 
                                    CommandArgument='<%# Eval("IdDocumento") %>' 
                                    CssClass="btn" 
                                    Style="padding:6px 12px; font-size:12px; background-color:#2c3e50; border-radius: 4px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);" />
                    </ItemTemplate>
                    <HeaderStyle Width="10%" />
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
