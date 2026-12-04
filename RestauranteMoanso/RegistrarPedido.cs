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
    public partial class RegistrarPedido : Form
    {
        private List<entDetallePedido> detalles =
            new List<entDetallePedido>();
        public RegistrarPedido()
        {
            InitializeComponent();
            Load += frmTomarPedido_Load;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            btnQuitarProducto.Click += btnQuitarProducto_Click;
            btnConfirmarPedido.Click += btnConfirmarPedido_Click;
            btnCancelar.Click += btnCancelar_Click;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
        }

        private void frmTomarPedido_Load(object sender, EventArgs e)
        {
            ConfigurarControles();
            CargarAsignaciones();
            CargarProductos();
            MostrarDetalle();
            CargarPresentaciones();
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarPresentaciones();
        }

        private void CargarPresentaciones()
        {
            cboPresentacion.DataSource = null;
            cboPresentacion.Enabled = false;
            cboPresentacion.DropDownStyle = ComboBoxStyle.DropDownList;

            entProductoCarta producto =
                cboProducto.SelectedItem as entProductoCarta;

            if (producto == null)
                return;

            entBebidaPreparada bebida = logBebidaPreparada.Instancia
                .ListarBebidas()
                .FirstOrDefault(x => x.idProductoCarta == producto.idProductoCarta);

            if (bebida == null)
                return;

            var precios = logBebidaPreparada.Instancia.ListarPrecios();
            var presentaciones = logBebidaPreparada.Instancia.ListarPresentaciones();

            var opciones = (
                from precio in precios
                join presentacion in presentaciones
                    on precio.idPresentacionBebida
                    equals presentacion.idPresentacionBebida
                where precio.idBebidaPreparada == bebida.idBebidaPreparada
                      && precio.activa
                      && presentacion.activa
                select new
                {
                    IdPrecio = precio.idPrecioPresentacionBebida,
                    Descripcion = presentacion.nombre +
                                  " (" + presentacion.volumenMl + " ml)" +
                                  " - S/ " + precio.precio.ToString("N2")
                }
            ).ToList();

            cboPresentacion.DisplayMember = "Descripcion";
            cboPresentacion.ValueMember = "IdPrecio";
            cboPresentacion.DataSource = opciones;
            cboPresentacion.Enabled = true;
        }
        private void ConfigurarControles()
        {
            cboAsignacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.MultiSelect = false;
            dgvDetalle.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDetalle.AutoGenerateColumns = false;
            dgvDetalle.Columns.Clear();

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "nombreProducto",
                HeaderText = "Producto"
            });

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "nombrePresentacion",
                HeaderText = "Presentación"
            });

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "cantidad",
                HeaderText = "Cantidad"
            });

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "precioUnitario",
                HeaderText = "Precio unitario"
            });

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "subtotal",
                HeaderText = "Subtotal"
            });

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "observacion",
                HeaderText = "Observación"
            });
        }

        private void CargarAsignaciones()
        {
            List<entAsignacionMesa> asignaciones =
                logAsignacionMesa.Instancia.ListarAsignacionesActivas();

            List<entMesa> mesas = logMesa.Instancia.ListarMesas();

            List<entTicketEspera> tickets =
                logColaEspera.Instancia.ListarTickets();

            var opciones = asignaciones.Select(asignacion =>
            {
                entTicketEspera ticket = tickets.FirstOrDefault(
                    t => t.idTicketEspera == asignacion.idTicketEspera);

                List<string> codigosMesas = mesas
                    .Where(m => asignacion.idsMesas.Contains(m.idMesa))
                    .Select(m => m.codigoMesa)
                    .ToList();

                string numeroTicket = ticket != null
                    ? ticket.numeroTicket
                    : "No encontrado";

                string nombreCliente = ticket != null
                    ? ticket.nombreCliente
                    : "Cliente no encontrado";

                string descripcionMesas = codigosMesas.Count > 0
                    ? string.Join(", ", codigosMesas)
                    : "No encontradas";

                return new
                {
                    Id = asignacion.idAsignacionMesa,
                    Descripcion = "Ticket " + numeroTicket +
                                  " | Mesa(s): " + descripcionMesas +
                                  " | " + nombreCliente
                };
            }).ToList();

            cboAsignacion.DataSource = opciones;
            cboAsignacion.DisplayMember = "Descripcion";
            cboAsignacion.ValueMember = "Id";
        }

        private void CargarProductos()
        {
            cboProducto.DataSource =
                logProductoCarta.Instancia.ListarDisponibles();

            cboProducto.DisplayMember = "nombre";
            cboProducto.ValueMember = "idProductoCarta";
        }

        private void MostrarDetalle()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = detalles.ToList();

            decimal total = detalles.Sum(x => x.subtotal);
            lblTotal.Text = "Total: S/ " + total.ToString("N2");
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            entProductoCarta producto =
                cboProducto.SelectedItem as entProductoCarta;

            if (producto == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            entBebidaPreparada bebida = logBebidaPreparada.Instancia
                .ListarBebidas()
                .FirstOrDefault(x => x.idProductoCarta == producto.idProductoCarta);

            int? idPrecioPresentacion = null;
            string nombrePresentacion = null;
            decimal? volumenUnitario = null;
            decimal precioUnitario = producto.precio;

            if (bebida != null)
            {
                if (!(cboPresentacion.SelectedValue is int))
                {
                    MessageBox.Show(
                        "La bebida no tiene una presentación con precio disponible.");
                    return;
                }

                int idPrecio = (int)cboPresentacion.SelectedValue;

                entPrecioPresentacionBebida precio = logBebidaPreparada.Instancia
                    .ListarPrecios()
                    .FirstOrDefault(x =>
                        x.idPrecioPresentacionBebida == idPrecio &&
                        x.idBebidaPreparada == bebida.idBebidaPreparada &&
                        x.activa);

                if (precio == null)
                {
                    MessageBox.Show("No se encontró un precio activo.");
                    return;
                }

                entPresentacionBebida presentacion = logBebidaPreparada.Instancia
                    .ListarPresentaciones()
                    .FirstOrDefault(x =>
                        x.idPresentacionBebida == precio.idPresentacionBebida &&
                        x.activa);

                if (presentacion == null)
                {
                    MessageBox.Show("La presentación no está disponible.");
                    return;
                }

                idPrecioPresentacion = precio.idPrecioPresentacionBebida;
                nombrePresentacion = presentacion.nombre;
                volumenUnitario = presentacion.volumenMl;
                precioUnitario = precio.precio;
            }

            detalles.Add(new entDetallePedido
            {
                idProductoCarta = producto.idProductoCarta,
                nombreProducto = producto.nombre,
                cantidad = Convert.ToInt32(nudCantidad.Value),
                precioUnitario = precioUnitario,
                observacion = txtObservacion.Text.Trim(),
                idPrecioPresentacionBebida = idPrecioPresentacion,
                nombrePresentacion = nombrePresentacion,
                volumenUnitarioMl = volumenUnitario
            });

            MostrarDetalle();

            nudCantidad.Value = 1;
            txtObservacion.Clear();
        }

        private void btnQuitarProducto_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto del detalle.");
                return;
            }

            entDetallePedido detalle =
                dgvDetalle.CurrentRow.DataBoundItem as entDetallePedido;

            if (detalle != null)
            {
                detalles.Remove(detalle);
                MostrarDetalle();
            }
        }

        private void btnConfirmarPedido_Click(object sender, EventArgs e)
        {
            if (cboAsignacion.SelectedValue == null)
            {
                MessageBox.Show(
                    "Seleccione una asignación de mesa activa.",
                    "Tomar pedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idAsignacion =
                    Convert.ToInt32(cboAsignacion.SelectedValue);

                int idMozo = Convert.ToInt32(nudIdMozo.Value);

                entPedido pedido = logPedido.Instancia.ConfirmarPedido(
                    idAsignacion,
                    idMozo,
                    detalles);

                MessageBox.Show(
                    "Pedido " + pedido.idPedido + " confirmado.",
                    "Tomar pedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo confirmar el pedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void RegistrarPedido_Load(object sender, EventArgs e)
        {

        }
    }
}
