using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlClima
{
    public partial class Form1 : Form
    {
        //Lista dianmcias para almacenar los registros del clima
        List<RegistroClima> listaClima = new List<RegistroClima> ();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //Boton para poder guardar registro del clima y guardarlo
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //Obtiene la fecha seleccionada en el dtp
            DateTime fecha = dtpFecha.Value.Date;
            double tempMax = double.Parse(txtTempMax.Text);
            double tempMin = double.Parse(txtTempMin.Text);

            RegistroClima nuevo = new RegistroClima(fecha, tempMax, tempMin);

            listaClima.Add(nuevo);

            //Actualiza el dgv para mostrar los registros 
            dgvClima.DataSource = null;
            dgvClima.DataSource = listaClima;

            MessageBox.Show("Registro agregado correctamente");
        }

        //Boton que permite modificar un registro seleccionado en dgv
        private void btnEditar_Click(object sender, EventArgs e)
        {
            int i = dgvClima.CurrentRow.Index;

            //Actualiza los datos del registro
            listaClima[i].Fecha = dtpFecha.Value.Date;
            listaClima[i].TempMax = double.Parse(txtTempMax.Text);
            listaClima[i].TempMin = double.Parse(txtTempMin.Text);

            dgvClima.Refresh();

            MessageBox.Show("Editado");
        }

        //Boton eliminar un registro 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int i = dgvClima.CurrentRow.Index;

            //Elimina el registro de la lista 
            listaClima.RemoveAt(i);

            //Actualiza la tabla 
            dgvClima.Refresh();
            MessageBox.Show("Elimando");
        }

        //Boton que calcula el promedio de temperaturas 
        private void btnPromedio_Click(object sender, EventArgs e)
        {
            //obtiene la fecha de inicio y fin seleccionadas
            DateTime inicio = dtpInicio.Value.Date;
            DateTime fin = dtpFin.Value.Date;

            double suma = 0;
            int contador = 0;

            foreach (RegistroClima r in listaClima)
            {
                if (r.Fecha >= inicio && r.Fecha <= fin)
                {
                    //calcula el promedio del dia 
                    double promedioDia = (r.TempMax + r.TempMin) / 2;
                    suma += promedioDia;
                    contador++;
                }
            }

            if (contador > 0)
            {
                //Calcula el promedio final
                double promedioFinal = suma / contador;
                lblResultado.Text = "Promedio: " + promedioFinal.ToString("F2");
            }
            else
            {
                lblResultado.Text = "No hay datos en ese rango";
            }
        }

        //Boton para mostrar todos los registros alamcenados en la lista 
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvClima.DataSource = null;
            dgvClima.DataSource = listaClima;
        }

        private void btnContarUmbral_Click(object sender, EventArgs e)
        {
            //Lee el umbral que escribio el usuario 
            double umbral = double.Parse(txtUmbral.Text);

            int contador = 0;

            //Recorre toda la lista
            foreach (RegistroClima r in listaClima)
            {
                if (r.TempMax > umbral)
                {
                    contador++;
                }

            }

            MessageBox.Show("Dias con temperatura mayor a " + umbral + ": " + contador);
        }

        //Boton para buscar un registro especifico segun la fecha seleccionada 
        private void btnBuscarFecha_Click(object sender, EventArgs e)
        {
            DateTime fechaBuscada = dtpBuscarFecha.Value.Date;

            //Recorre toda la lista de regsitros
            foreach (RegistroClima r in listaClima)
            {
                //Compara lasa fechas buscadas
                if(r.Fecha.Date == fechaBuscada)
                {
                    MessageBox.Show(
                        "Fecha: " + r.Fecha.ToShortDateString() +
                        "\nTemp Max: " + r.TempMax +
                        "\nTemp Min: " + r.TempMin
                        );
                    return;
                }
            }
            MessageBox.Show("No se encontró registro para esa fecha seleccionada.");
        }

        //Boton que genera un reporte del dia mas caluroso y el dia mas frio 
        private void btnReporte_Click(object sender, EventArgs e)
        {
            if (listaClima.Count == 0)
            {
                MessageBox.Show("No hay registros.");
                return;
            }

            RegistroClima diaCaluroso = listaClima[0];
            RegistroClima diaFrio = listaClima[0];

            foreach (RegistroClima r in listaClima)
            {
                //Encuentra el dia mas Caluroso
                if (r.TempMax > diaCaluroso.TempMax)
                {
                    diaCaluroso = r;
                }

                //Encuentra el dia mas frio 
                if (r.TempMin < diaFrio.TempMin)
                {
                    diaFrio = r;
                }
            }
            //Muestra el reporte en un label 
            lblReporte.Text =
                "Día más caluroso: " + diaCaluroso.Fecha.ToShortDateString() +
                " (" + diaCaluroso.TempMax + "°C)\n" +

                "Día más frío: " + diaFrio.Fecha.ToShortDateString() +
                " (" + diaFrio.TempMin + "°C)\n\n" +

                "Total registros: " + listaClima.Count;
        }
    }
}
