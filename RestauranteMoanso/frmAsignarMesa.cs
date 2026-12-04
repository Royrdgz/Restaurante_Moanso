using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogica;

namespace RestauranteMoanso
{
    public partial class frmAsignarMesa : Form
    {
        private int idTicketEspera;
        private entTicketEspera ticketActual;

        public frmAsignarMesa(int idTicket)
        {
            InitializeComponent();
            idTicketEspera = idTicket;

            Load += frmAsignarMesa_Load;
            btnAsignar.Click += btnAsignar_Click;
            btnCancelar.Click += btnCancelar_Click;

            dgvMesas.CurrentCellDirtyStateChanged +=
                dgvMesas_CurrentCellDirtyStateChanged;

            dgvMesas.CellValueChanged += dgvMesas_CellValueChanged;
        }
        private void frmAsignarMesa_Load(object sender, EventArgs e)
        {
            ticketActual = logColaEspera.Instancia
                .ListarTickets()
                .FirstOrDefault(x => x.idTicketEspera == idTicketEspera);

            if (ticketActual == null)
            {
                MessageBox.Show("No se encontró el ticket.");
                Close();
                return;
            }

            lblTicket.Text = "Ticket: " + ticketActual.numeroTicket +
                             " - " + ticketActual.nombreCliente;

            lblCantidadPersonas.Text = "Personas: " +
                                        ticketActual.cantidadPersonas;

            ConfigurarGrilla();
            CargarMesasDisponibles();
            ActualizarCapacidadSeleccionada();
        }

        private void ConfigurarGrilla()
        {
            dgvMesas.AutoGenerateColumns = false;
            dgvMesas.Columns.Clear();

            DataGridViewCheckBoxColumn seleccionar =
                new DataGridViewCheckBoxColumn();

            seleccionar.Name = "seleccionar";
            seleccionar.HeaderText = "Seleccionar";
            seleccionar.Width = 80;

            DataGridViewTextBoxColumn codigoMesa =
                new DataGridViewTextBoxColumn();

            codigoMesa.Name = "codigoMesa";
            codigoMesa.HeaderText = "Mesa";
            codigoMesa.DataPropertyName = "codigoMesa";
            codigoMesa.ReadOnly = true;

            DataGridViewTextBoxColumn capacidad =
                new DataGridViewTextBoxColumn();

            capacidad.Name = "capacidad";
            capacidad.HeaderText = "Capacidad";
            capacidad.DataPropertyName = "capacidad";
            capacidad.ReadOnly = true;

            dgvMesas.Columns.Add(seleccionar);
            dgvMesas.Columns.Add(codigoMesa);
            dgvMesas.Columns.Add(capacidad);
        }

        private void CargarMesasDisponibles()
        {
            dgvMesas.DataSource = logMesa.Instancia
                .ListarMesasDisponibles();
        }

        private void dgvMesas_CurrentCellDirtyStateChanged(
            object sender,
            EventArgs e)
        {
            if (dgvMesas.IsCurrentCellDirty)
                dgvMesas.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvMesas_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvMesas.Columns["seleccionar"].Index)
                ActualizarCapacidadSeleccionada();
        }

        private List<entMesa> ObtenerMesasSeleccionadas()
        {
            List<entMesa> mesas = new List<entMesa>();

            foreach (DataGridViewRow fila in dgvMesas.Rows)
            {
                bool seleccionada = fila.Cells["seleccionar"].Value != null &&
                    Convert.ToBoolean(fila.Cells["seleccionar"].Value);

                if (seleccionada)
                {
                    entMesa mesa = fila.DataBoundItem as entMesa;

                    if (mesa != null)
                        mesas.Add(mesa);
                }
            }

            return mesas;
        }

        private void ActualizarCapacidadSeleccionada()
        {
            int capacidad = ObtenerMesasSeleccionadas()
                .Sum(x => x.capacidad);

            int personas = ticketActual == null
                ? 0
                : ticketActual.cantidadPersonas;

            lblCapacidadSeleccionada.Text =
                "Capacidad seleccionada: " + capacidad +
                " de " + personas;
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            try
            {
                List<entMesa> mesas = ObtenerMesasSeleccionadas();

                if (mesas.Count == 0)
                {
                    MessageBox.Show("Seleccione por lo menos una mesa.");
                    return;
                }

                List<int> idsMesas = mesas
                    .Select(x => x.idMesa)
                    .ToList();

                logAsignacionMesa.Instancia.AsignarMesas(
                    idTicketEspera,
                    idsMesas);

                MessageBox.Show(
                    "Mesa(s) asignada(s) correctamente.",
                    "Asignar mesa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo asignar la mesa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
