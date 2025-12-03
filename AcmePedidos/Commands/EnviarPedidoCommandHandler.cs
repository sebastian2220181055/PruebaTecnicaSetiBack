using AcmePedidos.Models;
using MediatR;
using System.Net;
using System.Text;
using System.Xml.Linq;

namespace AcmePedidos.Commands
{
    public class EnviarPedidoCommandHandler : IRequestHandler<EnviarPedidoCommand, EnviarPedidoResponse>
    {
        private readonly HttpClient _httpClient;

        public EnviarPedidoCommandHandler(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<EnviarPedidoResponse> Handle(EnviarPedidoCommand request, CancellationToken cancellationToken)
        {
            XNamespace tns = "http://WSDLs/EnvioPedidos/EnvioPedidosAcme";

            try
            {                
                var xmlRequest = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/""
                                  xmlns:env=""http://WSDLs/EnvioPedidos/EnvioPedidosAcme"">
                    <soapenv:Header/>
                    <soapenv:Body>
                        <env:EnvioPedidoAcme>
                            <EnvioPedidoRequest>
                                <pedido>{request.Pedido.numPedido}</pedido>
                                <Cantidad>{request.Pedido.cantidadPedido}</Cantidad>
                                <EAN>{request.Pedido.codigoEAN}</EAN>
                                <Producto>{request.Pedido.nombreProducto}</Producto>
                                <Cedula>{request.Pedido.numDocumento}</Cedula>
                                <Direccion>{request.Pedido.direccion}</Direccion>
                            </EnvioPedidoRequest>
                        </env:EnvioPedidoAcme>
                    </soapenv:Body>
                </soapenv:Envelope>";

                var content = new StringContent(xmlRequest, Encoding.UTF8, "text/xml");
                content.Headers.Add("SOAPAction", "http://WSDLs/EnvioPedidos/EnvioPedidosAcme/EnvioPedidoAcme");

                var response = await _httpClient.PostAsync("https://smb2b095807450.free.beeceptor.com", content);

                if (!response.IsSuccessStatusCode)
                {                    
                    return new EnviarPedidoResponse
                    {
                        codigoEnvio = null,
                        estado = $"Error al invocar servicio SOAP: {response.StatusCode}"
                    };
                }
                
                var xmlResponse = await response.Content.ReadAsStringAsync();
                                
                var doc = XDocument.Parse(xmlResponse);
                var envioResponse = new EnviarPedidoResponse
                {
                    codigoEnvio = doc.Descendants(tns + "Codigo").FirstOrDefault()?.Value,
                    estado = doc.Descendants(tns + "Mensaje").FirstOrDefault()?.Value

                };                
                return envioResponse;
            }
            catch (Exception ex)
            {
                return new EnviarPedidoResponse
                {
                    codigoEnvio = null,
                    estado = $"Excepción interna: {ex.Message}"
                };
            }
        }    
    }
}