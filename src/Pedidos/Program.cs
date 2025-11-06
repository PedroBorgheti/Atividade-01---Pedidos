using System;

namespace Pedidos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var pedido = new PedidoNacional(Fretes.FreteFixo, Promocoes.Cupom10);
            Console.WriteLine(pedido.Processar());
        }
    }
}
