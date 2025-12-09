using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEGOCIO;

namespace PRESENTACION
{
    public partial class frmCategoria : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.mostrar();
        }

        protected void mostrar()
        {
            Categoria cat = new Categoria();
            cat.Nombre = txtBuscar.Text;
            gvCategoria.DataSource = cat.buscar();
            gvCategoria.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            txtIdcategoria.Text = "";
            txtNombre.Text = "";
            lblResp.Text = "";
            txtBuscar.Text = "";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Categoria cat = new Categoria();
            cat.Nombre = txtNombre.Text;
            if (cat.guardar())
            {
                lblResp.Text = "Registro Guardado..!";
            }
            else
            {
                lblResp.Text = "Error al Registrar";
            }
            this.mostrar();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            this.mostrar();
        }

        protected void gvCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtIdcategoria.Text = gvCategoria.SelectedRow.Cells[0].Text;
            txtNombre.Text = gvCategoria.SelectedRow.Cells[1].Text;
            lblResp.Text = "Categoría seleccionada";
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdcategoria.Text))
            {
                lblResp.Text = "Debe seleccionar una categoría primero";
                return;
            }

            Categoria cat = new Categoria();
            cat.Idcategoria = Convert.ToInt32(txtIdcategoria.Text);
            cat.Nombre = txtNombre.Text;

            if (cat.modificar())
            {
                lblResp.Text = "Categoría modificada exitosamente";
                txtIdcategoria.Text = "";
                txtNombre.Text = "";
                this.mostrar();
            }
            else
            {
                lblResp.Text = "Error al modificar";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdcategoria.Text))
            {
                lblResp.Text = "Debe seleccionar una categoría primero";
                return;
            }

            Categoria cat = new Categoria();
            cat.Idcategoria = Convert.ToInt32(txtIdcategoria.Text);

            if (cat.eliminar())
            {
                lblResp.Text = "Categoría eliminada exitosamente";
                txtIdcategoria.Text = "";
                txtNombre.Text = "";
                this.mostrar();
            }
            else
            {
                lblResp.Text = "Error al eliminar";
            }
        }
    }
}