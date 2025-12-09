<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PRESENTACION.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Sistema de Gestión de Ventas</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        body {
            font-family: 'Segoe UI', Arial, sans-serif;
            background: #f5f7fa;
            min-height: 100vh;
            padding: 20px;
        }
        .header {
            background: #2c3e50;
            color: white;
            padding: 30px;
            text-align: center;
            border-radius: 8px;
            margin-bottom: 30px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .header h1 {
            font-size: 2.2em;
            font-weight: 300;
            letter-spacing: 1px;
            margin-bottom: 8px;
        }
        .header p {
            font-size: 1em;
            opacity: 0.9;
            font-weight: 300;
        }
        .container {
            max-width: 1200px;
            margin: 0 auto;
        }
        .module-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 25px;
            margin-top: 30px;
        }
        .module-card {
            background: white;
            border-radius: 8px;
            padding: 35px 25px;
            text-decoration: none;
            color: #2c3e50;
            transition: all 0.3s ease;
            border: 1px solid #e0e6ed;
            box-shadow: 0 2px 4px rgba(0,0,0,0.05);
            display: flex;
            flex-direction: column;
            align-items: center;
        }
        .module-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 20px rgba(0,0,0,0.12);
            border-color: #3498db;
        }
        .module-icon {
            width: 70px;
            height: 70px;
            background: #ecf0f1;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 2em;
            margin-bottom: 20px;
            transition: all 0.3s ease;
        }
        .module-card:hover .module-icon {
            background: #3498db;
            color: white;
        }
        .module-card.categoria .module-icon { background: #e8f5e9; color: #4caf50; }
        .module-card.categoria:hover .module-icon { background: #4caf50; color: white; }
        
        .module-card.producto .module-icon { background: #e3f2fd; color: #2196f3; }
        .module-card.producto:hover .module-icon { background: #2196f3; color: white; }
        
        .module-card.cliente .module-icon { background: #fff3e0; color: #ff9800; }
        .module-card.cliente:hover .module-icon { background: #ff9800; color: white; }
        
        .module-card.venta .module-icon { background: #f3e5f5; color: #9c27b0; }
        .module-card.venta:hover .module-icon { background: #9c27b0; color: white; }
        
        .module-title {
            font-size: 1.4em;
            font-weight: 600;
            margin-bottom: 10px;
            color: #2c3e50;
        }
        .module-description {
            font-size: 0.95em;
            color: #7f8c8d;
            text-align: center;
            line-height: 1.5;
        }
        .footer {
            text-align: center;
            margin-top: 50px;
            padding: 20px;
            color: #7f8c8d;
            font-size: 0.9em;
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="header">
            <h1>Sistema de Gestión de Ventas</h1>
            <p>Plataforma integral para la administración empresarial</p>
        </div>

        <div class="module-grid">
            <a href="frmCategoria.aspx" class="module-card categoria">
                <div class="module-icon">📂</div>
                <div class="module-title">Categorías</div>
                <div class="module-description">
                    Administración y clasificación de categorías de productos
                </div>
            </a>

            <a href="frmProducto.aspx" class="module-card producto">
                <div class="module-icon">📦</div>
                <div class="module-title">Productos</div>
                <div class="module-description">
                    Control de inventario y gestión de productos
                </div>
            </a>

            <a href="frmCliente.aspx" class="module-card cliente">
                <div class="module-icon">👤</div>
                <div class="module-title">Clientes</div>
                <div class="module-description">
                    Registro y administración de la base de clientes
                </div>
            </a>

            <a href="frmVenta.aspx" class="module-card venta">
                <div class="module-icon">💼</div>
                <div class="module-title">Ventas</div>
                <div class="module-description">
                    Procesamiento y seguimiento de operaciones de venta
                </div>
            </a>
        </div>

        <div class="footer">
            <p>Sistema de Ventas © 2024 - Todos los derechos reservados</p>
        </div>
    </div>
</body>
</html>