namespace InventarioEquipos
{
    // Celular también hereda de Equipo
    public class Celular : Equipo
    {
        // Atributos propios
        private string sistemaOperativo = "";
        private int capacidadBateria;

        public string SistemaOperativo
        {
            get { return sistemaOperativo; }
            set { sistemaOperativo = value; }
        }

        public int CapacidadBateria
        {
            get
            {
                return capacidadBateria;
            }

            set
            {
                if (value <= 0)
                {
                    throw new BateriaException(
                        "La capacidad de batería debe ser un valor válido en mAh sin escribir la unidad."
                    );
                }

                capacidadBateria = value;
            }
        }

        // Muestra información del celular
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();

            Console.WriteLine($"Sistema Operativo: {SistemaOperativo}");
            Console.WriteLine($"Batería: {CapacidadBateria} mAh");
        }
    }
}