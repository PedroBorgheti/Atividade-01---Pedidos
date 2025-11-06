namespace Pedidos
{
    public static class Fretes
    {
        public static decimal FreteFixo(decimal valor) => valor + 20m;
        public static decimal FretePercentual(decimal valor) => valor * 1.05m;
    }
}
