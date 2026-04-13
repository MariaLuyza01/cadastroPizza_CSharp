using BoschPizza.Data;
using BoschPizza.Models; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BoschPizza.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class ClienteController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClienteController(AppDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public ActionResult<List<Cliente>> GetAll()
    {
     return _context.Clientes.ToList();
    }


    // GET /cliente/{id}
    [HttpGet("{id}")]
    public ActionResult<Cliente> Get(int id)
    {
        var cliente = _context.Clientes.Find(id);

        if (cliente == null)
            return NotFound();

        return cliente;
    }

    // POST /cliente
    [HttpPost]
    public IActionResult Create(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        _context.SaveChanges();

        return CreatedAtAction(nameof(Get), new { id = cliente.Id }, cliente);
    }

    // PUT /cliente/{id}
    [HttpPut("{id}")]
    public IActionResult Update(int id, Cliente cliente)
    {
        if (id != cliente.Id)
            return BadRequest();

        var existente = _context.Clientes.Find(id);

        if (existente == null)
            return NotFound();

        existente.Nome = cliente.Nome;
        existente.Endereco = cliente.Endereco;
        existente.Telefone = cliente.Telefone;

        _context.SaveChanges();

        return NoContent();
    }

    // DELETE /cliente/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var cliente = _context.Clientes.Find(id);

        if (cliente == null)
            return NotFound();

        _context.Clientes.Remove(cliente);
        _context.SaveChanges();

        return NoContent();
    }
}