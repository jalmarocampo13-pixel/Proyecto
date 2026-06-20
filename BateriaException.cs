using System;

namespace InventarioEquipos
{
    // Excepción personalizada para validar la batería
    public class BateriaException : Exception
    {
        public BateriaException(string mensaje) : base(mensaje)
        {

        }
    }
}