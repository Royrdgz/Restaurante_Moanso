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
    public partial class SolicitudInsumos : Form
    {
        private readonly List<entDetalleSolicitudInsumos> detalles =
            new List<entDetalleSolicitudInsumos>();
        public SolicitudInsumos()
        {
            InitializeComponent();
            Load += frmSolicitudInsumos_Load;
            cboInsumo.SelectedIndexChanged += cboInsumo_SelectedIndexChanged;
            btnAgregar.Click += btnAgregar_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void frmSolicitudInsumos_Load(object sender, EventArgs e)
        {
            ConfigurarControles();
            CargarInsumos();
            MostrarDetalles();
        }

        private void ConfigurarControles()
        {
            cboInsumo.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvDetalles.ReadOnly = true;
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.MultiSelect = false;
            dgvDetalles.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.AutoGenerateColumns = true;
        }

        private void CargarInsumos()
        {
            cboInsumo.DataSource = logInsumo.Instancia
                .ListarInsumos()
                .Where(x => x.activo)
                .ToList();

            cboInsumo.DisplayMember = "nombre";
            cboInsumo.ValueMember = "idInsumo";

            MostrarExistencia();
        }

        private void cboInsumo_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            MostrarExistencia();
        }

        private void MostrarExistencia()
        {
            entInsumo insumo = cboInsumo.SelectedItem as entInsumo;

            if (insumo == null)
            {
                lblExistencia.Text = "Existencia: --";
                return;
            }

            decimal cantidad = logInsumo.Instancia
                .ConsultarExistencia(insumo.idInsumo);

            lblExistencia.Text = "Existencia: " + cantidad.ToString("N2") +
                                 " " + insumo.unidadMedida;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            entInsumo insumo = cboInsumo.SelectedItem as entInsumo;

            if (insumo == null)
            {
                MessageBox.Show("Seleccione un insumo.");
                return;
            }

            if (detalles.Any(x => x.idInsumo == insumo.idInsumo))
            {
                MessageBox.Show(
                    "Ese insumo ya está en la solicitud. " +
                    "Si desea cambiar la cantidad, quítelo y agréguelo nuevamente.");
                return;
            }

            detalles.Add(new entDetalleSolicitudInsumos
            {
                idInsumo = insumo.idInsumo,
                cantidadSolicitada = nudCantidad.Value
            });

            MostrarDetalles();
            nudCantidad.Value = 1;
        }

        private void MostrarDetalles()
        {
            List<entInsumo> insumos = logInsumo.Instancia.ListarInsumos();

            var filas = (
                from detalle in detalles
                join insumo in insumos
                    on detalle.idInsumo equals insumo.idInsumo
                select new
                {
                    IdInsumo = insumo.idInsumo,
                    Insumo = insumo.nombre,
                    CantidadSolicitada = detalle.cantidadSolicitada,
                    Unidad = insumo.unidadMedida
                }
            ).ToList();

            dgvDetalles.DataSource = null;
            dgvDetalles.DataSource = filas;

            if (dgvDetalles.Columns["IdInsumo"] != null)
                dgvDetalles.Columns["IdInsumo"].Visible = false;
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un insumo de la lista.");
                return;
            }

            int idInsumo = Convert.ToInt32(
                dgvDetalles.CurrentRow.Cells["IdInsumo"].Value);

            entDetalleSolicitudInsumos detalle =
                detalles.FirstOrDefault(x => x.idInsumo == idInsumo);

            if (detalle != null)
            {
                detalles.Remove(detalle);
                MostrarDetalles();
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                int? idPedido = nudIdPedido.Value == 0
                    ? (int?)null
                    : Convert.ToInt32(nudIdPedido.Value);

                entSolicitudInsumos solicitud =
                    logSolicitudInsumos.Instancia.RegistrarSolicitud(
                        idPedido,
                        Convert.ToInt32(nudIdSolicitante.Value),
                        Convert.ToInt32(nudIdEmpleadoRegistro.Value),
                        txtObservaciones.Text,
                        detalles);

                MessageBox.Show(
                    "Solicitud " + solicitud.idSolicitudInsumos +
                    " registrada correctamente.",
                    "Solicitud de insumos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                detalles.Clear();
                MostrarDetalles();

                nudIdPedido.Value = 0;
                txtObservaciones.Clear();
                MostrarExistencia();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar la solicitud",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
