using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SP2Molina
{
    public partial class FrmPrincipal : Form
    {
        //Constantes para los calculos 
        
        private const float TIPO_A = 30;
        public const float TIPO_B = 34;
        const float COCINA = 1;
        const float HELADERA = 1.5f;
        const float TELEVISOR = 2;
        const float PORPERSONA = 1;
        public FrmPrincipal()
        {
            InitializeComponent();
        }


        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
           cmbTipo.Items.Clear();
            cmbTipo.Items.Add("A");
            cmbTipo.Items.Add("B");

            //esta accion provoca que se dispare el evento SelectedIndexChanged
            cmbTipo.SelectedIndex = 0;
            // se inicializa el txtDias en 1
            txtDias.Text = "1";
            //se inicializan los checkbox en false
            chkHeladeras.Checked = false;
            chkCocina.Checked = false;
            chkTelevisor.Checked = false;
            // en los radiobutton se asigna el que debe estar en true
            rbtEfectivo.Checked = true;
            // se inicializan los textbox y maskedtextbox en vacio
            txtNombre.Text = "";
            mskTelefono.Text = "";
            /// se inicializa el combobox de tarjetas
            cmbTarjetas.Items.Clear();
            cmbTarjetas.Items.Add("CardRed");
            cmbTarjetas.Items.Add("CardGreen");
            cmbTarjetas.Items.Add("CardBlue");
            //deshabilitar boton ACEPTAR
            btnAceptar.Enabled = false;
        }

        private void txtDias_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cuando suceda el evento SelectedIndexChanged del cmbTipo se debe actualizar 
            //elcmbPersonas
            int I = 0;
            //limpiar cmbPersonas
            cmbPersonas.Items.Clear();
            // si el tipo es A se cargan 1 a 4 personas

            if (cmbTipo.SelectedItem.ToString() == "A")
            {
                for (I = 1; I <= 4; I++)
                {
                    cmbPersonas.Items.Add(I.ToString());
                }
            }
            else // si el tipo es B se cargan 1 a 8 personas
            {
                for (I = 1; I <= 8; I++)
                {
                    cmbPersonas.Items.Add(I.ToString());
                }
            }
            //establecer como preeseleccionado el item 0 del combo
            cmbPersonas.SelectedIndex = 0;


        }

        private void rtbTarjeta_CheckedChanged(object sender, EventArgs e)
        {
            //se habilita el combo tarjeta y se muestra la primer tarjeta
            cmbTarjetas.Enabled = true;
            cmbTarjetas.SelectedIndex = 0;

        }

        private void rbtEfectivo_CheckedChanged(object sender, EventArgs e)
        {
            //se deshabilita el combo atrjeta y se limpia la seleccion
            cmbTarjetas.Enabled = false;
            cmbTarjetas.SelectedIndex = -1;
        }

        private void txtDias_TextChanged(object sender, EventArgs e)
        {
            //condiciones para habilitar el boton ACEPTAR
            if (txtDias.Text != "" && int.Parse(txtDias.Text) > 0 && cmbPersonas.SelectedIndex != -1 && (rbtEfectivo.Checked || rtbTarjeta.Checked) && (rbtEfectivo.Checked 
                || (rtbTarjeta.Checked && cmbTarjetas.SelectedIndex != -1)) && txtNombre.Text != "" && mskTelefono.MaskCompleted)
            {
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            //condiciones para habilitar el boton ACEPTAR
            if (txtDias.Text != "" && int.Parse(txtDias.Text) > 0 && cmbPersonas.SelectedIndex != -1 && (rbtEfectivo.Checked || rtbTarjeta.Checked) && (rbtEfectivo.Checked
                || (rtbTarjeta.Checked && cmbTarjetas.SelectedIndex != -1)) && txtNombre.Text != "" && mskTelefono.MaskCompleted)
            {
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

        private void mskTelefono_MaskChanged(object sender, EventArgs e)
        {
            //condiciones para habilitar el boton ACEPTAR
            if (txtDias.Text != "" && int.Parse(txtDias.Text) > 0 && cmbPersonas.SelectedIndex != -1 && (rbtEfectivo.Checked || rtbTarjeta.Checked) && (rbtEfectivo.Checked
                || (rtbTarjeta.Checked && cmbTarjetas.SelectedIndex != -1)) && txtNombre.Text != "" && mskTelefono.MaskCompleted)
            {
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            float preciobase;
            float Opcionales;
            float Recargo;
            float total;
            int dias;
            //obtener la cantidad de dias igresados
                        dias = int.Parse(txtDias.Text);
            //calcular el precio base
            if (cmbTipo.SelectedIndex == 0)
            {
                preciobase = TIPO_A;
            }
            else
            {
                preciobase = TIPO_B;
            }
            //Sumar al presio base el importe por persona
            preciobase = preciobase + (PORPERSONA * int.Parse(cmbPersonas.Text));
            //controlas los addicionales por las addiciones
            Opcionales = 0;
            if (chkCocina.Checked == true)
            {
                Opcionales = Opcionales + COCINA;
            }
            if (chkHeladeras.Checked == true)
            {
                Opcionales = Opcionales + HELADERA;
            }
            if (chkTelevisor.Checked == true)
            {
                Opcionales = Opcionales + TELEVISOR;
            }
            //determinar el total por la cantidad de dias
                        total = (preciobase + Opcionales) * dias;


            //Controlar forma de pago 
            if (rtbTarjeta.Checked == true)
            {
               if (cmbTarjetas.SelectedIndex == 0)
               {
                    Recargo = total * 10 / 100;
               }
               else 
               {
                    Recargo = total *20/100;
               }
               total = total + Recargo;

                //mostrar mensaje por pantalla
                MessageBox.Show("Total = " + total.ToString(), "Importe reserva", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                


            }

        }
    }
}
