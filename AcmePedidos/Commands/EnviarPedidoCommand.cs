using AcmePedidos.Models;
using MediatR;

namespace AcmePedidos.Commands
{
    public class EnviarPedidoCommand : IRequest<EnviarPedidoResponse>
    {
        public EnviarPedidoRequest Pedido { get; }
        
        public EnviarPedidoCommand(EnviarPedidoRequest pedido)
        {
            Pedido = pedido;
        }
    }

}
