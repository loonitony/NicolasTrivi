<%@ Page Title="" Language="C#" MasterPageFile="~/Patron.Master" AutoEventWireup="true" CodeBehind="IngresarDatos.aspx.cs" Inherits="Promedios.IngresarDatos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
    .auto-style1 {
        width: 50%;
    }
    .auto-style2 {
        text-align: center;
        font-size: x-large;
    }
    .auto-style3 {
        width: 161px;
    }
    .auto-style4 {
        width: 203px;
    }
    .auto-style5 {
        height: 25px;
    }
    .auto-style6 {
        width: 203px;
        height: 25px;
    }
    .auto-style7 {
        width: 161px;
        height: 25px;
    }
    .auto-style8 {
        height: 26px;
    }
    .auto-style9 {
        width: 203px;
        height: 26px;
    }
    .auto-style10 {
        width: 161px;
        height: 26px;
    }
    .auto-style11 {
        height: 33px;
    }
        .auto-style12 {
            height: 29px;
        }
        .auto-style13 {
            width: 203px;
            height: 29px;
        }
        .auto-style14 {
            width: 161px;
            height: 29px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1" align="center">
    <tr>
        <td class="auto-style2" colspan="4"><strong>Ingrese los datos de estudiante</strong></td>
    </tr>
    <tr>
        <td class="auto-style8">
            <br />
            Rut</td>
        <td class="auto-style9">
            <asp:TextBox ID="txtRut" runat="server"></asp:TextBox>
        </td>
        <td class="auto-style10">Nota 1</td>
        <td class="auto-style8">
            <asp:TextBox ID="txtNota1" runat="server"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="auto-style5">Nombre</td>
        <td class="auto-style6">
            <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
        </td>
        <td class="auto-style7">Nota 2</td>
        <td class="auto-style5">
            <asp:TextBox ID="txtNota2" runat="server"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="auto-style12">Apellido</td>
        <td class="auto-style13">
            <asp:TextBox ID="txtApellido" runat="server"></asp:TextBox>
        </td>
        <td class="auto-style14">Nota 3</td>
        <td class="auto-style12">
            <asp:TextBox ID="txtNota3" runat="server"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td>&nbsp;</td>
        <td colspan="2" rowspan="2">
            <asp:Label ID="lblMensaje" runat="server"></asp:Label>
        </td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style11">
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
        </td>
        <td class="auto-style11">
            <asp:Button ID="btnBorrar" runat="server" Text="Borrar" OnClick="btnBorrar_Click" />
        </td>
    </tr>
    <tr>
        <td>&nbsp;</td>
        <td class="auto-style4">&nbsp;</td>
        <td class="auto-style3">&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
</table>
</asp:Content>
