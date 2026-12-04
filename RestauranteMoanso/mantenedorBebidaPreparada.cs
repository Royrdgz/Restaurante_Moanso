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
    public partial class mantenedorBebidaPreparada : Form
    {
        public mantenedorBebidaPreparada()
        {
            InitializeComponent();
            Load += mantenedorBebidaPreparada_Load;
            btnRegistrarPresentacion.Click += btnRegistrarPresentacion_Click;
            btnVincularBebida.Click += btnVincularBebida_Click;
            btnRegistrarPrecio.Click += btnRegistrarPrecio_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void mantenedorBebidaPreparada_Load(
            object sender,
            EventArgs e)
        {
            ConfigurarControles();
            ActualizarDatos();
        }

        private void ConfigurarControles()
        {
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPreparacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBebida.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPresentacion.DropDownStyle = ComboBoxStyle.DropDownList;

            ConfigurarGrilla(dgvPresentaciones);
            ConfigurarGrilla(dgvBebidas);
            ConfigurarGrilla(dgvPrecios);
        }

        private void ConfigurarGrilla(DataGridView grilla)
        {
            grilla.ReadOnly = true;
            grilla.AllowUserToAddRows = false;
            grilla.MultiSelect = false;
            grilla.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            grilla.AutoGenerateColumns = true;
        }

        private void ActualizarDatos()
        {
            CargarProductos();
            CargarPreparaciones();
            CargarPresentaciones();
            CargarBebidas();
            CargarPrecios();
        }

        private void CargarProductos()
        {
            cboProducto.DataSource = logProductoCarta.Instancia
                .ListarProductos()
                .Where(x => x.areaDestino == entAreaDestino.Bebidas)
                .ToList();

            cboProducto.DisplayMember = "nombre";
            cboProducto.ValueMember = "idProductoCarta";
        }

        private void CargarPreparaciones()
        {
            cboPreparacion.DataSource = logPreparacion.Instancia
                .ListarPreparaciones()
                .Where(x => x.activa &&
                    string.Equals(
                        x.unidadMedida,
                        "ml",
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            cboPreparacion.DisplayMember = "nombre";
            cboPreparacion.ValueMember = "idPreparacion";
        }

        private void CargarPresentaciones()
        {
            var presentaciones = logBebidaPreparada.Instancia
                .ListarPresentaciones();

            dgvPresentaciones.DataSource = null;
            dgvPresentaciones.DataSource = presentaciones
                .Select(x => new
                {
                    Presentacion = x.nombre,
                    VolumenMl = x.volumenMl,
                    Activa = x.activa
                })
                .ToList();

            cboPresentacion.DataSource = presentaciones
                .Where(x => x.activa)
                .ToList();

            cboPresentacion.DisplayMember = "nombre";
            cboPresentacion.ValueMember = "idPresentacionBebida";
        }

        private void CargarBebidas()
        {
            var bebidas = logBebidaPreparada.Instancia.ListarBebidas();
            var productos = logProductoCarta.Instancia.ListarProductos();
            var preparaciones = logPreparacion.Instancia.ListarPreparaciones();

            var filas = (
                from bebida in bebidas
                join producto in productos
                    on bebida.idProductoCarta equals producto.idProductoCarta
                join preparacion in preparaciones
                    on bebida.idPreparacion equals preparacion.idPreparacion
                select new
                {
                    Id = bebida.idBebidaPreparada,
                    Producto = producto.nombre,
                    Preparacion = preparacion.nombre
                }
            ).ToList();

            dgvBebidas.DataSource = null;
            dgvBebidas.DataSource = filas;

            if (dgvBebidas.Columns["Id"] != null)
                dgvBebidas.Columns["Id"].Visible = false;

            cboBebida.DataSource = filas.ToList();
            cboBebida.DisplayMember = "Producto";
            cboBebida.ValueMember = "Id";
        }

        private void CargarPrecios()
        {
            var precios = logBebidaPreparada.Instancia.ListarPrecios();
            var bebidas = logBebidaPreparada.Instancia.ListarBebidas();
            var presentaciones = logBebidaPreparada.Instancia
                .ListarPresentaciones();
            var productos = logProductoCarta.Instancia.ListarProductos();

            var filas = (
                from precio in precios
                join bebida in bebidas
                    on precio.idBebidaPreparada equals bebida.idBebidaPreparada
                join producto in productos
                    on bebida.idProductoCarta equals producto.idProductoCarta
                join presentacion in presentaciones
                    on precio.idPresentacionBebida
                    equals presentacion.idPresentacionBebida
                select new
                {
                    Bebida = producto.nombre,
                    Presentacion = presentacion.nombre,
                    VolumenMl = presentacion.volumenMl,
                    Precio = precio.precio,
                    Activo = precio.activa
                }
            ).ToList();

            dgvPrecios.DataSource = null;
            dgvPrecios.DataSource = filas;
        }

        private void btnRegistrarPresentacion_Click(object sender, EventArgs e)
        {
            try
            {
                logBebidaPreparada.Instancia.RegistrarPresentacion(
                    txtNombrePresentacion.Text,
                    nudVolumenMl.Value);

                MessageBox.Show("Presentación registrada correctamente.");

                txtNombrePresentacion.Clear();
                CargarPresentaciones();
                CargarPrecios();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void btnVincularBebida_Click(object sender, EventArgs e)
        {
            entProductoCarta producto =
                cboProducto.SelectedItem as entProductoCarta;

            entPreparacion preparacion =
                cboPreparacion.SelectedItem as entPreparacion;

            if (producto == null || preparacion == null)
            {
                MessageBox.Show(
                    "Seleccione un producto y una preparación en ml.");
                return;
            }

            try
            {
                logBebidaPreparada.Instancia.VincularBebida(
                    producto.idProductoCarta,
                    preparacion.idPreparacion);

                MessageBox.Show("Bebida vinculada correctamente.");

                CargarBebidas();
                CargarPrecios();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void btnRegistrarPrecio_Click(object sender, EventArgs e)
        {
            if (!(cboBebida.SelectedValue is int) ||
                !(cboPresentacion.SelectedValue is int))
            {
                MessageBox.Show(
                    "Seleccione una bebida y una presentación.");
                return;
            }

            try
            {
                int idBebida = (int)cboBebida.SelectedValue;
                int idPresentacion = (int)cboPresentacion.SelectedValue;

                logBebidaPreparada.Instancia.RegistrarPrecio(
                    idBebida,
                    idPresentacion,
                    nudPrecio.Value);

                MessageBox.Show("Precio registrado correctamente.");

                CargarPrecios();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void MostrarError(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Bebidas preparadas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
