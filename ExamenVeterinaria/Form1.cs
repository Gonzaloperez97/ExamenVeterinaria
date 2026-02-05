using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamenVeterinaria
{
    public partial class Form1 : Form
    {
        // 1. EL MOLDE
        struct Mascota
        {
            public string Nombre;
            public string Especie;
            public int Edad;
            public DateTime fecha;
        }
        // 2. EL ALMACEN 
        Mascota[] ListaMascotas = new Mascota[100];
        int contador = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {

            // 1. Crear la variable auxiliar (la carpeta vacía)
            Mascota aux;

            // 2. Llenar la carpeta con lo que hay en la pantalla
            aux.Nombre = txtNombre.Text;
            aux.Especie = cmbEspecie.Text; // O cmbEspecie.SelectedItem.ToString();
            aux.Edad = (int)numEdad.Value;
            aux.fecha = DateTime.Now; // Usamos la fecha actual para simplificar

            // 3. Guardar en el estante (usando tu variable con L mayúscula)
            ListaMascotas[contador] = aux;

            // 4. Sumar 1 al contador para la próxima
            contador++;

            // Opcional: Avisar que salió todo bien
            MessageBox.Show("Mascota registrada con éxito!");

            txtNombre.Text = "";            // Borra el texto escrito
            cmbEspecie.SelectedIndex = -1;  // Deselecciona cualquier ítem del combo
            numEdad.Value = 0;              // Vuelve el número a cero

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            // 1. Limpiamos la grilla para que no se peguen los datos viejos
            dgvMascotas.Rows.Clear();

            // Si la grilla no tiene columnas todavía, las creamos por código (opcional)
            if (dgvMascotas.ColumnCount == 0)
            {
                dgvMascotas.Columns.Add("ColNombre", "Nombre");
                dgvMascotas.Columns.Add("ColEspecie", "Especie");
                dgvMascotas.Columns.Add("ColEdad", "Edad");
            }

            // 2. El FOR (el supervisor que recorre el estante)
            for (int i = 0; i < contador; i++)
            {
                // 3. Agregamos la fila con los datos de la mascota en la posición i
                dgvMascotas.Rows.Add(ListaMascotas[i].Nombre, ListaMascotas[i].Especie, ListaMascotas[i].Edad);
            }
        }

        private void btnSoloGatos_Click(object sender, EventArgs e)
        {
            dgvMascotas.Rows.Clear();

            for (int i = 0; i < contador; i++)
            {
                // El FILTRO: Solo si la especie es Gato, lo mostramos
                if (ListaMascotas[i].Especie == "Gato")
                {
                    dgvMascotas.Rows.Add(ListaMascotas[i].Nombre, ListaMascotas[i].Especie, ListaMascotas[i].Edad);
                }
            }
        }

        private void btnMayores_Click(object sender, EventArgs e)
        {
            dgvMascotas.Rows.Clear();

            for (int i = 0; i < contador; i++)
            {
                // El FILTRO de valor: Cambiamos el texto por una comparación matemática
                if (ListaMascotas[i].Edad > 5)
                {
                    dgvMascotas.Rows.Add(ListaMascotas[i].Nombre, ListaMascotas[i].Especie, ListaMascotas[i].Edad);
                }
            }
        }
    }
}
