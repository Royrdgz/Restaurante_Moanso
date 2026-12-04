using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogica;

namespace RestauranteMoanso
{
    public partial class GestionPedido : Form
    {
        public GestionPedido()
        {
            InitializeComponent();
            Load += frmGestionPedido_Load;
            cboPedido.SelectedIndexChanged += cboPedido_SelectedIndexChanged;
            btnCancelarProducto.Click += btnCancelarProducto_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void frmGestionPedido_Load(object sender, EventArgs e)
        {
            cboPedido.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.MultiSelect = false;
            dgvDetalle.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.AutoGenerateColumns = true;

            CargarPedidos();
        }

        private void CargarPedidos()
        {
            var pedidos = logPedido.Instancia.ListarPedidos()
                .Where(x => x.estadoPedido == entEstadoPedido.EnviadoACocina)
                .Select(x => new
                {
                    Id = x.idPedido,
                    Descripcion = "Pedido " + x.idPedido +
                                  " | Asignación " + x.idAsignacionMesa
                })
                .ToList();

            cboPedido.DataSource = null;
            cboPedido.DisplayMember = "Descripcion";
            cboPedido.ValueMember = "Id";
            cboPedido.DataSource = pedidos;

            MostrarDetalle();
        }

        private void cboPedido_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarDetalle();
        }

        private void MostrarDetalle()
        {
            if (!(cboPedido.SelectedValue is int))
            {
                dgvDetalle.DataSource = null;
                lblTotal.Text = "Total: S/ 0.00";
                return;
            }

            int idPedido = (int)cboPedido.SelectedValue;

            entPedido pedido = logPedido.Instancia.ListarPedidos()
                .FirstOrDefault(x => x.idPedido == idPedido);

            if (pedido == null)
            {
                dgvDetalle.DataSource = null;
                lblTotal.Text = "Total: S/ 0.00";
                return;
            }

            var filas = pedido.detalle
                .Select(x => new
                {
                    IdDetalle = x.idDetallePedido,
                    Producto = x.nombreProducto,
                    Presentacion = x.nombrePresentacion,
                    Cantidad = x.cantidad,
                    Precio = x.precioUnitario,
                    Subtotal = x.subtotal,
                    Estado = x.estadoPreparacion
                })
                .ToList();

            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = filas;

            if (dgvDetalle.Columns["IdDetalle"] != null)
                dgvDetalle.Columns["IdDetalle"].Visible = false;

            decimal total = pedido.detalle
                .Where(x => x.estadoPreparacion != entEstadoPreparacion.Cancelado)
                .Sum(x => x.subtotal);

            lblTotal.Text = "Total: S/ " + total.ToString("N2");
        }

        private void btnCancelarProducto_Click(object sender, EventArgs e)
        {
            if (!(cboPedido.SelectedValue is int) ||
                dgvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un pedido y un producto.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea cancelar toda la cantidad de esta línea?",
                "Cancelar producto",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                int idPedido = (int)cboPedido.SelectedValue;
                int idDetalle = Convert.ToInt32(
                    dgvDetalle.CurrentRow.Cells["IdDetalle"].Value);

                logPedido.Instancia.CancelarProductoPendiente(
                    idPedido,
                    idDetalle);

                MessageBox.Show("Producto cancelado correctamente.");
                MostrarDetalle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo cancelar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarPedidos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
