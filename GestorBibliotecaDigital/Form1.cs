using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GestorBibliotecaDigital
{
    public partial class Form1 : Form
    {
        // Declaración de la Colección (Lista dinámica) que almacenará nuestros Objetos
        List<Videojuego> listaJuegos = new List<Videojuego>();

        public Form1()
        {
            InitializeComponent();
            cmbPlataforma.SelectedIndex = 0;
        }

        // Método centralizado para reutilización. Actualiza la lista visual y calcula estadísticas.
        private void ActualizarInterfaz()
        {
            lstBiblioteca.Items.Clear();

            // Recorremos la lista de objetos en memoria
            foreach (Videojuego juego in listaJuegos)
            {
                lstBiblioteca.Items.Add(juego.FormatoLista());
            }

            // Calculamos el total usando la lista dinámica
            lblEstadistica.Text = $"Juegos Totales en Memoria: {listaJuegos.Count}";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Captura de datos
                int id = Convert.ToInt32(txtID.Text);
                string titulo = txtTitulo.Text;
                string plataforma = cmbPlataforma.SelectedItem.ToString();
                bool esSuscripcion = chkSuscripcion.Checked;

                // 2. Creación / Instanciación del Objeto
                Videojuego nuevoJuego = new Videojuego(id, titulo, plataforma, esSuscripcion);

                // 3. Añadimos el objeto a nuestra Lista de memoria
                listaJuegos.Add(nuevoJuego);

                // 4. Llamamos al método reutilizable para sincronizar la pantalla
                ActualizarInterfaz();

                // Limpieza de campos rápida
                txtID.Clear();
                txtTitulo.Clear();
                chkSuscripcion.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Por favor, ingresa un ID numérico válido y llena todos los campos.", "Error");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verificamos que haya seleccionado un objeto de la lista visual
            if (lstBiblioteca.SelectedIndex != -1)
            {
                // Eliminamos el objeto de nuestra colección lógica (List<Videojuego>)
                listaJuegos.RemoveAt(lstBiblioteca.SelectedIndex);

                // Reutilizamos el método para actualizar la vista nuevamente
                ActualizarInterfaz();
            }
            else
            {
                MessageBox.Show("Selecciona un título de la biblioteca para eliminarlo.", "Aviso");
            }
        }
    }
}