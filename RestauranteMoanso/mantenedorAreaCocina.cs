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
    public partial class mantenedorAreaCocina : Form
    {
        public mantenedorAreaCocina()
        {
            InitializeComponent();
            Load += mantenedorAreaCocina_Load;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void mantenedorAreaCocina_Load(
            object sender,
            EventArgs e)
        {
            dgvAreas.ReadOnly = true;
            dgvAreas.AllowUserToAddRows = false;
            dgvAreas.MultiSelect = false;
            dgvAreas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvAreas.AutoGenerateColumns = true;

            CargarAreas();
        }

        private void CargarAreas()
        {
            dgvAreas.DataSource = null;
            dgvAreas.DataSource =
                logAreaCocina.Instancia.ListarAreas();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                logAreaCocina.Instancia.RegistrarArea(
                    txtNombre.Text,
                    txtDescripcion.Text);

                MessageBox.Show(
                    "Área registrada correctamente.",
                    "Áreas de cocina",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtNombre.Clear();
                txtDescripcion.Clear();
                txtNombre.Focus();

                CargarAreas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar el área",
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
