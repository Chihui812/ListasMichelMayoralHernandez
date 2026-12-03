namespace ListaEnlazada.Logica
{
    public class  Nodo
    {
        public int Dato;
        public Nodo Siguiente;

        public Nodo(int Dato)
        {
            Dato = Dato;
            Siguiente = null;
        }
    }
}