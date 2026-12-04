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
    public partial class MantenedorProductoCarta : Form
    {
        public MantenedorProductoCarta()
        {
            InitializeComponent();
            Load += mantenedorProductoCarta_Load;
            btnRegistrar.Click += btnRegistrar_Click;
        }
        private void mantenedorProductoCarta_Load(object sender, EventArgs e)
        {
            ConfigurarControles();
            CargarProductos();
        }

        private void ConfigurarControles()
        {
            cboAreaDestino.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboAreaDestino.DataSource =
                Enum.GetValues(typeof(entAreaDestino));

            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.MultiSelect = false;
            dgvProductos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.AutoGenerateColumns = true;
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource =
                logProductoCarta.Instancia.ListarProductos();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                entAreaDestino area =
                    (entAreaDestino)cboAreaDestino.SelectedItem;

                logProductoCarta.Instancia.RegistrarProducto(
                    txtNombre.Text,
                    txtCategoria.Text,
                    nudPrecio.Value,
                    area);

                MessageBox.Show(
                    "Producto registrado correctamente.",
                    "Carta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarControles();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar el producto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LimpiarControles()
        {
            txtNombre.Clear();
            txtCategoria.Clear();
            nudPrecio.Value = 0;
            cboAreaDestino.SelectedIndex = 0;
            txtNombre.Focus();
        }
    }
}
