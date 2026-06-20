using System;

namespace InventarioEquipos
{
    class Program
    {

        static void Main(string[] args)
        {

            Inventario inventario = new Inventario();

            inventario.CargarJSON();

            int opcion;

            //Menú interactivo que realizara una acción dependiendo de la opción seleccionada por el usuario y se repetirá hasta que el usuario seleccione la opción de salir "5"
            do
            {

                Console.WriteLine("\n===== INVENTARIO DE EQUIPOS =====");
                Console.WriteLine("1. Registrar Laptop");
                Console.WriteLine("2. Registrar Celular");
                Console.WriteLine("3. Mostrar equipos");
                Console.WriteLine("4. Guardar");
                Console.WriteLine("5. Editar precio");
                Console.WriteLine("6. Salir");

                Console.Write("Seleccione: ");
                opcion = int.Parse(Console.ReadLine() ?? "");

                switch (opcion)
                {

                    case 1:

                        Laptop laptop = new Laptop();

                        Console.Write("Marca: ");
                        laptop.Marca = Console.ReadLine() ?? "";


                        Console.Write("Modelo: ");
                        laptop.Modelo = Console.ReadLine() ?? ""; ;


                        Console.Write("Procesador: ");
                        laptop.Procesador = Console.ReadLine() ?? ""; ;


                        Console.Write("RAM: ");
                        laptop.MemoriaRam = int.Parse(Console.ReadLine() ?? "0");

                        inventario.AgregarEquipo(laptop);

                        break;

                    case 2:


                        Celular celular = new Celular();


                        Console.Write("Marca: ");
                        celular.Marca = Console.ReadLine() ?? "";


                        Console.Write("Modelo: ");
                        celular.Modelo = Console.ReadLine() ?? ""; ;


                        Console.Write("Sistema Operativo: ");
                        celular.SistemaOperativo = Console.ReadLine() ?? ""; ;

                        //Un try-catch por si el usuario ingresa un valor no numérico
                        Console.Write("Bateria: ");
                        try
                        {

                            Console.Write("Capacidad de batería (solo número): ");

                            celular.CapacidadBateria = int.Parse(
                                Console.ReadLine() ?? "0");

                        }
                        catch (BateriaException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine(
                                "Error: No escriba unidades mAh, solo números."
                            );
                        }


                        inventario.AgregarEquipo(celular);


                        break;

                    case 3:

                        inventario.MostrarEquipos();

                        break;

                    case 4:

                        inventario.GuardarJSON();

                        break;

                    case 5:

                        Console.Write("Ingrese ID del equipo: ");
                        int id = int.Parse(Console.ReadLine() ?? "0");


                        Console.Write("Nuevo precio: ");
                        decimal precio = decimal.Parse(Console.ReadLine() ?? "0");


                        inventario.EditarPrecio(id, precio);

                        break;

                    case 6:

                        Console.WriteLine("Programa finalizado.");

                        break;

                    default:

                        Console.WriteLine("Opción inválida.");

                        break;

                }

            } while (opcion != 6);
        }
    }
}