namespace Pedidos
{
    public sealed class PedidoInternacional : Pedido
    {
        public PedidoInternacional(Func<decimal, decimal> frete, Func<decimal, decimal> promocao)
            : base(frete, promocao) { }

        protected override decimal CalcularSubtotal() => 100m * 1.25m; // taxa importação
        protected override string EmitirRecibo(decimal total) => $"Recibo Internacional: {total:C} (Commercial Invoice)";
    }
}
