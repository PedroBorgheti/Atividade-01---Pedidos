namespace Pedidos
{
    public static class Promocoes
    {
        public static decimal Nenhuma(decimal valor) => valor;
        public static decimal Cupom10(decimal valor) => valor * 0.90m;
    }
}
