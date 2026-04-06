using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculo_salario
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        int empleado;
        string nombre;
        double salario_dia;
        double dia_trabajado;
        private bool validar()
        {
            //cuando no completa el campo
            if (string.IsNullOrWhiteSpace(txtempleado.Text)) //para EMPLEADO
            {
                MessageBox.Show("El campo \"Cantidad de empleados\" no puede estar vacío");
                txtempleado.Focus();
                return false;
            }
            //cuando no es numero, o es menor o igual a 0 (num negativo o 0)
            if (!int.TryParse(txtempleado.Text, out empleado) || empleado <= 0) //para EMPLEADO
            {  
                MessageBox.Show(
                    "Debe ingresar un número válido mayor a cero",
                    "ATENCION", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtempleado.Text = "";
                txtempleado.Focus();
                return false;
            }
            //cuando no completa el campo
            if (string.IsNullOrWhiteSpace(txtnombre.Text)) //para NOMBRE
            {
                MessageBox.Show("El campo \"Nombre\" no puede estar vacío");
                txtnombre.Focus();
                return false;
            }
            if(txtnombre.Text.Any(char.IsDigit)) //para NOMBRE
            {
                MessageBox.Show(
                    "El nombre no puede contener numeros",
                    "ERROR DE FORMATO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtnombre.Text = "";
                txtnombre.Focus();
                return false;
            }
            nombre = txtnombre.Text;
            //cuando no completa el campo
            if (string.IsNullOrWhiteSpace(txtsalariodia.Text)) //para SALARIO POR DIA
            {
                MessageBox.Show("El campo \"Salario por dia\" no puede estar vacío");
                txtsalariodia.Focus();
                return false;
            }
            //cuando no es numero, o es menor o igual a 0 (num negativo o 0)
            if (!double.TryParse(txtsalariodia.Text, out salario_dia) || salario_dia <= 0) //para SALARIO POR DIA
            {
                MessageBox.Show(
                    "Debe ingresar un número válido mayor a cero",
                    "ATENCION", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtsalariodia.Text = "";
                txtsalariodia.Focus();
                return false;
            }
            //cuando no completa el campo
            if (string.IsNullOrWhiteSpace(txtdiatrabajo.Text)) //para CANTIDAD DE DIAS TRABAJANDO
            {
                MessageBox.Show("El campo \"Cantidad de dias trabajados\" no puede estar vacío");
                txtdiatrabajo.Focus();
                return false;
            }
            //cuando no es numero, o es menor o igual a 0 (num negativo o 0)
            if (!double.TryParse(txtdiatrabajo.Text, out dia_trabajado) || dia_trabajado < 0) //para CANTIDAD DE DIAS TRABAJADOS
            {
                MessageBox.Show(
                    "Debe ingresar un número válido mayor a cero",
                    "ATENCION", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtdiatrabajo.Text = "";
                txtdiatrabajo.Focus();
                return false;
            }
            return true;
        }

        int contador_empleados = 0;
        double total_pagar = 0;
        private void btnaceptar_Click(object sender, EventArgs e)
        {
            if(validar() == false)
            {
                return;
            }
            if (double.TryParse(txtsalariodia.Text, out double salario_dia) &&
                int.TryParse(txtdiatrabajo.Text, out int dia_trabajo))
            {
                //calculos
                double salario_bruto = salario_dia * dia_trabajado;
                double IPS = salario_bruto * 0.09;   //0.09 es el descuento de IPS (9%) 
                double salario_neto = salario_bruto - IPS;
                txtsalarioneto.Text = salario_neto.ToString();
                contador_empleados++;

                string bruto = salario_bruto.ToString();
                string neto = salario_neto.ToString();
                string ips = IPS.ToString();

                // PadRight(15) significa que ocupe 15 espacios pase lo que pase
                btxresul.Items.Add(txtnombre.Text.PadRight(15) + "|" + bruto.PadRight(15) + "|" + ips.PadRight(15) + "|" + neto.PadRight(15));
                total_pagar += double.Parse(txtsalarioneto.Text);
                txttotal.Text = total_pagar.ToString();

                label8.Text = "Ingresando " + contador_empleados + "/" + empleado.ToString() + " empleados";

                // verificar si se ya se ingresaron todos los empleados
                if (contador_empleados == empleado)
                {
                    MessageBox.Show(
                        "Se ingresaron todos los empleados",
                        "ATENCIÓN", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtempleado.Clear();
                    txtnombre.Clear();
                    txtsalariodia.Clear();
                    txtdiatrabajo.Clear();
                    txtempleado.Focus();
                    contador_empleados = 0;
                    label8.Text = "";
                }
                else
                {
                    txtnombre.Clear();
                    txtsalariodia.Clear();
                    txtdiatrabajo.Clear();
                    txtnombre.Focus();
                }
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de salir de la aplicacion?",
                "CONFIRMACION", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btxresul.Items.Clear();

            contador_empleados = 0;
            total_pagar = 0;
            txttotal.Clear(); 
        }
    }
}
