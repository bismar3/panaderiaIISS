<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmReportes.aspx.cs" Inherits="PRESENTACION.frmReportes" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Reportes</title>
    <link href="Styles/site.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="navbar">
        <a href="frmCategoria.aspx">Categorias</a>
        <a href="frmProducto.aspx">Productos</a>
        <a href="frmCliente.aspx">Clientes</a>
        <a href="frmVenta.aspx">Ventas</a>
        <a href="frmReportes.aspx">Reportes</a>
    </div>
    
    <div class="container">
        <h3>REPORTES DE VENTAS</h3>
        
        <form id="form1" runat="server">
            <div>
                <asp:Table runat="server">
                    <asp:TableRow>
                        <asp:TableCell>Fecha Inicio:</asp:TableCell>
                        <asp:TableCell>
                            <asp:TextBox ID="txtFechaInicio" type="date" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>Fecha Fin:</asp:TableCell>
                        <asp:TableCell>
                            <asp:TextBox ID="txtFechaFin" type="date" runat="server"></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>Tipo de Reporte:</asp:TableCell>
                        <asp:TableCell>
                            <asp:DropDownList ID="ddlTipoReporte" runat="server">
                                <asp:ListItem Value="1">Ventas por Período</asp:ListItem>
                                <asp:ListItem Value="2">Resumen de Ventas</asp:ListItem>
                                <asp:ListItem Value="3">Productos Más Vendidos (Top 10)</asp:ListItem>
                            </asp:DropDownList>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <br />
                
                <asp:Button ID="btnGenerar" runat="server" Text="Generar Reporte" OnClick="btnGenerar_Click"/>&nbsp;
                <asp:Button ID="btnEnviarCorreo" runat="server" Text="Enviar por Correo" OnClick="btnEnviarCorreo_Click"/><br />
                <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                
                <br /><br />
                
                <asp:GridView ID="gvReporte" runat="server" AutoGenerateColumns="true" Width="800px">
                </asp:GridView>
                
                <br />
                
                <asp:Panel ID="pnlResumen" runat="server" Visible="false">
                    <h4>Resumen Estadístico</h4>
                    <asp:Label ID="lblResumen" runat="server"></asp:Label>
                </asp:Panel>
            </div>
        </form>
    </div>
</body>
</html>