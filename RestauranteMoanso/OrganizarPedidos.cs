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
    public partial class OrganizarPedidos : Form
    {
        public OrganizarPedidos()
        {
            InitializeComponent();
            Load += frmOrganizarPedidos_Load;
            btnAsignarArea.Click += btnAsignarArea_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void frmOrganizarPedidos_Load(object sender, EventArgs e)
        {
            cboAreaCocina.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvPendientes.ReadOnly = true;
            dgvPendientes.AllowUserToAddRows = false;
            dgvPendientes.MultiSelect = false;
            dgvPendientes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPendientes.AutoGenerateColumns = true;

            CargarAreas();
            CargarPendientes();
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

        private void CargarPendientes()
        {
            var pedidos = logPedido.Instancia.ListarPedidos();
            var productos = logProductoCarta.Instancia.ListarProductos();
            var asignaciones = logOrganizarPedidos.Instancia
                .ListarAsignaciones();

            var filas = (
                from pedido in pedidos
                where pedido.estadoPedido == entEstadoPedido.EnviadoACocina
                from detalle in pedido.detalle
                where detalle.estadoPreparacion == entEstadoPreparacion.Pendiente
                join producto in productos
                    on detalle.idProductoCarta equals producto.idProductoCarta
                where producto.areaDestino == entAreaDestino.Cocina
                where !asignaciones.Any(
                    a => a.idDetallePedido == detalle.idDetallePedido)
                select new
                {
                    IdPedido = pedido.idPedido,
                    IdDetalle = detalle.idDetallePedido,
                    AsignacionMesa = pedido.idAsignacionMesa,
                    Hora = pedido.fechaHoraRegistro,
                    Producto = detalle.nombreProducto,
                    Cantidad = detalle.cantidad,
                    Observacion = detalle.observacion
                }
            ).ToList();

            dgvPendientes.DataSource = null;
            dgvPendientes.DataSource = filas;

            if (dgvPendientes.Columns["IdDetalle"] != null)
                dgvPendientes.Columns["IdDetalle"].Visible = false;
        }

        private void btnAsignarArea_Click(object sender, EventArgs e)
        {
            if (dgvPendientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto pendiente.");
                return;
            }

            entAreaCocina area = cboAreaCocina.SelectedItem as entAreaCocina;

            if (area == null)
            {
                MessageBox.Show("Seleccione un área de cocina.");
                return;
            }

            try
            {
                int idPedido = Convert.ToInt32(
                    dgvPendientes.CurrentRow.Cells["IdPedido"].Value);

                int idDetalle = Convert.ToInt32(
                    dgvPendientes.CurrentRow.Cells["IdDetalle"].Value);

                logOrganizarPedidos.Instancia.AsignarArea(
                    idPedido,
                    idDetalle,
                    area.idAreaCocina);

                MessageBox.Show(
                    "Producto asignado al área " + area.nombre + ".",
                    "Organizar pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarPendientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo asignar el producto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarAreas();
            CargarPendientes();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
