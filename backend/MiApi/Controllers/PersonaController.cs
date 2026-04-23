using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiApi.Data;
using MiApi.Models;

namespace MiApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonasController : ControllerBase
{
    private readonly AppDbContext _context;

    public PersonasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var personas = await _context.Personas.ToListAsync();
        return Ok(personas);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Persona persona)
    {
        _context.Personas.Add(persona);
        await _context.SaveChangesAsync();
        return Ok(persona);
    }
}