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
    public partial class mantenedorMesa : Form
    {
        public mantenedorMesa()
        {
            InitializeComponent();
            Load += mantenedorMesa_Load;
            btnRegistrar.Click += btnRegistrar_Click;
        }
        private void mantenedorMesa_Load(object sender, EventArgs e)
        {
            ConfigurarGrilla();
            CargarMesas();
        }

        private void ConfigurarGrilla()
        {
            dgvMesas.ReadOnly = true;
            dgvMesas.AllowUserToAddRows = false;
            dgvMesas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvMesas.MultiSelect = false;
            dgvMesas.AutoGenerateColumns = true;
        }

        private void CargarMesas()
        {
            dgvMesas.DataSource = null;
            dgvMesas.DataSource = logMesa.Instancia.ListarMesas();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                logMesa.Instancia.RegistrarMesa(
                    txtCodigoMesa.Text,
                    Convert.ToInt32(nudCapacidad.Value));

                MessageBox.Show(
                    "Mesa registrada correctamente.",
                    "Mantenedor de mesas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarControles();
                CargarMesas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar la mesa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LimpiarControles()
        {
            txtCodigoMesa.Clear();
            nudCapacidad.Value = 1;
            txtCodigoMesa.Focus();
        }
    }
}
