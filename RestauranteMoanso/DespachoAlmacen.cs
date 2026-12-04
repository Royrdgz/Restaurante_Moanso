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
    public partial class DespachoAlmacen : Form
    {
        public DespachoAlmacen()
        {
            InitializeComponent();
            Load += frmDespachoAlmacen_Load;
            cboSolicitud.SelectedIndexChanged +=
                cboSolicitud_SelectedIndexChanged;
            btnActualizar.Click += btnActualizar_Click;
            btnDespachar.Click += btnDespachar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void frmDespachoAlmacen_Load(object sender, EventArgs e)
        {
            ConfigurarControles();
            CargarSolicitudes();
        }

        private void ConfigurarControles()
        {
            cboSolicitud.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvDetalleDespacho.ReadOnly = true;
            dgvDetalleDespacho.AllowUserToAddRows = false;
            dgvDetalleDespacho.MultiSelect = false;
            dgvDetalleDespacho.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleDespacho.AutoGenerateColumns = true;
        }

        private void CargarSolicitudes()
        {
            var solicitudes = logSolicitudInsumos.Instancia
                .ListarSolicitudes()
                .Where(x => x.estado == entEstadoSolicitudInsumos.Registrada)
                .Select(x => new
                {
                    Id = x.idSolicitudInsumos,
                    Descripcion = "Solicitud " + x.idSolicitudInsumos +
                        " | " + x.fechaHoraRegistro.ToString("dd/MM/yyyy HH:mm") +
                        (x.idPedido.HasValue
                            ? " | Pedido " + x.idPedido.Value
                            : " | General")
                })
                .ToList();

            cboSolicitud.DataSource = null;
            cboSolicitud.DisplayMember = "Descripcion";
            cboSolicitud.ValueMember = "Id";
            cboSolicitud.DataSource = solicitudes;

            MostrarDetalle();
        }

        private void cboSolicitud_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            MostrarDetalle();
        }

        private void MostrarDetalle()
        {
            if (cboSolicitud.SelectedValue == null ||
                !(cboSolicitud.SelectedValue is int))
            {
                dgvDetalleDespacho.DataSource = null;
                return;
            }

            int idSolicitud = (int)cboSolicitud.SelectedValue;

            entSolicitudInsumos solicitud = logSolicitudInsumos.Instancia
                .ListarSolicitudes()
                .FirstOrDefault(x => x.idSolicitudInsumos == idSolicitud);

            if (solicitud == null)
            {
                dgvDetalleDespacho.DataSource = null;
                return;
            }

            List<entInsumo> insumos = logInsumo.Instancia.ListarInsumos();

            var filas = (
                from detalle in solicitud.detalles
                join insumo in insumos
                    on detalle.idInsumo equals insumo.idInsumo
                let disponible = logInsumo.Instancia
                    .ConsultarExistencia(insumo.idInsumo)
                select new
                {
                    Insumo = insumo.nombre,
                    Solicitado = detalle.cantidadSolicitada,
                    Disponible = disponible,
                    ADespachar = Math.Min(
                        detalle.cantidadSolicitada,
                        disponible),
                    Unidad = insumo.unidadMedida
                }
            ).ToList();

            dgvDetalleDespacho.DataSource = null;
            dgvDetalleDespacho.DataSource = filas;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarSolicitudes();
        }

        private void btnDespachar_Click(object sender, EventArgs e)
        {
            if (cboSolicitud.SelectedValue == null ||
                !(cboSolicitud.SelectedValue is int))
            {
                MessageBox.Show("Seleccione una solicitud registrada.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "Se despachará lo disponible hasta la cantidad solicitada. " +
                "La solicitud quedará cerrada. ¿Desea continuar?",
                "Confirmar despacho",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                int idSolicitud = (int)cboSolicitud.SelectedValue;

                entDespachoAlmacen despacho =
                    logDespachoAlmacen.Instancia.DespacharSolicitud(
                        idSolicitud,
                        Convert.ToInt32(nudIdEmpleado.Value),
                        txtObservacion.Text);

                entSolicitudInsumos solicitud = logSolicitudInsumos.Instancia
                    .ListarSolicitudes()
                    .First(x => x.idSolicitudInsumos == idSolicitud);

                MessageBox.Show(
                    "Despacho " + despacho.idDespachoAlmacen +
                    " registrado.\nEstado: " + solicitud.estado,
                    "Almacén",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtObservacion.Clear();
                CargarSolicitudes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar el despacho",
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

