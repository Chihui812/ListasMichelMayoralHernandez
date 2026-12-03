namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }
        public bool EstaVaacia => _cantidad == 0;
        public int Cantidad => _cantidad;

    }
}