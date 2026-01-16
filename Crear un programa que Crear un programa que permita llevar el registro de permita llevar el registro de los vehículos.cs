using System;

namespace EstacionamientoIngenieria
{
    // Nodo de la lista enlazada
    class Vehiculo
    {
        public string Placa;
        public string Marca;
        public string Modelo;
        public int Anio;
        public double Precio;
        public Vehiculo Siguiente;

        public Vehiculo(string placa, string marca, string modelo, int anio, double precio)
        {
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
            Precio = precio;
            Siguiente = null;
        }
    }

    // Lista enlazada
    class ListaVehiculos
    {
        private Vehiculo cabeza;

        public ListaVehiculos()
        {
            cabeza = null;
        }

        // a) Agregar vehículo
        public void Agregar(Vehiculo nuevo)
        {
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                Vehiculo aux = cabeza;
                while (aux.Siguiente != null)
                {
                    aux = aux.Siguiente;
                }
                aux.Siguiente = nuevo;
            }
        }

        // b) Buscar vehículo por placa
        public Vehiculo Buscar(string placa)
        {
            Vehiculo aux = cabeza;
            while (aux != null)
            {
                if (aux.Placa.Equals(placa))
                    return aux;
                aux = aux.Siguiente;
            }
            return null;
        }

        // c) Ver vehículos por año
        public void VerPorAnio(int anio)
        {
            Vehiculo aux = cabeza;
            bool encontrado = false;

            while (aux != null)
            {
                if (aux.Anio == anio)
                {
                    Mostrar(aux);
                    encontrado = true;
                }
                aux = aux.Siguiente;
            }

            if (!encontrado)
                Console.WriteLine("No hay vehículos registrados para ese año.");
        }

        // d) Ver todos los vehículos
        public void VerTodos()
        {
            if (cabeza == null)
            {
                Console.WriteLine("No existen vehículos registrados.");
                return;
            }

            Vehiculo aux = cabeza;
            while (aux != null)
            {
                Mostrar(aux);
                aux = aux.Siguiente;
            }
        }

        // e) Eliminar vehículo
        public bool Eliminar(string placa)
        {
            if (cabeza == null) return false;

            if (cabeza.Placa == placa)
            {
                cabeza = cabeza.Siguiente;
                return true;
            }

            Vehiculo aux = cabeza;
            while (aux.Siguiente != null && aux.Siguiente.Placa != placa)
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

        private void Mostrar(Vehiculo v)
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Placa: {v.Placa}");
            Console.WriteLine($"Marca: {v.Marca}");
            Console.WriteLine($"Modelo: {v.Modelo}");
            Console.WriteLine($"Año: {v.Anio}");
            Console.WriteLine($"Precio: ${v.Precio}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ListaVehiculos lista = new ListaVehiculos();
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("REGISTRO DE VEHÍCULOS - ING. SISTEMAS");
                Console.WriteLine("1. Agregar vehículo");
                Console.WriteLine("2. Buscar vehículo por placa");
                Console.WriteLine("3. Ver vehículos por año");
                Console.WriteLine("4. Ver todos los vehículos");
                Console.WriteLine("5. Eliminar vehículo");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Placa: ");
                        string placa = Console.ReadLine();
                        Console.Write("Marca: ");
                        string marca = Console.ReadLine();
                        Console.Write("Modelo: ");
                        string modelo = Console.ReadLine();
                        Console.Write("Año: ");
                        int anio = int.Parse(Console.ReadLine());
                        Console.Write("Precio: ");
                        double precio = double.Parse(Console.ReadLine());

                        lista.Agregar(new Vehiculo(placa, marca, modelo, anio, precio));
                        Console.WriteLine("Vehículo registrado correctamente.");
                        break;

                    case 2:
                        Console.Write("Ingrese la placa: ");
                        string buscar = Console.ReadLine();
                        Vehiculo v = lista.Buscar(buscar);
                        if (v != null)
                            Console.WriteLine($"{v.Marca} {v.Modelo} - Año {v.Anio} - ${v.Precio}");
                        else
                            Console.WriteLine("Vehículo no encontrado.");
                        break;

                    case 3:
                        Console.Write("Ingrese el año: ");
                        int anioBuscar = int.Parse(Console.ReadLine());
                        lista.VerPorAnio(anioBuscar);
                        break;

                    case 4:
                        lista.VerTodos();
                        break;

                    case 5:
                        Console.Write("Ingrese la placa a eliminar: ");
                        string eliminar = Console.ReadLine();
                        if (lista.Eliminar(eliminar))
                            Console.WriteLine("Vehículo eliminado correctamente.");
                        else
                            Console.WriteLine("Vehículo no encontrado.");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 0);
        }
    }
}
