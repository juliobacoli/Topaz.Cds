using Microsoft.AspNetCore.Mvc;
using Topaz.Cds.Application.DTOs;
using Topaz.Cds.Application.Interfaces;

namespace Topaz.Cds.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CdsController : ControllerBase
{
    private readonly ICdService _cdService;
    private readonly ILogger<CdsController> _logger;

    public CdsController(ICdService cdService, ILogger<CdsController> logger)
    {
        _cdService = cdService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? title, [FromQuery] Guid? artistId, [FromQuery] Guid? genreId)
    {
        var cds = await _cdService.GetAllAsync(title, artistId, genreId);
        return Ok(cds);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _cdService.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCdRequest request)
    {
        var result = await _cdService.CreateAsync(request);

        if (result == null)
            return BadRequest();

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCdRequest request)
    {
        var result = await _cdService.UpdateAsync(id, request);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _cdService.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}