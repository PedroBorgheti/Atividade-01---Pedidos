using System;

namespace Pedidos
{
    public class Pedido
    {
        private readonly Func<decimal, decimal> _frete;
        private readonly Func<decimal, decimal> _promocao;

        public Pedido(Func<decimal, decimal> frete, Func<decimal, decimal> promocao)
        {
            _frete = frete ?? (v => v);
            _promocao = promocao ?? (v => v);
        }

        public string Processar()
        {
            Validar();
            var subtotal = CalcularSubtotal();
            var total = CalcularTotal(subtotal);
            return EmitirRecibo(total);
        }

        protected virtual void Validar()
        {
            // Validação mínima
        }

        protected virtual decimal CalcularSubtotal() => 100m;

        private decimal CalcularTotal(decimal subtotal)
        {
            var valorComFrete = _frete(subtotal);
            var valorComPromo = _promocao(valorComFrete);
            return valorComPromo;
        }

        protected virtual string EmitirRecibo(decimal total) => $"Recibo: {total:C}";
    }
}
