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
    public partial class mantenedorRecetaPreparacion : Form
    {
        private readonly List<entDetalleRecetaPreparacion> detalles =
            new List<entDetalleRecetaPreparacion>();
        public mantenedorRecetaPreparacion()
        {
            InitializeComponent();
            Load += mantenedorRecetaPreparacion_Load;
            cboPreparacion.SelectedIndexChanged +=
                cboPreparacion_SelectedIndexChanged;
            cboInsumo.SelectedIndexChanged +=
                cboInsumo_SelectedIndexChanged;

            btnAgregar.Click += btnAgregar_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void mantenedorRecetaPreparacion_Load(
            object sender,
            EventArgs e)
        {
            ConfigurarControles();
            CargarPreparaciones();
            CargarInsumos();
            MostrarDetalles();
        }

        private void ConfigurarControles()
        {
            cboPreparacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboInsumo.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvDetalles.ReadOnly = true;
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.MultiSelect = false;
            dgvDetalles.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.AutoGenerateColumns = true;
        }

        private void CargarPreparaciones()
        {
            cboPreparacion.DataSource = logPreparacion.Instancia
                .ListarPreparaciones()
                .Where(x => x.activa)
                .ToList();

            cboPreparacion.DisplayMember = "nombre";
            cboPreparacion.ValueMember = "idPreparacion";

            MostrarUnidadPreparacion();
        }

        private void CargarInsumos()
        {
            cboInsumo.DataSource = logInsumo.Instancia
                .ListarInsumos()
                .Where(x => x.activo)
                .ToList();

            cboInsumo.DisplayMember = "nombre";
            cboInsumo.ValueMember = "idInsumo";

            MostrarUnidadInsumo();
        }

        private void cboPreparacion_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            MostrarUnidadPreparacion();
        }

        private void cboInsumo_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            MostrarUnidadInsumo();
        }

        private void MostrarUnidadPreparacion()
        {
            entPreparacion preparacion =
                cboPreparacion.SelectedItem as entPreparacion;

            lblUnidadPreparacion.Text = preparacion == null
                ? "Unidad: --"
                : "Unidad: " + preparacion.unidadMedida;
        }

        private void MostrarUnidadInsumo()
        {
            entInsumo insumo = cboInsumo.SelectedItem as entInsumo;

            lblUnidadInsumo.Text = insumo == null
                ? "Unidad: --"
                : "Unidad: " + insumo.unidadMedida;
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
                    "El insumo ya está en la receta. " +
                    "Quítelo y agréguelo nuevamente para cambiar la cantidad.");
                return;
            }

            detalles.Add(new entDetalleRecetaPreparacion
            {
                idInsumo = insumo.idInsumo,
                cantidadNecesaria = nudCantidad.Value
            });

            MostrarDetalles();
            nudCantidad.Value = 1;
        }

        private void MostrarDetalles()
        {
            var insumos = logInsumo.Instancia.ListarInsumos();

            var filas = (
                from detalle in detalles
                join insumo in insumos
                    on detalle.idInsumo equals insumo.idInsumo
                select new
                {
                    IdInsumo = insumo.idInsumo,
                    Insumo = insumo.nombre,
                    Cantidad = detalle.cantidadNecesaria,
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
                MessageBox.Show("Seleccione un insumo del detalle.");
                return;
            }

            int idInsumo = Convert.ToInt32(
                dgvDetalles.CurrentRow.Cells["IdInsumo"].Value);

            entDetalleRecetaPreparacion detalle = detalles
                .FirstOrDefault(x => x.idInsumo == idInsumo);

            if (detalle != null)
            {
                detalles.Remove(detalle);
                MostrarDetalles();
            }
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
                entRecetaPreparacion receta =
                    logRecetaPreparacion.Instancia.RegistrarReceta(
                        preparacion.idPreparacion,
                        nudRendimiento.Value,
                        detalles);

                MessageBox.Show(
                    "Receta " + receta.idRecetaPreparacion +
                    " registrada correctamente.",
                    "Receta de preparación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                detalles.Clear();
                MostrarDetalles();

                nudRendimiento.Value = 1;
                nudCantidad.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar la receta",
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
