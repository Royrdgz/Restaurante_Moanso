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
    public partial class RegistrarProduccion : Form
    {
        public RegistrarProduccion()
        {
            InitializeComponent();
            Load += frmRegistrarProduccion_Load;
            cboPreparacion.SelectedIndexChanged +=
                cboPreparacion_SelectedIndexChanged;
            btnRegistrar.Click += btnRegistrar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void frmRegistrarProduccion_Load(object sender, EventArgs e)
        {
            cboPreparacion.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvExistencias.ReadOnly = true;
            dgvExistencias.AllowUserToAddRows = false;
            dgvExistencias.MultiSelect = false;
            dgvExistencias.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvExistencias.AutoGenerateColumns = true;

            CargarPreparaciones();
            CargarExistencias();
        }

        private void CargarPreparaciones()
        {
            cboPreparacion.DataSource = logPreparacion.Instancia
                .ListarPreparaciones()
                .Where(x => x.activa)
                .ToList();

            cboPreparacion.DisplayMember = "nombre";
            cboPreparacion.ValueMember = "idPreparacion";

            MostrarUnidad();
        }

        private void cboPreparacion_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            MostrarUnidad();
        }

        private void MostrarUnidad()
        {
            entPreparacion preparacion =
                cboPreparacion.SelectedItem as entPreparacion;

            lblUnidad.Text = preparacion == null
                ? "Unidad: --"
                : "Unidad: " + preparacion.unidadMedida;
        }

        private void CargarExistencias()
        {
            var preparaciones = logPreparacion.Instancia
                .ListarPreparaciones();

            var existencias = logProduccion.Instancia
                .ListarExistencias();

            var filas = (
                from existencia in existencias
                join preparacion in preparaciones
                    on existencia.idPreparacion equals preparacion.idPreparacion
                orderby preparacion.nombre
                select new
                {
                    Preparacion = preparacion.nombre,
                    Disponible = existencia.cantidadDisponible,
                    Unidad = preparacion.unidadMedida
                }
            ).ToList();

            dgvExistencias.DataSource = null;
            dgvExistencias.DataSource = filas;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            entPreparacion preparacion =
                cboPreparacion.SelectedItem as entPreparacion;

            if (preparacion == null)
            {
                MessageBox.Show("Seleccione una preparación.");
                return;
            }

            try
            {
                entProduccion produccion =
                    logProduccion.Instancia.RegistrarProduccion(
                        preparacion.idPreparacion,
                        nudCantidad.Value,
                        Convert.ToInt32(nudIdEmpleado.Value),
                        txtObservaciones.Text);

                MessageBox.Show(
                    "Producción " + produccion.idProduccion +
                    " registrada correctamente.",
                    "Producción",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtObservaciones.Clear();
                nudCantidad.Value = 1;
                CargarExistencias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar la producción",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarPreparaciones();
            CargarExistencias();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
