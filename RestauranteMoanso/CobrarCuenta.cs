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
    public partial class CobrarCuenta : Form
    {
        public CobrarCuenta()
        {
            InitializeComponent();
            Load += frmCobrarCuenta_Load;
            cboAsignacion.SelectedIndexChanged +=
                cboAsignacion_SelectedIndexChanged;
            btnCobrar.Click += btnCobrar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;
            btnCerrarSinPago.Click += btnCerrarSinPago_Click;
        }
        private void frmCobrarCuenta_Load(object sender, EventArgs e)
        {
            cboAsignacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMedioPago.DropDownStyle = ComboBoxStyle.DropDownList;

            cboMedioPago.DataSource = Enum.GetValues(typeof(entMedioPago));

            dgvCuenta.ReadOnly = true;
            dgvCuenta.AllowUserToAddRows = false;
            dgvCuenta.MultiSelect = false;
            dgvCuenta.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvCuenta.AutoGenerateColumns = true;

            CargarAsignaciones();
        }

        private void CargarAsignaciones()
        {
            var asignaciones = logAsignacionMesa.Instancia
                .ListarAsignacionesActivas();

            var mesas = logMesa.Instancia.ListarMesas();
            var tickets = logColaEspera.Instancia.ListarTickets();

            var opciones = asignaciones.Select(asignacion =>
            {
                entTicketEspera ticket = tickets.FirstOrDefault(
                    x => x.idTicketEspera == asignacion.idTicketEspera);

                string codigos = string.Join(", ", mesas
                    .Where(m => asignacion.idsMesas.Contains(m.idMesa))
                    .Select(m => m.codigoMesa));

                string numeroTicket = ticket == null
                    ? "No encontrado"
                    : ticket.numeroTicket;

                string nombreCliente = ticket == null
                    ? "Cliente no encontrado"
                    : ticket.nombreCliente;

                return new
                {
                    Id = asignacion.idAsignacionMesa,
                    Descripcion = "Ticket " + numeroTicket +
                                  " | Mesa(s): " + codigos +
                                  " | " + nombreCliente
                };
            }).ToList();

            cboAsignacion.DataSource = null;
            cboAsignacion.DisplayMember = "Descripcion";
            cboAsignacion.ValueMember = "Id";
            cboAsignacion.DataSource = opciones;

            MostrarCuenta();
        }

        private void cboAsignacion_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            MostrarCuenta();
        }

        private void MostrarCuenta()
        {
            if (!(cboAsignacion.SelectedValue is int))
            {
                dgvCuenta.DataSource = null;
                lblTotal.Text = "Total: S/ 0.00";
                return;
            }

            int idAsignacion = (int)cboAsignacion.SelectedValue;

            var filas = logPedido.Instancia.ListarPedidos()
                .Where(x => x.idAsignacionMesa == idAsignacion)
                .SelectMany(pedido => pedido.detalle.Select(detalle => new
                {
                    Pedido = pedido.idPedido,
                    Producto = detalle.nombreProducto,
                    Presentacion = detalle.nombrePresentacion,
                    Cantidad = detalle.cantidad,
                    Precio = detalle.precioUnitario,
                    Subtotal = detalle.estadoPreparacion ==
                               entEstadoPreparacion.Cancelado
                        ? 0
                        : detalle.subtotal,
                    Estado = detalle.estadoPreparacion
                }))
                .ToList();

            dgvCuenta.DataSource = null;
            dgvCuenta.DataSource = filas;

            try
            {
                decimal total = logPago.Instancia.CalcularTotal(idAsignacion);
                lblTotal.Text = "Total: S/ " + total.ToString("N2");
            }
            catch (Exception ex)
            {
                lblTotal.Text = "Total: --";
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (!(cboAsignacion.SelectedValue is int) ||
                cboMedioPago.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una cuenta y un medio de pago.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Confirma que el cliente pagó el total de la cuenta?",
                "Confirmar cobro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                int idAsignacion = (int)cboAsignacion.SelectedValue;
                entMedioPago medio = (entMedioPago)cboMedioPago.SelectedItem;

                entPago pago = logPago.Instancia.RegistrarPago(
                    idAsignacion,
                    medio);

                MessageBox.Show(
                    "Pago " + pago.idPago + " registrado.\n" +
                    "Total: S/ " + pago.montoTotal.ToString("N2") +
                    "\nLas mesas fueron liberadas.",
                    "Cobro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarAsignaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar el cobro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarAsignaciones();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void btnCerrarSinPago_Click(object sender, EventArgs e)
        {
            if (!(cboAsignacion.SelectedValue is int))
            {
                MessageBox.Show("Seleccione una cuenta.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea cerrar la atención sin pago y liberar las mesas?",
                "Cerrar sin pago",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                int idAsignacion = (int)cboAsignacion.SelectedValue;

                logPago.Instancia.CerrarSinPago(idAsignacion);

                MessageBox.Show("Atención cerrada y mesas liberadas.");
                CargarAsignaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo cerrar la atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
