using NEGOCIO;
using DATOS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PRESENTACION
{
    public partial class frmVenta : System.Web.UI.Page
    {
        DataTable dtb;
        DataTable carrito = new DataTable();
        DataTable detalleObj = new DataTable();

        public void CargarDetalle()
        {
            if (Session["pedido"] == null)
            {
                dtb = new DataTable("Carrito");
                dtb.Columns.Add("id_producto", System.Type.GetType("System.String"));
                dtb.Columns.Add("descripcion", System.Type.GetType("System.String"));
                dtb.Columns.Add("precio", System.Type.GetType("System.Double"));
                dtb.Columns.Add("cantidad", System.Type.GetType("System.Int32"));
                dtb.Columns.Add("preciov", System.Type.GetType("System.Double"));

                Session["pedido"] = dtb;
                Session["prueba"] = dtb;
            }
            else
            {
                Session["pedido"] = Session["prueba"];
            }
        }

        private void CargarMetodosPago()
        {
            MetodoPago mp = new MetodoPago();
            ddlMetodoPago.DataSource = mp.Listar();
            ddlMetodoPago.DataTextField = "nombre";
            ddlMetodoPago.DataValueField = "id_metodo_pago";
            ddlMetodoPago.DataBind();
            ddlMetodoPago.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            CargarDetalle();
            txtFechaVenta.Text = DateTime.Now.ToString("yyyy-MM-dd");
            if (!IsPostBack)
            {
                CargarMetodosPago();
            }
        }

        protected void selectCliente()
        {
            Cliente cli = new Cliente();
            cli.Nombre = txtBuscarC.Text;
            gvCliente.DataSource = cli.buscar();
            gvCliente.DataBind();
        }

        protected void selectProducto()
        {
            Producto prod = new Producto();
            prod.Descripcion = txtBuscarP.Text;
            gvProducto.DataSource = prod.buscar();
            gvProducto.DataBind();
        }

        protected void selectVenta()
        {
            Venta prod = new Venta();
            gvVenta.DataSource = prod.buscar(txtBuscarV.Text);
            gvVenta.DataBind();
        }

        public void cargarcarrito()
        {
            gvDetalle.DataSource = Session["pedido"];
            gvDetalle.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            txtFechaVenta.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtCliente.Text = "";
            txtIdVenta.Text = "";
            txtIdCliente.Text = "";
            txtBuscarC.Text = "";
            txtBuscarP.Text = "";
            lblResp.Text = "";
            txtIdVenta.Text = "";
            lblTotal.Text = "";
            gvDetalle.DataBind();
            Session["pedido"] = null;
            Session["prueba"] = null;
            ddlMetodoPago.SelectedIndex = 0;
        }

        protected decimal calcularTotal()
        {
            decimal monto = 0;
            foreach (GridViewRow row in gvDetalle.Rows)
            {
                string subtotalTexto = row.Cells[5].Text.Replace(",", ".");
                if (!string.IsNullOrEmpty(subtotalTexto) && subtotalTexto != "&nbsp;")
                {
                    monto += Convert.ToDecimal(subtotalTexto, CultureInfo.InvariantCulture);
                }
            }
            return monto;
        }

        protected void actualizarSubtotal()
        {
            int cantidad = 0;
            decimal precio = 0;
            foreach (GridViewRow row in gvDetalle.Rows)
            {
                cantidad = Convert.ToInt32(((TextBox)row.Cells[4].FindControl("txtCantidad")).Text);
                string precioTexto = row.Cells[3].Text.Replace(",", ".");
                precio = Convert.ToDecimal(precioTexto, CultureInfo.InvariantCulture);
                row.Cells[5].Text = (cantidad * precio).ToString("0.00", CultureInfo.InvariantCulture);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            actualizarSubtotal();
            lblTotal.Text = "Total bs: " + calcularTotal().ToString("0.00");

            // Validaciones
            if (string.IsNullOrEmpty(txtIdCliente.Text) || txtIdCliente.Text == "0")
            {
                lblResp.Text = "Debe seleccionar un cliente";
                return;
            }

            if (ddlMetodoPago.SelectedValue == "0")
            {
                lblResp.Text = "Debe seleccionar un método de pago";
                return;
            }

            if (gvDetalle.Rows.Count == 0)
            {
                lblResp.Text = "Debe agregar al menos un producto";
                return;
            }

            // Obtener ID del método de pago seleccionado
            int idMetodoPago = Convert.ToInt32(ddlMetodoPago.SelectedValue);

            // Verificar si es pago QR
            bool esQR = false;
            MetodoPago metodoCheck = new MetodoPago();
            DataTable dtMetodoCheck = metodoCheck.BuscarPorCodigo("QR_SIMPLE");
            if (dtMetodoCheck.Rows.Count > 0)
            {
                int idMetodoQR = Convert.ToInt32(dtMetodoCheck.Rows[0]["id_metodo_pago"]);
                esQR = (idMetodoPago == idMetodoQR);
            }

            // Crear objeto venta y asignar valores
            Venta vent = new Venta();
            vent.Fecha = Convert.ToDateTime(txtFechaVenta.Text);
            vent.Monto = calcularTotal();
            vent.Idcliente = Convert.ToInt32(txtIdCliente.Text);
            vent.IdMetodoPago = idMetodoPago; // ✅ CRÍTICO: Asignar método de pago

            // Guardar según tipo de pago
            bool guardadoExitoso = false;
            if (esQR)
            {
                // Para QR: guardar con estado PAGADO y datos completos
                guardadoExitoso = vent.guardarConEstado("PAGADO");
                lblResp.Text = guardadoExitoso ? "Venta registrada con pago QR" : "Error al registrar";
            }
            else
            {
                // Para otros métodos: guardar normal
                guardadoExitoso = vent.guardar();
                lblResp.Text = guardadoExitoso ? "Venta registrada" : "Error al registrar";
            }

            // Si hubo error al guardar, detener
            if (!guardadoExitoso)
            {
                return;
            }

            // Obtener ID de la venta recién creada
            Venta ventaAux = new Venta();
            DataTable dt = ventaAux.buscar("");
            int idVenta = 0;
            if (dt.Rows.Count > 0)
            {
                idVenta = Convert.ToInt32(dt.Rows[0]["id_venta"]);
            }

            // Guardar detalles de venta
            DetalleVenta dv;
            foreach (GridViewRow row in gvDetalle.Rows)
            {
                dv = new DetalleVenta();
                dv.Idproducto = Convert.ToInt32(row.Cells[1].Text);
                dv.Preciov = Convert.ToDecimal(row.Cells[5].Text.Replace(",", "."), CultureInfo.InvariantCulture);
                dv.Cantidad = Convert.ToInt32(((TextBox)row.Cells[4].FindControl("txtCantidad")).Text);
                dv.guardar();
            }

            // Si es pago QR, mostrar código QR con JavaScript
            if (esQR)
            {
                decimal total = calcularTotal();
                string js = string.Format("cargarImagenPago({0}, {1});",
                    total.ToString("0.00", CultureInfo.InvariantCulture),
                    idVenta);
                ScriptManager.RegisterStartupScript(this, GetType(), "ProcesarPago", js, true);
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            actualizarSubtotal();
            lblTotal.Text = "Total bs: " + calcularTotal().ToString("0.00");

            Venta vent = new Venta();
            vent.Idventa = Convert.ToInt32(txtIdVenta.Text);
            vent.Fecha = Convert.ToDateTime(txtFechaVenta.Text);
            vent.Monto = calcularTotal();
            vent.Idcliente = Convert.ToInt32(txtIdCliente.Text);

            if (vent.modificar())
            {
                lblResp.Text = "Venta Modificada";
            }
            else
            {
                lblResp.Text = "Error al Modificar";
            }

            DetalleVenta dv1 = new DetalleVenta();
            dv1.Idventa = Convert.ToInt32(txtIdVenta.Text);
            dv1.eliminar();

            DetalleVenta dv;
            foreach (GridViewRow row in gvDetalle.Rows)
            {
                dv = new DetalleVenta();
                dv.Idproducto = Convert.ToInt32(row.Cells[1].Text);
                dv.Preciov = Convert.ToDecimal(row.Cells[5].Text.Replace(",", "."), CultureInfo.InvariantCulture);
                dv.Cantidad = Convert.ToInt32(((TextBox)row.Cells[4].FindControl("txtCantidad")).Text);
                dv.guardar();
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            DetalleVenta dv1 = new DetalleVenta();
            dv1.Idventa = Convert.ToInt32(txtIdVenta.Text);
            dv1.eliminar();

            Venta vent = new Venta();
            vent.Idventa = Convert.ToInt32(txtIdVenta.Text);

            if (vent.eliminar())
            {
                lblResp.Text = "Venta Eliminada";
            }
            else
            {
                lblResp.Text = "Error al Eliminar";
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            miModalV.Show();
            gvVenta.DataBind();
            lblError.Text = "";
        }

        protected void buscarCliente(object sender, EventArgs e)
        {
            miModalC.Show();
            gvCliente.DataBind();
        }

        protected void buscarProducto(object sender, EventArgs e)
        {
            miModalP.Show();
            gvProducto.DataBind();
            lblError.Text = "";
        }

        protected void btnCerrarCli(object sender, EventArgs e)
        {
            miModalC.Hide();
        }

        protected void btnCerrarPro(object sender, EventArgs e)
        {
            miModalP.Hide();
        }

        protected void btnCerrarVent(object sender, EventArgs e)
        {
            miModalV.Hide();
        }

        protected void btnBuscarC(object sender, EventArgs e)
        {
            selectCliente();
            miModalC.Show();
        }

        protected void btnBuscarP(object sender, EventArgs e)
        {
            selectProducto();
            miModalP.Show();
        }

        protected void btnBuscarV(object sender, EventArgs e)
        {
            selectVenta();
            miModalV.Show();
        }

        protected void gvCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtIdCliente.Text = gvCliente.SelectedRow.Cells[0].Text;
            txtCliente.Text = gvCliente.SelectedRow.Cells[1].Text + ' ' + gvCliente.SelectedRow.Cells[2].Text;
        }

        private bool existeProdEnDetalle(int idProd)
        {
            bool existe = false;
            foreach (GridViewRow row in gvDetalle.Rows)
            {
                if (Convert.ToInt32(row.Cells[1].Text) == idProd)
                {
                    existe = true;
                    break;
                }
            }
            return existe;
        }

        public void AgregarItem(string id_producto, string descripcion, double precio)
        {
            double preciov;
            int cantidad = 1;
            preciov = precio * cantidad;
            carrito = (DataTable)Session["pedido"];
            DataRow fila = carrito.NewRow();
            fila[0] = id_producto;
            fila[1] = descripcion;
            fila[2] = precio;
            fila[3] = (int)cantidad;
            fila[4] = preciov;
            carrito.Rows.Add(fila);
            Session["pedido"] = carrito;
            cargarcarrito();
        }

        protected void gvProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            string cod = gvProducto.SelectedRow.Cells[0].Text;
            string des = gvProducto.SelectedRow.Cells[1].Text;
            string precioTexto = gvProducto.SelectedRow.Cells[2].Text.Replace(",", ".");
            double precio = Convert.ToDouble(precioTexto, CultureInfo.InvariantCulture);

            if (existeProdEnDetalle(Convert.ToInt32(cod)))
            {
                lblError.Text = "Ya se encuentra agregado";
                miModalP.Show();
            }
            else
            {
                AgregarItem(cod, des, precio);
                lblTotal.Text = "Total bs: " + calcularTotal().ToString("0.00");
                miModalP.Show();
            }
        }

        protected void gvVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtIdVenta.Text = gvVenta.SelectedRow.Cells[0].Text;
            DateTime dt = Convert.ToDateTime(gvVenta.SelectedRow.Cells[1].Text);
            txtFechaVenta.Text = String.Format("{0:yyyy-MM-dd}", dt);
            txtCliente.Text = gvVenta.SelectedRow.Cells[3].Text;

            Venta vent = new Venta();
            txtIdCliente.Text = vent.buscarClienteVenta(Convert.ToInt32(txtIdVenta.Text));

            DetalleVenta det = new DetalleVenta();
            DataTable detalle = det.buscar(Convert.ToInt32(txtIdVenta.Text));
            gvDetalle.DataSource = detalle;
            gvDetalle.DataBind();
            Session["prueba"] = detalle;
            lblTotal.Text = "Total bs: " + calcularTotal().ToString("0.00");
        }

        protected void gvDetalle_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(gvDetalle.SelectedRow.Cells[1].Text);
            var db = (DataTable)Session["pedido"];
            detalleObj = null;

            foreach (DataRow row in db.Rows)
            {
                if (detalleObj == null)
                {
                    detalleObj = new DataTable("Carrito");
                    detalleObj.Columns.Add("id_producto", System.Type.GetType("System.String"));
                    detalleObj.Columns.Add("descripcion", System.Type.GetType("System.String"));
                    detalleObj.Columns.Add("precio", System.Type.GetType("System.Double"));
                    detalleObj.Columns.Add("cantidad", System.Type.GetType("System.Int32"));
                    detalleObj.Columns.Add("preciov", System.Type.GetType("System.Double"));
                }

                int es = Convert.ToInt32(row["id_producto"].ToString());
                if (es != id)
                {
                    DataRow fila = detalleObj.NewRow();
                    fila[0] = Convert.ToInt32(row["id_producto"].ToString());
                    fila[1] = Convert.ToString(row["descripcion"].ToString());
                    fila[2] = Convert.ToDecimal(row["precio"].ToString());
                    fila[3] = Convert.ToInt32(row["cantidad"].ToString());
                    fila[4] = Convert.ToDecimal(row["preciov"].ToString());
                    detalleObj.Rows.Add(fila);
                }
            }

            Session["pedido"] = detalleObj;
            Session["prueba"] = detalleObj;
            gvDetalle.DataSource = detalleObj;
            gvDetalle.DataBind();
            lblTotal.Text = "Total bs: " + calcularTotal().ToString("0.00");
        }
    }
}