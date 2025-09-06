using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {


        try
        {
            using (var context = new FutbolContext())
            {
                context.Database.EnsureCreated();
                
                bool salir = false;
                while (!salir)
                {
                    MostrarMenu();
                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            CrearFutbolista(context);
                            break;
                        case "2":
                            ConsultarTodosFutbolistas(context);
                            break;
                        case "3":
                            ConsultarFutbolistaPorId(context);
                            break;
                        case "4":
                            ModificarFutbolista(context);
                            break;
                        case "5":
                            EliminarFutbolista(context);
                            break;
                        case "6":
                            salir = true;
                            Console.WriteLine("¡Hasta luego!");
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Intente de nuevo.");
                            break;
                    }

                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error de conexión: {ex.Message}");
            Console.WriteLine("Verifique que:");
            Console.WriteLine("1. SQL Server esté ejecutándose");
            Console.WriteLine("2. El nombre del servidor sea correcto");
            Console.WriteLine("3. La instancia SQLEXPRESS exista");
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("=== SISTEMA DE GESTIÓN DE FUTBOLISTAS ===");
        Console.WriteLine("1. Crear Futbolista");
        Console.WriteLine("2. Consultar todos los Futbolistas");
        Console.WriteLine("3. Consultar Futbolista por ID");
        Console.WriteLine("4. Modificar Futbolista");
        Console.WriteLine("5. Eliminar Futbolista");
        Console.WriteLine("6. Salir");
        Console.Write("Seleccione una opción: ");
    }

    static void CrearFutbolista(FutbolContext context)
    {
        Console.Clear();
        Console.WriteLine("=== CREAR NUEVO FUTBOLISTA ===");

        try
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Fecha de Nacimiento (yyyy-mm-dd): ");
            DateTime fechaNacimiento = DateTime.Parse(Console.ReadLine());

            Console.Write("Posición: ");
            string posicion = Console.ReadLine();

            Console.Write("Equipo Actual: ");
            string equipo = Console.ReadLine();

            Console.Write("Altura (metros): ");
            decimal altura = decimal.Parse(Console.ReadLine());

            Console.Write("Peso (kg): ");
            decimal peso = decimal.Parse(Console.ReadLine());

            Console.Write("Nacionalidad: ");
            string nacionalidad = Console.ReadLine();

            var futbolista = new Futbolista(nombre, apellido, fechaNacimiento,
                                          posicion, equipo, altura, peso)
            {
                Nacionalidad = nacionalidad
            };

            context.Futbolistas.Add(futbolista);
            context.SaveChanges();

            Console.WriteLine($"\n Futbolista creado exitosamente con ID: {futbolista.Id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error al crear futbolista: {ex.Message}");

            if (ex.InnerException != null)
            {
                Console.WriteLine($"Detalles: {ex.InnerException.Message}");
            }

            Console.WriteLine("Posibles causas:");
            Console.WriteLine("- Formato incorrecto de fecha (use yyyy-mm-dd)");
            Console.WriteLine("- Valores decimales con formato incorrecto");
            Console.WriteLine("- Campos obligatorios vacíos");
        }
    }

    static void ConsultarTodosFutbolistas(FutbolContext context)
    {
        Console.Clear();
        Console.WriteLine("=== LISTA DE TODOS LOS FUTBOLISTAS ===");

        var futbolistas = context.Futbolistas.ToList();

        if (futbolistas.Count == 0)
        {
            Console.WriteLine("No hay futbolistas registrados.");
            return;
        }

        foreach (var futbolista in futbolistas)
        {
            Console.WriteLine(futbolista);
            Console.WriteLine($"   Nacionalidad: {futbolista.Nacionalidad}");
            Console.WriteLine($"   Valor: €{futbolista.ValorMercado}M - Goles: {futbolista.GolesCarrera}");
            Console.WriteLine("---");
        }

        Console.WriteLine($"\nTotal: {futbolistas.Count} futbolistas");
    }

    static void ConsultarFutbolistaPorId(FutbolContext context)
    {
        Console.Clear();
        Console.WriteLine("=== CONSULTAR FUTBOLISTA POR ID ===");

        Console.Write("Ingrese el ID del futbolista: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var futbolista = context.Futbolistas.Find(id);

            if (futbolista != null)
            {
                Console.WriteLine("\n INFORMACIÓN DEL FUTBOLISTA:");
                Console.WriteLine($"ID: {futbolista.Id}");
                Console.WriteLine($"Nombre: {futbolista.Nombre} {futbolista.Apellido}");
                Console.WriteLine($"Fecha Nacimiento: {futbolista.FechaNacimiento:yyyy-MM-dd}");
                Console.WriteLine($"Edad: {futbolista.Edad} años");
                Console.WriteLine($"Posición: {futbolista.Posicion}");
                Console.WriteLine($"Equipo: {futbolista.EquipoActual}");
                Console.WriteLine($"Altura: {futbolista.Altura}m");
                Console.WriteLine($"Peso: {futbolista.Peso}kg");
                Console.WriteLine($"Número Camiseta: {futbolista.NumeroCamiseta}");
                Console.WriteLine($"Goles Carrera: {futbolista.GolesCarrera}");
                Console.WriteLine($"Valor Mercado: €{futbolista.ValorMercado}M");
                Console.WriteLine($"Nacionalidad: {futbolista.Nacionalidad}");
                Console.WriteLine($"Fecha Creación: {futbolista.FechaCreacion}");
            }
            else
            {
                Console.WriteLine(" Futbolista no encontrado.");
            }
        }
        else
        {
            Console.WriteLine(" ID no válido.");
        }
    }

    static void ModificarFutbolista(FutbolContext context)
    {
        Console.Clear();
        Console.WriteLine("=== MODIFICAR FUTBOLISTA ===");

        Console.Write("Ingrese el ID del futbolista a modificar: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var futbolista = context.Futbolistas.Find(id);

            if (futbolista != null)
            {
                Console.WriteLine($"Modificando a: {futbolista.Nombre} {futbolista.Apellido}");

                Console.Write("Nuevo equipo (Enter para mantener actual): ");
                string nuevoEquipo = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevoEquipo))
                    futbolista.EquipoActual = nuevoEquipo;

                Console.Write("Nueva nacionalidad (Enter para mantener actual): ");
                string nuevaNacionalidad = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevaNacionalidad))
                    futbolista.Nacionalidad = nuevaNacionalidad;

                Console.Write("Nuevo número de camiseta (0 para mantener actual): ");
                if (int.TryParse(Console.ReadLine(), out int nuevoNumero) && nuevoNumero > 0)
                    futbolista.NumeroCamiseta = nuevoNumero;

                context.SaveChanges();
                Console.WriteLine(" Futbolista modificado exitosamente.");
            }
            else
            {
                Console.WriteLine(" Futbolista no encontrado.");
            }
        }
        else
        {
            Console.WriteLine(" ID no válido.");
        }
    }

    static void EliminarFutbolista(FutbolContext context)
    {
        Console.Clear();
        Console.WriteLine("=== ELIMINAR FUTBOLISTA ===");

        Console.Write("Ingrese el ID del futbolista a eliminar: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var futbolista = context.Futbolistas.Find(id);

            if (futbolista != null)
            {
                Console.WriteLine($"¿Está seguro de eliminar a {futbolista.Nombre} {futbolista.Apellido}? (s/n)");
                string confirmacion = Console.ReadLine();

                if (confirmacion.ToLower() == "s")
                {
                    context.Futbolistas.Remove(futbolista);
                    context.SaveChanges();
                    Console.WriteLine(" Futbolista eliminado exitosamente.");
                }
                else
                {
                    Console.WriteLine(" Eliminación cancelada.");
                }
            }
            else
            {
                Console.WriteLine(" Futbolista no encontrado.");
            }
        }
        else
        {
            Console.WriteLine(" ID no válido.");
        }
    }
}