namespace InventarioEquipos
{
    // Laptop hereda de Equipo
    public class Laptop : Equipo
    {
        // Características propias de una laptop
        private int memoriaRam;
        private string procesador = "";

        public int MemoriaRam
        {
            get { return memoriaRam; }
            set { memoriaRam = value; }
        }

        public string Procesador
        {
            get { return procesador; }
            set { procesador = value; }
        }

        // Sobrescribe el método para mostrar más información
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();

            Console.WriteLine($"RAM: {MemoriaRam} GB");
            Console.WriteLine($"Procesador: {Procesador}");
        }
    }
}