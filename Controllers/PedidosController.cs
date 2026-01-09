using Microsoft.AspNetCore.Mvc;

namespace Azuu.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PedidosController : ControllerBase
{
    private readonly ILogger<PedidosController> _logger;

    public PedidosController(ILogger<PedidosController> logger)
    {
        _logger = logger;
    }

    [HttpGet(Name = "pedidos")]
    public IEnumerable<PedidoDto> Get()
    {
        PedidoDto p1 = new("Frango", 1, 350);
        PedidoDto p2 = new("Bife", 2, 750);
        PedidoDto p3 = new("Pizza", 3, 850);

        List<PedidoDto> pedidos = [p1, p2, p3];

        return pedidos;
    }
}

public record PedidoDto(string productItem, int quantity, decimal price);

