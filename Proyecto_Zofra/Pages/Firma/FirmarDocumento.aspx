<%@ Page Title="Firmar Documento" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="FirmarDocumento.aspx.cs" Inherits="Proyecto_Zofra.Pages.Firma.FirmarDocumento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphPrincipal" runat="server">
    <h2 class="page-title">Aplicar Firma Digital</h2>

    <div style="display:flex; gap:20px;">
        <div class="card" style="flex:2;">
            <h3 style="margin-top:0; color:#0b3d91;">Información del Archivo</h3>
            <p><strong>Cód. Documento:</strong> DOC-XXXX</p>
            <p><strong>Asunto:</strong> Resolución o archivo pendiente de firma final...</p>
            <hr style="border:0; border-top:1px solid #eee; margin:15px 0;"/>
            <div style="background:#f5f6fa; padding:40px; text-align:center; border:1px dashed #ccc; border-radius:4px;">
                <span style="font-size:40px;">??</span><br/>
                <a href="#" style="color:#0b3d91; font-weight:bold;">Descargar Borrador en PDF para revisión final</a>
            </div>
        </div>

        <div class="card" style="flex:1; background:#f9f9f9;">
            <h3 style="margin-top:0; color:#27ae60;">Opciones de Firma</h3>

            <div class="form-group">
                <label>Seleccionar Certificado (Token):</label>
                <select class="form-control">
                    <option>Token USB conectado - Juan Pérez [Reniec]</option>
                </select>
            </div>

            <div class="form-group">
                <label>PIN del Certificado:</label>
                <input type="password" class="form-control" placeholder="****" />
            </div>

            <div style="margin-top:30px; text-align:center;">
                <button type="button" class="btn" style="width:100%; background-color:#27ae60;">?? Firmar Digitalmente</button>
            </div>
        </div>
    </div>
</asp:Content>