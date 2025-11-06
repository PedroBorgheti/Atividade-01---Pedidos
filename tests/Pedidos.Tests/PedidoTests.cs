using Xunit;

namespace Pedidos.Tests
{
    public class PedidoTests
    {
        [Fact]
        public void LSP_DeveFuncionarComPedidosSemDowncast()
        {
            string ProcessarPedido(Pedido pedido) => pedido.Processar();

            var nac = new PedidoNacional(Fretes.FreteFixo, Promocoes.Nenhuma);
            var inter = new PedidoInternacional(Fretes.FretePercentual, Promocoes.Cupom10);

            var reciboNac = ProcessarPedido(nac);
            var reciboInt = ProcessarPedido(inter);

            Assert.Contains("Nacional", reciboNac);
            Assert.Contains("Internacional", reciboInt);
        }

        [Fact]
        public void Composicao_DeveTrocarDelegatesSemNovasSubclasses()
        {
            var pedido = new PedidoNacional(Fretes.FreteFixo, Promocoes.Nenhuma);
            var total1 = pedido.Processar();

            var pedido2 = new PedidoNacional(Fretes.FretePercentual, Promocoes.Cupom10);
            var total2 = pedido2.Processar();

            Assert.NotEqual(total1, total2);
        }
    }
}
