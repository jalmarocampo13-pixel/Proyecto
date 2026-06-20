using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;

namespace InventarioEquipos
{
    public class Inventario
    {

        // Colección de equipos
        private List<Equipo> equipos = new List<Equipo>();

        // Generador de ID automático
        private int siguienteId = 1;


        // Agregar equipos al inventario
        public void AgregarEquipo(Equipo equipo)
        {
            equipo.Id = siguienteId;

            siguienteId++;

            equipos.Add(equipo);

            Console.WriteLine($"Equipo agregado con ID: {equipo.Id}");
        }



        // Mostrar equipos registrados
        public void MostrarEquipos()
        {
            if (equipos.Count == 0)
            {
                Console.WriteLine("No hay equipos registrados.");
                return;
            }


            foreach (Equipo equipo in equipos)
            {
                Console.WriteLine("------------------");
                equipo.MostrarInformacion();
            }
        }



        // Guardar inventario en JSON
        public void GuardarJSON()
        {

            string json = JsonSerializer.Serialize(
                equipos,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });


            File.WriteAllText("inventario.json", json);


            Console.WriteLine("Inventario guardado correctamente.");
        }



        // Cargar inventario desde JSON
        public void CargarJSON()
        {

            if (File.Exists("inventario.json"))
            {

                string json = File.ReadAllText("inventario.json");


                equipos = JsonSerializer.Deserialize<List<Equipo>>(json)
                          ?? new List<Equipo>();


                Console.WriteLine("Inventario cargado correctamente.");

            }

        }

        // Editar precio de un equipo existente
        public void EditarPrecio(int id, decimal nuevoPrecio)
        {
            foreach (Equipo equipo in equipos)
            {
                if (equipo.Id == id)
                {
                    equipo.Precio = nuevoPrecio;

                    Console.WriteLine("Precio actualizado correctamente.");
                    return;
                }
            }


            Console.WriteLine("No se encontró un equipo con ese ID.");
        }

    }
}