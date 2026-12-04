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
using static CapaEntidad.entDetallePedido;

namespace RestauranteMoanso
{
    public partial class PantallaCocina : Form
    {
        public PantallaCocina()
        {
            InitializeComponent();
            Load += frmCocina_Load;
            cboAreaCocina.SelectedIndexChanged += cboAreaCocina_SelectedIndexChanged;
            btnAvanzarEstado.Click += btnAvanzarEstado_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void frmCocina_Load(object sender, EventArgs e)
        {
            cboAreaCocina.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvPedidosCocina.ReadOnly = true;
            dgvPedidosCocina.AllowUserToAddRows = false;
            dgvPedidosCocina.MultiSelect = false;
            dgvPedidosCocina.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPedidosCocina.AutoGenerateColumns = true;

            CargarAreas();
            CargarPedidos();
        }

        private void CargarAreas()
        {
            cboAreaCocina.DataSource = logAreaCocina.Instancia
                .ListarAreas()
                .Where(x => x.activa)
                .ToList();

            cboAreaCocina.DisplayMember = "nombre";
            cboAreaCocina.ValueMember = "idAreaCocina";
        }

        private void cboAreaCocina_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            CargarPedidos();
        }

        private void CargarPedidos()
        {
            entAreaCocina area =
                cboAreaCocina.SelectedItem as entAreaCocina;

            if (area == null)
            {
                dgvPedidosCocina.DataSource = null;
                return;
            }

            var asignaciones = logOrganizarPedidos.Instancia
                .ListarAsignaciones();

            var pedidos = logPedido.Instancia.ListarPedidos();

            var filas = (
                from pedido in pedidos
                from detalle in pedido.detalle
                where detalle.estadoPreparacion != entEstadoPreparacion.Cancelado
                join asignacion in asignaciones
                    on detalle.idDetallePedido equals asignacion.idDetallePedido
                where asignacion.idAreaCocina == area.idAreaCocina
                where asignacion.estado != entEstadoAsignacionPreparacion.Listo
                select new
                {
                    IdAsignacion = asignacion.idAsignacionPreparacion,
                    Pedido = pedido.idPedido,
                    Mesa = pedido.idAsignacionMesa,
                    Producto = detalle.nombreProducto,
                    Cantidad = detalle.cantidad,
                    Observacion = detalle.observacion,
                    Estado = asignacion.estado
                }
            ).ToList();

            dgvPedidosCocina.DataSource = null;
            dgvPedidosCocina.DataSource = filas;

            if (dgvPedidosCocina.Columns["IdAsignacion"] != null)
                dgvPedidosCocina.Columns["IdAsignacion"].Visible = false;
        }

        private void btnAvanzarEstado_Click(object sender, EventArgs e)
        {
            if (dgvPedidosCocina.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.");
                return;
            }

            try
            {
                int idAsignacion = Convert.ToInt32(
                    dgvPedidosCocina.CurrentRow
                        .Cells["IdAsignacion"].Value);

                logOrganizarPedidos.Instancia
                    .AvanzarPreparacion(idAsignacion);

                CargarPedidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cocina",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarAreas();
            CargarPedidos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

