using System;

namespace GestorBibliotecaDigital
{
    public class Videojuego
    {
        // Atributos de la clase
        public int ID { get; set; }
        public string Titulo { get; set; }
        public string Plataforma { get; set; }
        public bool EsSuscripcion { get; set; }

        // Constructor para instanciar el objeto con integridad de datos
        public Videojuego(int id, string titulo, string plataforma, bool esSuscripcion)
        {
            this.ID = id;
            this.Titulo = titulo;
            this.Plataforma = plataforma;
            this.EsSuscripcion = esSuscripcion;
        }

        // Método que fomenta la reutilización, dando el formato de salida para listas o archivos
        public string FormatoLista()
        {
            string tipoAdquisicion = EsSuscripcion ? "Xbox Game Pass / Suscripción" : "Comprado Digital/Físico";
            return $"ID: {ID} | [{Plataforma}] {Titulo} | Tipo: {tipoAdquisicion}";
        }
    }
}