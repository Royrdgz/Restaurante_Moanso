using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestauranteMoanso
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnCliente_Click(object sender, EventArgs e)
        {

        }

        private void btnAdministrarMesas_Click(object sender, EventArgs e)
        {
            using (mantenedorMesa formulario = new mantenedorMesa())
            {
                formulario.ShowDialog();
            }
        }

        private void btnColaEspera_Click(object sender, EventArgs e)
        {
            using (frmColaEspera formulario = new frmColaEspera())
            {
                formulario.ShowDialog();
            }
        }

        private void btnMantProductos_Click(object sender, EventArgs e)
        {
            using (MantenedorProductoCarta formulario = new MantenedorProductoCarta())
            {
                formulario.ShowDialog();
            }
        }

        private void btnRegistrarPedido_Click(object sender, EventArgs e)
        {
            using (RegistrarPedido formulario = new RegistrarPedido())
            {
                formulario.ShowDialog();
            }
        }

        private void btnCocina_Click(object sender, EventArgs e)
        {
            using (PantallaCocina formulario = new PantallaCocina())
            {
                formulario.ShowDialog();
            }
        }

        private void btnInsumos_Click(object sender, EventArgs e)
        {
            using (mantenedorInsumo formulario = new mantenedorInsumo())
            {
                formulario.ShowDialog();
            }
        }

        private void btnSolicitarInsumos_Click(object sender, EventArgs e)
        {
            using (SolicitudInsumos formulario = new SolicitudInsumos())
            {
                formulario.ShowDialog();
            }
        }

        private void btnDespachoAlmacen_Click(object sender, EventArgs e)
        {
            using (DespachoAlmacen formulario = new DespachoAlmacen())
            {
                formulario.ShowDialog();
            }
        }

        private void btnAreaCocina_Click(object sender, EventArgs e)
        {
            using (mantenedorAreaCocina formulario = new mantenedorAreaCocina())
            {
                formulario.ShowDialog();
            }
        }

        private void btnOrganizarPedidos_Click(object sender, EventArgs e)
        {
            using (OrganizarPedidos formulario = new OrganizarPedidos())
            {
                formulario.ShowDialog();
            }
        }

        private void btnEntregarPedido_Click(object sender, EventArgs e)
        {
            using (EntregarPedido formulario = new EntregarPedido())
            {
                formulario.ShowDialog();
            }
        }

        private void btnMantenedorReceta_Click(object sender, EventArgs e)
        {
            using (mantenedorReceta formulario = new mantenedorReceta())
            {
                formulario.ShowDialog();
            }
        }

        private void btnExistencias_Click(object sender, EventArgs e)
        {
            using (frmExistenciaCocina formulario = new frmExistenciaCocina())
            {
                formulario.ShowDialog();
            }
        }

        private void btnPreparaciones_Click(object sender, EventArgs e)
        {
            using (mantenedorPreparacion formulario = new mantenedorPreparacion())
            {
                formulario.ShowDialog();
            }
        }

        private void btnPreparacionReceta_Click(object sender, EventArgs e)
        {
            using (mantenedorRecetaPreparacion formulario = new mantenedorRecetaPreparacion())
            {
                formulario.ShowDialog();
            }
        }

        private void btnRegistrarProduccion_Click(object sender, EventArgs e)
        {
            using (RegistrarProduccion formulario = new RegistrarProduccion())
            {
                formulario.ShowDialog();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (mantenedorBebidaPreparada formulario =
    new mantenedorBebidaPreparada())
            {
                formulario.ShowDialog();
            }
        }

        private void btnGestionarPedido_Click(object sender, EventArgs e)
        {
            using (GestionPedido formulario = new GestionPedido())
            {
                formulario.ShowDialog();
            }
        }

        private void btnCobrarCuenta_Click(object sender, EventArgs e)
        {
            using (CobrarCuenta formulario = new CobrarCuenta())
            {
                formulario.ShowDialog();
            }
        }
    }
}
