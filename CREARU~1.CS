using System;

namespace RedesIII
{
    // Nodo de la lista enlazada
    class Estudiante
    {
        public string Cedula;
        public string Nombre;
        public string Apellido;
        public string Correo;
        public double Nota;
        public Estudiante Siguiente;

        public Estudiante(string cedula, string nombre, string apellido, string correo, double nota)
        {
            Cedula = cedula;
            Nombre = nombre;
            Apellido = apellido;
            Correo = correo;
            Nota = nota;
            Siguiente = null;
        }
    }

    // Lista enlazada
    class ListaEnlazada
    {
        private Estudiante cabeza;

        public ListaEnlazada()
        {
            cabeza = null;
        }

        // a) Agregar estudiante
        public void Agregar(Estudiante nuevo)
        {
            if (nuevo.Nota >= 7) // Aprobado → inicio
            {
                nuevo.Siguiente = cabeza;
                cabeza = nuevo;
            }
            else // Reprobado → final
            {
                if (cabeza == null)
                {
                    cabeza = nuevo;
                }
                else
                {
                    Estudiante aux = cabeza;
                    while (aux.Siguiente != null)
                    {
                        aux = aux.Siguiente;
                    }
                    aux.Siguiente = nuevo;
                }
            }
        }

        // b) Buscar estudiante por cédula
        public Estudiante Buscar(string cedula)
        {
            Estudiante aux = cabeza;
            while (aux != null)
            {
                if (aux.Cedula == cedula)
                    return aux;
                aux = aux.Siguiente;
            }
            return null;
        }

        // c) Eliminar estudiante
        public bool Eliminar(string cedula)
        {
            if (cabeza == null) return false;

            if (cabeza.Cedula == cedula)
            {
                cabeza = cabeza.Siguiente;
                return true;
            }

            Estudiante aux = cabeza;
            while (aux.Siguiente != null && aux.Siguiente.Cedula != cedula)
            {
                aux = aux.Siguiente;
            }

            if (aux.Siguiente != null)
            {
                aux.Siguiente = aux.Siguiente.Siguiente;
                return true;
            }

            return false;
        }

        // d) Total aprobados
        public int TotalAprobados()
        {
            int total = 0;
            Estudiante aux = cabeza;
            while (aux != null)
            {
                if (aux.Nota >= 7)
                    total++;
                aux = aux.Siguiente;
            }
            return total;
        }

        // e) Total reprobados
        public int TotalReprobados()
        {
            int total = 0;
            Estudiante aux = cabeza;
            while (aux != null)
            {
                if (aux.Nota < 7)
                    total++;
                aux = aux.Siguiente;
            }
            return total;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ListaEnlazada lista = new ListaEnlazada();
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("REGISTRO DE ESTUDIANTES - REDES III");
                Console.WriteLine("1. Agregar estudiante");
                Console.WriteLine("2. Buscar estudiante por cédula");
                Console.WriteLine("3. Eliminar estudiante");
                Console.WriteLine("4. Total estudiantes aprobados");
                Console.WriteLine("5. Total estudiantes reprobados");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Cédula: ");
                        string cedula = Console.ReadLine();
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Apellido: ");
                        string apellido = Console.ReadLine();
                        Console.Write("Correo: ");
                        string correo = Console.ReadLine();
                        Console.Write("Nota definitiva (1-10): ");
                        double nota = double.Parse(Console.ReadLine());

                        lista.Agregar(new Estudiante(cedula, nombre, apellido, correo, nota));
                        Console.WriteLine("Estudiante agregado correctamente.");
                        break;

                    case 2:
                        Console.Write("Ingrese la cédula a buscar: ");
                        string buscarCedula = Console.ReadLine();
                        Estudiante est = lista.Buscar(buscarCedula);
                        if (est != null)
                        {
                            Console.WriteLine($"Nombre: {est.Nombre} {est.Apellido}");
                            Console.WriteLine($"Correo: {est.Correo}");
                            Console.WriteLine($"Nota: {est.Nota}");
                        }
                        else
                        {
                            Console.WriteLine("Estudiante no encontrado.");
                        }
                        break;

                    case 3:
                        Console.Write("Ingrese la cédula a eliminar: ");
                        string eliminarCedula = Console.ReadLine();
                        if (lista.Eliminar(eliminarCedula))
                            Console.WriteLine("Estudiante eliminado.");
                        else
                            Console.WriteLine("No se encontró el estudiante.");
                        break;

                    case 4:
                        Console.WriteLine("Total aprobados: " + lista.TotalAprobados());
                        break;

                    case 5:
                        Console.WriteLine("Total reprobados: " + lista.TotalReprobados());
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 0);
        }
    }
}
