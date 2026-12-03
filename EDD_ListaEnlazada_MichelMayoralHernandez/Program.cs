using ListaEnlazada.Logica;
internal class Program 
{
    private static void Main(string[] args)
    {
        MiListaEnlazada lista = new MiListaEnlazada();
        Console.WriteLine("Lista creada. Cantida: " + lista.Cantidad);
        Console.ReadKey();

    }
}