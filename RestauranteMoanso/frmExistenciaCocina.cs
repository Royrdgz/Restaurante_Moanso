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
    public partial class frmExistenciaCocina : Form
    {
        public frmExistenciaCocina()
        {
            InitializeComponent();
            Load += frmExistenciasCocina_Load;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }
        private void frmExistenciasCocina_Load(object sender, EventArgs e)
        {
            dgvExistencias.ReadOnly = true;
            dgvExistencias.AllowUserToAddRows = false;
            dgvExistencias.MultiSelect = false;
            dgvExistencias.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvExistencias.AutoGenerateColumns = true;

            CargarExistencias();
        }

        private void CargarExistencias()
        {
            var insumos = logInsumo.Instancia.ListarInsumos();
            var existencias = logExistenciaCocina.Instancia
                .ListarExistencias();

            var filas = (
                from existencia in existencias
                join insumo in insumos
                    on existencia.idInsumo equals insumo.idInsumo
                orderby insumo.nombre
                select new
                {
                    Insumo = insumo.nombre,
                    Cantidad = existencia.cantidadDisponible,
                    Unidad = insumo.unidadMedida
                }
            ).ToList();

            dgvExistencias.DataSource = null;
            dgvExistencias.DataSource = filas;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarExistencias();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
