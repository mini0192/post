using Content.Models;
using Content.Services;
using Microsoft.AspNetCore.Mvc;

namespace Content.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContentController : ControllerBase
{
    private readonly ContentService _service;

    public ContentController(ContentService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        Console.WriteLine("get");
        return Ok("get");
    }

    [HttpGet("{id}")]
    public IActionResult Get([FromRoute] int id)
    {
        Console.WriteLine(_service.Get(id));
        return Ok("get");
    }

    [HttpPost]
    public IActionResult Post([FromBody] Post dto)
    {
        Console.WriteLine(dto);
        return Ok("post");
    }

    [HttpPatch]
    public IActionResult Patch([FromBody] Patch dto)
    {
        Console.WriteLine("patch");
        return Ok("patch");
    }

    [HttpPut]
    public IActionResult Put()
    {
        Console.WriteLine("put");
        return Ok("put");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        Console.WriteLine(id);
        return Ok("delete");
    }
}