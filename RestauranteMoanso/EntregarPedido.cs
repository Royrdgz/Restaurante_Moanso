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
    public partial class EntregarPedido : Form
    {
        public EntregarPedido()
        {
            InitializeComponent();
            Load += frmEntregaPedidos_Load;
            btnEntregar.Click += btnEntregar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void frmEntregaPedidos_Load(object sender, EventArgs e)
        {
            dgvProductosEntrega.ReadOnly = true;
            dgvProductosEntrega.AllowUserToAddRows = false;
            dgvProductosEntrega.MultiSelect = false;
            dgvProductosEntrega.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvProductosEntrega.AutoGenerateColumns = true;

            CargarProductos();
        }

        private void CargarProductos()
        {
            var pedidos = logPedido.Instancia.ListarPedidos();
            var productos = logProductoCarta.Instancia.ListarProductos();
            var asignaciones = logAsignacionMesa.Instancia
                .ListarAsignacionesActivas();
            var mesas = logMesa.Instancia.ListarMesas();

            var filas = (
                from pedido in pedidos
                where pedido.estadoPedido == entEstadoPedido.EnviadoACocina
                from detalle in pedido.detalle
                join producto in productos
                    on detalle.idProductoCarta equals producto.idProductoCarta
                where
                    (producto.areaDestino == entAreaDestino.Cocina &&
                     detalle.estadoPreparacion == entEstadoPreparacion.Preparado)
                    ||
                    (producto.areaDestino == entAreaDestino.Bebidas &&
                     detalle.estadoPreparacion == entEstadoPreparacion.Pendiente)
                let asignacion = asignaciones.FirstOrDefault(
                    a => a.idAsignacionMesa == pedido.idAsignacionMesa)
                let codigos = asignacion == null
                    ? "No disponible"
                    : string.Join(", ", mesas
                        .Where(m => asignacion.idsMesas.Contains(m.idMesa))
                        .Select(m => m.codigoMesa))
                select new
                {
                    IdPedido = pedido.idPedido,
                    IdDetalle = detalle.idDetallePedido,
                    Mesas = codigos,
                    Producto = detalle.nombreProducto,
                    Presentacion = detalle.nombrePresentacion,
                    Cantidad = detalle.cantidad,
                    Observacion = detalle.observacion,
                    Estado = detalle.estadoPreparacion
                }
            ).ToList();

            dgvProductosEntrega.DataSource = null;
            dgvProductosEntrega.DataSource = filas;

            if (dgvProductosEntrega.Columns["IdDetalle"] != null)
                dgvProductosEntrega.Columns["IdDetalle"].Visible = false;
        }

        private void btnEntregar_Click(object sender, EventArgs e)
        {
            if (dgvProductosEntrega.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            try
            {
                int idPedido = Convert.ToInt32(
                    dgvProductosEntrega.CurrentRow.Cells["IdPedido"].Value);

                int idDetalle = Convert.ToInt32(
                    dgvProductosEntrega.CurrentRow.Cells["IdDetalle"].Value);

                logPedido.Instancia.MarcarProductoEntregado(
                    idPedido,
                    idDetalle);

                MessageBox.Show("Producto marcado como entregado.");
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Entrega de pedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
