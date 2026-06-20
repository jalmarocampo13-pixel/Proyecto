namespace InventarioEquipos
{
    // Clase base que representa cualquier equipo del inventario
    public class Equipo
    {
        // Encapsulamiento
        private int id;
        private string marca = "";
        private string modelo = "";
        private string numeroSerie = "";
        private decimal precio;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }

        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }

        public string NumeroSerie
        {
            get { return numeroSerie; }
            set { numeroSerie = value; }
        }

        public decimal Precio
        {
            get { return precio; }
            set { precio = value; }
        }

        // Registra el equipo (Simulado por ahora)
        public void Registrar()
        {
            Console.WriteLine("Equipo registrado correctamente.");
        }

        // Actualiza información del equipo
        public void Actualizar()
        {
            Console.WriteLine("Equipo actualizado.");
        }

        // Muestra información básica del equipo
        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Serie: {NumeroSerie}");
            Console.WriteLine($"Precio: ${Precio}");
        }
    }
}