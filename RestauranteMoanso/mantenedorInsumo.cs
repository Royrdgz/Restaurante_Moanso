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
    public partial class mantenedorInsumo : Form
    {
        public mantenedorInsumo()
        {
            InitializeComponent();
            Load += mantenedorInsumo_Load;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCerrar.Click += btnCerrar_Click;
            btnIngresarStock.Click += btnIngresarStock_Click;
        }
        private void mantenedorInsumo_Load(object sender, EventArgs e)
        {
            ConfigurarControles();
            CargarInsumos();
        }

        private void ConfigurarControles()
        {
            cboUnidadMedida.DropDownStyle = ComboBoxStyle.DropDownList;

            cboUnidadMedida.Items.Clear();
            cboUnidadMedida.Items.Add("kg");
            cboUnidadMedida.Items.Add("g");
            cboUnidadMedida.Items.Add("litro");
            cboUnidadMedida.Items.Add("ml");
            cboUnidadMedida.Items.Add("unidad");

            cboUnidadMedida.SelectedIndex = 0;

            dgvInsumos.ReadOnly = true;
            dgvInsumos.AllowUserToAddRows = false;
            dgvInsumos.MultiSelect = false;
            dgvInsumos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvInsumos.AutoGenerateColumns = true;
        }

        private void CargarInsumos()
        {
            var lista = logInsumo.Instancia.ListarInsumos()
                .Select(insumo => new
                {
                    Codigo = insumo.idInsumo,
                    Insumo = insumo.nombre,
                    Unidad = insumo.unidadMedida,
                    Existencia = logInsumo.Instancia
                        .ConsultarExistencia(insumo.idInsumo),
                    Activo = insumo.activo
                })
                .ToList();

            dgvInsumos.DataSource = null;
            dgvInsumos.DataSource = lista;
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

                logInsumo.Instancia.RegistrarInsumo(
                    txtNombre.Text,
                    cboUnidadMedida.SelectedItem.ToString(),
                    nudCantidadInicial.Value);

                MessageBox.Show(
                    "Insumo registrado correctamente.",
                    "Almacén",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtNombre.Clear();
                nudCantidadInicial.Value = 0;
                cboUnidadMedida.SelectedIndex = 0;
                txtNombre.Focus();

                CargarInsumos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar el insumo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mantenedorInsumo_Load_1(object sender, EventArgs e)
        {

        }
        private void btnIngresarStock_Click(object sender, EventArgs e)
        {
            if (dgvInsumos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un insumo de la lista.");
                return;
            }

            try
            {
                int idInsumo = Convert.ToInt32(
                    dgvInsumos.CurrentRow.Cells["Codigo"].Value);

                logInsumo.Instancia.IngresarStock(
                    idInsumo,
                    nudCantidadIngreso.Value);

                MessageBox.Show(
                    "Stock ingresado correctamente.",
                    "Almacén",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                nudCantidadIngreso.Value = 1;
                CargarInsumos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo ingresar el stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
