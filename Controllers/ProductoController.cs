using Microsoft.AspNetCore.Mvc;
using BackendApi.Models;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductoController : ControllerBase
{

    private static readonly List<Producto> productos = new()
    {
        new Producto
        {
            Id = 1,
            Nombre = "Laptop",
            Marca = "Lenovo",
            Precio = 4500,
            Cantidad = 10
        },
        new Producto
        {
            Id = 2,
            Nombre = "Mouse",
            Marca = "Redragon",
            Precio = 150,
            Cantidad = 30
        },
      
    };

 
    [HttpGet]
    public IActionResult ObtenerProductos()
    {
        return Ok(productos);
    }

    [HttpGet("{id}")]
    public IActionResult ObtenerProductoPorId(int id)
    {
        var producto = productos.FirstOrDefault(p => p.Id == id);

        if (producto == null)
            return NotFound(new
            {
                mensaje = $"No existe un producto con ID {id}"
            });

        return Ok(producto);
    }

    // POST: api/producto
    [HttpPost]
    public IActionResult RegistrarProducto([FromBody] Producto producto)
    {
        if (producto == null)
            return BadRequest();

        producto.Id = productos.Any()
            ? productos.Max(p => p.Id) + 1
            : 1;

        productos.Add(producto);

        return CreatedAtAction(
            nameof(ObtenerProductoPorId),
            new { id = producto.Id },
            producto
        );
    }

  
    [HttpPut("{id}")]
    public IActionResult ActualizarProducto(int id, [FromBody] Producto productoActualizado)
    {
        var producto = productos.FirstOrDefault(p => p.Id == id);

        if (producto == null)
            return NotFound(new
            {
                mensaje = $"No existe un producto con ID {id}"
            });

        producto.Nombre = productoActualizado.Nombre;
        producto.Marca = productoActualizado.Marca;
        producto.Precio = productoActualizado.Precio;
        producto.Cantidad = productoActualizado.Cantidad;

        return Ok(new
        {
            mensaje = "Producto actualizado correctamente",
            producto
        });
    }

    [HttpDelete("{id}")]
    public IActionResult EliminarProducto(int id)
    {
        var producto = productos.FirstOrDefault(p => p.Id == id);

        if (producto == null)
            return NotFound(new
            {
                mensaje = $"No existe un producto con ID {id}"
            });

        productos.Remove(producto);

        return Ok(new
        {
            mensaje = "Producto eliminado correctamente"
        });
    }
}
