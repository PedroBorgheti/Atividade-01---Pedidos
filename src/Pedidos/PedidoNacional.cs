namespace Pedidos
{
    public sealed class PedidoNacional : Pedido
    {
        public PedidoNacional(Func<decimal, decimal> frete, Func<decimal, decimal> promocao)
            : base(frete, promocao) { }

        protected override decimal CalcularSubtotal() => 100m * 1.10m; // imposto interno
        protected override string EmitirRecibo(decimal total) => $"Recibo Nacional: {total:C} (NF-e)";
    }
}
