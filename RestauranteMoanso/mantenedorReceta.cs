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
    public partial class mantenedorReceta : Form
    {
        private readonly List<entDetalleReceta> detalles =
            new List<entDetalleReceta>();
        private readonly List<entPreparacionReceta> preparacionesReceta =
    new List<entPreparacionReceta>();
        public mantenedorReceta()
        {
            InitializeComponent();
            Load += mantenedorReceta_Load;
            cboInsumo.SelectedIndexChanged += cboInsumo_SelectedIndexChanged;
            btnAgregarPreparacion.Click += btnAgregar_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCerrar.Click += btnCerrar_Click;
            cboPreparacion.SelectedIndexChanged +=
    cboPreparacion_SelectedIndexChanged;

            btnAgregarPreparacion.Click += btnAgregarPreparacion_Click;
            btnQuitarPreparacion.Click += btnQuitarPreparacion_Click;
        }
        private void mantenedorReceta_Load(object sender, EventArgs e)
        {
            ConfigurarControles();
            CargarProductos();
            CargarInsumos();
            MostrarDetalles();
        }

        private void ConfigurarControles()
        {
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboInsumo.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvDetalles.ReadOnly = true;
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.MultiSelect = false;
            dgvDetalles.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.AutoGenerateColumns = true;
        }

        private void CargarProductos()
        {
            cboProducto.DataSource =
                logProductoCarta.Instancia.ListarProductos();

            cboProducto.DisplayMember = "nombre";
            cboProducto.ValueMember = "idProductoCarta";
        }

        private void CargarInsumos()
        {
            cboInsumo.DataSource = logInsumo.Instancia
                .ListarInsumos()
                .Where(x => x.activo)
                .ToList();

            cboInsumo.DisplayMember = "nombre";
            cboInsumo.ValueMember = "idInsumo";

            MostrarUnidad();
        }

        private void cboInsumo_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            MostrarUnidad();
        }

        private void MostrarUnidad()
        {
            entInsumo insumo = cboInsumo.SelectedItem as entInsumo;

            lblUnidadMedida.Text = insumo == null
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
                    "Quítelo si desea ingresar otra cantidad.");
                return;
            }

            detalles.Add(new entDetalleReceta
            {
                idInsumo = insumo.idInsumo,
                cantidadNecesaria = nudCantidad.Value
            });

            MostrarDetalles();
            nudCantidad.Value = nudCantidad.Minimum;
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

            entDetalleReceta detalle = detalles
                .FirstOrDefault(x => x.idInsumo == idInsumo);

            if (detalle != null)
            {
                detalles.Remove(detalle);
                MostrarDetalles();
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            entProductoCarta producto =
                cboProducto.SelectedItem as entProductoCarta;

            if (producto == null)
            {
                MessageBox.Show("Seleccione un producto de la carta.");
                return;
            }

            try
            {
                entReceta receta = logReceta.Instancia.RegistrarRecetaCompleta(
                 producto.idProductoCarta,
                nudRendimiento.Value,
                detalles,
                preparacionesReceta);

                MessageBox.Show(
                    "Receta " + receta.idReceta +
                    " registrada correctamente.",
                    "Recetas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                detalles.Clear();
                MostrarDetalles();
                preparacionesReceta.Clear();
                MostrarPreparaciones();
                nudCantidadPreparacion.Value = 1;

                nudRendimiento.Value = 1;
                nudCantidad.Value = nudCantidad.Minimum;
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
        private void ConfigurarPreparaciones()
        {
            cboPreparacion.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvPreparaciones.ReadOnly = true;
            dgvPreparaciones.AllowUserToAddRows = false;
            dgvPreparaciones.MultiSelect = false;
            dgvPreparaciones.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPreparaciones.AutoGenerateColumns = true;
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

        private void cboPreparacion_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            MostrarUnidadPreparacion();
        }

        private void MostrarUnidadPreparacion()
        {
            entPreparacion preparacion =
                cboPreparacion.SelectedItem as entPreparacion;

            lblUnidadPreparacion.Text = preparacion == null
                ? "Unidad: --"
                : "Unidad: " + preparacion.unidadMedida;
        }

        private void btnAgregarPreparacion_Click(object sender, EventArgs e)
        {
            entPreparacion preparacion =
                cboPreparacion.SelectedItem as entPreparacion;

            if (preparacion == null)
            {
                MessageBox.Show("Seleccione una preparación.");
                return;
            }

            if (preparacionesReceta.Any(
                x => x.idPreparacion == preparacion.idPreparacion))
            {
                MessageBox.Show(
                    "La preparación ya está en la receta. " +
                    "Quítela y agréguela nuevamente para cambiar la cantidad.");
                return;
            }

            preparacionesReceta.Add(new entPreparacionReceta
            {
                idPreparacion = preparacion.idPreparacion,
                cantidadNecesaria = nudCantidadPreparacion.Value
            });

            MostrarPreparaciones();
            nudCantidadPreparacion.Value = 1;
        }

        private void MostrarPreparaciones()
        {
            var preparaciones = logPreparacion.Instancia.ListarPreparaciones();

            var filas = (
                from detalle in preparacionesReceta
                join preparacion in preparaciones
                    on detalle.idPreparacion equals preparacion.idPreparacion
                select new
                {
                    IdPreparacion = preparacion.idPreparacion,
                    Preparacion = preparacion.nombre,
                    Cantidad = detalle.cantidadNecesaria,
                    Unidad = preparacion.unidadMedida
                }
            ).ToList();

            dgvPreparaciones.DataSource = null;
            dgvPreparaciones.DataSource = filas;

            if (dgvPreparaciones.Columns["IdPreparacion"] != null)
                dgvPreparaciones.Columns["IdPreparacion"].Visible = false;
        }

        private void btnQuitarPreparacion_Click(object sender, EventArgs e)
        {
            if (dgvPreparaciones.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una preparación del detalle.");
                return;
            }

            int idPreparacion = Convert.ToInt32(
                dgvPreparaciones.CurrentRow.Cells["IdPreparacion"].Value);

            entPreparacionReceta detalle = preparacionesReceta
                .FirstOrDefault(x => x.idPreparacion == idPreparacion);

            if (detalle != null)
            {
                preparacionesReceta.Remove(detalle);
                MostrarPreparaciones();
            }
        }
    }
}
