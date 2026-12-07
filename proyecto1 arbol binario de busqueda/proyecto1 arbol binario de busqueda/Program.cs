using System;

class Nodo
{
    public int Dato;
    public Nodo? Izquierdo;
    public Nodo? Derecho;

    public Nodo(int dato)
    {
        Dato = dato;
        Izquierdo = null;
        Derecho = null;
    }
}

class ArbolBinario
{
    public Nodo? Raiz;

    public void Insertar(int dato)
    {
        Raiz = InsertarNodo(Raiz, dato);
    }

    private Nodo InsertarNodo(Nodo? actual, int dato)
    {
        if (actual == null)
            return new Nodo(dato);

        if (dato < actual.Dato)
            actual.Izquierdo = InsertarNodo(actual.Izquierdo, dato);
        else if (dato > actual.Dato)
            actual.Derecho = InsertarNodo(actual.Derecho, dato);
        else
            Console.WriteLine("El dato ya existe.");

        return actual;
    }

    public bool Buscar(int dato)
    {
        Nodo? actual = Raiz;
        while (actual != null)
        {
            if (dato == actual.Dato)
                return true;
            actual = dato < actual.Dato ? actual.Izquierdo : actual.Derecho;
        }
        return false;
    }

    public bool Eliminar(int dato)
    {
        bool eliminado = false;
        Raiz = EliminarNodo(Raiz, dato, ref eliminado);
        return eliminado;
    }

    private Nodo? EliminarNodo(Nodo? actual, int dato, ref bool eliminado)
    {
        if (actual == null)
            return null;

        if (dato < actual.Dato)
        {
            actual.Izquierdo = EliminarNodo(actual.Izquierdo, dato, ref eliminado);
        }
        else if (dato > actual.Dato)
        {
            actual.Derecho = EliminarNodo(actual.Derecho, dato, ref eliminado);
        }
        else
        {
            eliminado = true;

            // Caso 1 y 2: sin hijos o con un solo hijo
            if (actual.Izquierdo == null)
                return actual.Derecho;
            if (actual.Derecho == null)
                return actual.Izquierdo;

            // Caso 3: dos hijos -> sucesor inorden (el menor del subárbol derecho)
            Nodo sucesor = actual.Derecho;
            while (sucesor.Izquierdo != null)
                sucesor = sucesor.Izquierdo;

            actual.Dato = sucesor.Dato;
            actual.Derecho = EliminarNodo(actual.Derecho, sucesor.Dato, ref eliminado);
        }

        return actual;
    }

    public void PreOrden(Nodo? actual)
    {
        if (actual != null)
        {
            Console.Write(actual.Dato + " ");
            PreOrden(actual.Izquierdo);
            PreOrden(actual.Derecho);
        }
    }

    public void InOrden(Nodo? actual)
    {
        if (actual != null)
        {
            InOrden(actual.Izquierdo);
            Console.Write(actual.Dato + " ");
            InOrden(actual.Derecho);
        }
    }

    public void PostOrden(Nodo? actual)
    {
        if (actual != null)
        {
            PostOrden(actual.Izquierdo);
            PostOrden(actual.Derecho);
            Console.Write(actual.Dato + " ");
        }
    }
}

class Program
{
    static void Main()
    {
        ArbolBinario arbol = new ArbolBinario();
        int opcion = -1;
        int numero;

        do
        {
            Console.WriteLine("\n======== Menú de Opciones ========");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Recorrido PreOrden");
            Console.WriteLine("5. Recorrido InOrden");
            Console.WriteLine("6. Recorrido PostOrden");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Entrada inválida. Intente nuevamente.");
                opcion = -1;
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese un número para insertar: ");
                    if (int.TryParse(Console.ReadLine(), out numero))
                        arbol.Insertar(numero);
                    else
                        Console.WriteLine("Entrada inválida.");
                    break;
                case 2:
                    Console.Write("Ingrese un número para buscar: ");
                    if (int.TryParse(Console.ReadLine(), out numero))
                    {
                        bool encontrado = arbol.Buscar(numero);
                        Console.WriteLine(encontrado ? "Número encontrado." : "Número no encontrado.");
                    }
                    else
                        Console.WriteLine("Entrada inválida.");
                    break;
                case 3:
                    Console.Write("Ingrese un número para eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out numero))
                    {
                        bool eliminado = arbol.Eliminar(numero);
                        Console.WriteLine(eliminado ? "Número eliminado." : "Número no encontrado en el árbol.");
                    }
                    else
                        Console.WriteLine("Entrada inválida.");
                    break;
                case 4:
                    Console.WriteLine("Recorrido PreOrden:");
                    arbol.PreOrden(arbol.Raiz);
                    Console.WriteLine();
                    break;
                case 5:
                    Console.WriteLine("Recorrido InOrden:");
                    arbol.InOrden(arbol.Raiz);
                    Console.WriteLine();
                    break;
                case 6:
                    Console.WriteLine("Recorrido PostOrden:");
                    arbol.PostOrden(arbol.Raiz);
                    Console.WriteLine();
                    break;
                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción inválida. Intente nuevamente.");
                    break;
            }
        } while (opcion != 0);
    }
}