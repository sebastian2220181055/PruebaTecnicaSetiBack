using AcmePedidos.Commands;
using AcmePedidos.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AcmePedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PedidoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("enviar")]
        public async Task<IActionResult> EnviarPedido([FromBody] EnviarPedidoRequest request)
        {
            var result = await _mediator.Send(new EnviarPedidoCommand(request));
            return Ok(result);
        }
        
    }

}
