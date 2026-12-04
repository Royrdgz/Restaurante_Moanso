using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaLogica;

namespace RestauranteMoanso
{
    public partial class mantenedorPreparacion : Form
    {
        public mantenedorPreparacion()
        {
            InitializeComponent();
            Load += mantenedorPreparacion_Load;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void mantenedorPreparacion_Load(object sender, EventArgs e)
        {
            cboUnidadMedida.DropDownStyle = ComboBoxStyle.DropDownList;

            cboUnidadMedida.Items.Clear();
            cboUnidadMedida.Items.Add("porción");
            cboUnidadMedida.Items.Add("ml");
            cboUnidadMedida.Items.Add("unidad");

            cboUnidadMedida.SelectedIndex = 0;

            dgvPreparaciones.ReadOnly = true;
            dgvPreparaciones.AllowUserToAddRows = false;
            dgvPreparaciones.MultiSelect = false;
            dgvPreparaciones.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPreparaciones.AutoGenerateColumns = true;

            CargarPreparaciones();
        }

        private void CargarPreparaciones()
        {
            dgvPreparaciones.DataSource = null;
            dgvPreparaciones.DataSource =
                logPreparacion.Instancia.ListarPreparaciones();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboUnidadMedida.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione una unidad de medida.");
                    return;
                }

                logPreparacion.Instancia.RegistrarPreparacion(
                    txtNombre.Text,
                    cboUnidadMedida.SelectedItem.ToString());

                MessageBox.Show(
                    "Preparación registrada correctamente.",
                    "Preparaciones",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtNombre.Clear();
                cboUnidadMedida.SelectedIndex = 0;
                txtNombre.Focus();

                CargarPreparaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar la preparación",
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
