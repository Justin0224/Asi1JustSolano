using Asi1JustSolano.Controladores;
using Asi1JustSolano.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Asi1JustSolano.Vistas
{
    public partial class Personas : System.Web.UI.Page
    {
        private readonly PersonaController _controller = new PersonaController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarGrid();
        }

        private void CargarGrid()
        {
            gvPersonas.DataSource = _controller.Listar();
            gvPersonas.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsValid) return;

                var persona = new Persona
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                };

                if (string.IsNullOrWhiteSpace(hfId.Value))
                {
                    _controller.Agregar(persona);
                    MostrarMensaje("Registro agregado correctamente.", false);
                }
                else
                {
                    persona.Id = int.Parse(hfId.Value);
                    _controller.Editar(persona);
                    MostrarMensaje("Registro actualizado correctamente.", false);
                }

                Limpiar();
                CargarGrid();
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, true);
            }
        }

        protected void gvPersonas_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                int id = int.Parse(e.CommandArgument.ToString());

                if (e.CommandName == "EDITAR")
                {
                    var p = _controller.ObtenerPorId(id);
                    if (p == null) { MostrarMensaje("No se encontró el registro.", true); return; }

                    hfId.Value = p.Id.ToString();
                    txtNombre.Text = p.Nombre;
                    txtApellido.Text = p.Apellido;
                    txtCorreo.Text = p.Correo;
                    txtTelefono.Text = p.Telefono;
                    txtDireccion.Text = p.Direccion;

                    btnGuardar.Text = "Actualizar";
                }
                else if (e.CommandName == "ELIMINAR")
                {
                    _controller.Eliminar(id);
                    MostrarMensaje("Registro eliminado correctamente.", false);
                    CargarGrid();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, true);
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            MostrarMensaje("", false, ocultar: true);
        }

        private void Limpiar()
        {
            hfId.Value = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            btnGuardar.Text = "Guardar";
        }

        private void MostrarMensaje(string texto, bool esError, bool ocultar = false)
        {
            lblMsg.Visible = !ocultar;
            lblMsg.Text = texto;
            lblMsg.CssClass = esError ? "alert alert-error" : "alert alert-ok";
        }
    }
}