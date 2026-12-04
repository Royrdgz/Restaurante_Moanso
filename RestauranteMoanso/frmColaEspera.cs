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
    public partial class frmColaEspera : Form
    {
        public frmColaEspera()
        {
            InitializeComponent();
            Load += frmColaEspera_Load;
            btnRegistrarTicket.Click += btnRegistrarTicket_Click;
            btnLlamarTicket.Click += btnLlamarTicket_Click;
            btnRetiro.Click += btnSeRetiro_Click;
            btnCancelarTicket.Click += btnCancelarTicket_Click;
            btnAsignarMesa.Click += btnAsignarMesa_Click;
        }
        private void frmColaEspera_Load(object sender, EventArgs e)
        {
            ConfigurarGrilla();
            CargarTickets();
        }

        private void ConfigurarGrilla()
        {
            dgvTickets.ReadOnly = true;
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.MultiSelect = false;
            dgvTickets.AutoGenerateColumns = true;
        }

        private void CargarTickets()
        {
            dgvTickets.DataSource = null;
            dgvTickets.DataSource = logColaEspera.Instancia
                .ListarTickets();
        }

        private entTicketEspera ObtenerTicketSeleccionado()
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un ticket de la lista.");
                return null;
            }

            return dgvTickets.CurrentRow.DataBoundItem
                as entTicketEspera;
        }

        private void btnRegistrarTicket_Click(object sender, EventArgs e)
        {
            try
            {
                entTicketEspera ticket =
                    logColaEspera.Instancia.RegistrarTurno(
                        txtNombreCliente.Text,
                        Convert.ToInt32(nudcantPersonas.Value));

                MessageBox.Show(
                    "Ticket " + ticket.numeroTicket +
                    " registrado correctamente.",
                    "Cola de espera",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtNombreCliente.Clear();
                nudcantPersonas.Value = 1;
                txtNombreCliente.Focus();

                CargarTickets();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar el ticket",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnLlamarTicket_Click(object sender, EventArgs e)
        {
            try
            {
                entTicketEspera ticket = ObtenerTicketSeleccionado();

                if (ticket == null)
                    return;

                logColaEspera.Instancia.LlamarTurno(
                    ticket.idTicketEspera);

                MessageBox.Show(
                    "Se llamó al ticket " + ticket.numeroTicket + ".",
                    "Cola de espera",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarTickets();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSeRetiro_Click(object sender, EventArgs e)
        {
            try
            {
                entTicketEspera ticket = ObtenerTicketSeleccionado();

                if (ticket == null)
                    return;

                logColaEspera.Instancia.RegistrarRetiro(
                    ticket.idTicketEspera);

                MessageBox.Show(
                    "El ticket fue marcado como 'Se retiró'.",
                    "Cola de espera");

                CargarTickets();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancelarTicket_Click(object sender, EventArgs e)
        {
            try
            {
                entTicketEspera ticket = ObtenerTicketSeleccionado();

                if (ticket == null)
                    return;

                logColaEspera.Instancia.CancelarTurno(
                    ticket.idTicketEspera);

                MessageBox.Show(
                    "El ticket fue cancelado.",
                    "Cola de espera");

                CargarTickets();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAsignarMesa_Click(object sender, EventArgs e)
        {
            entTicketEspera ticket = ObtenerTicketSeleccionado();

            if (ticket == null)
                return;

            if (ticket.estadoTicket != entEstadoTicket.Llamado)
            {
                MessageBox.Show(
                    "Primero debe llamar al ticket antes de asignar una mesa.",
                    "Cola de espera",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (frmAsignarMesa formulario =
                new frmAsignarMesa(ticket.idTicketEspera))
            {
                if (formulario.ShowDialog() == DialogResult.OK)
                    CargarTickets();
            }
        }
    }
}
