using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ValeraApi.DTOs;
using ValeraApi.Models;
using ValeraApi.Services;

namespace ValeraApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ValeraController : ControllerBase
{
    private readonly ValeraService _service;

    public ValeraController(ValeraService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<Valera>>> GetAll()
    {
        var valeras = await _service.GetAllAsync();

        return Ok(valeras);
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<Valera>>> GetMine()
    {
        return Ok(await _service.GetMineAsync(CurrentUserId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Valera>> GetById(int id)
    {
        var valera = await _service.GetByIdAsync(id);

        if (valera == null)
        {
            return NotFound();
        }

        if (!CanAccess(valera)) return Forbid();

        return Ok(valera);
    }

    [HttpPost]
    public async Task<ActionResult<Valera>> Create(
        ValeraCreateDto dto)
    {
        var valera = new Valera(
            dto.Health,
            dto.Alcohol,
            dto.Happiness,
            dto.Fatigue,
            dto.Money,
            dto.Name);

        var createdValera =
            await _service.CreateAsync(valera, CurrentUserId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdValera.Id },
            createdValera);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();
        if (!CanAccess(existing)) return Forbid();
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Valera>> Update(int id, ValeraCreateDto dto)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();
        if (!CanAccess(existing)) return Forbid();
        var updated = await _service.UpdateAsync(id, dto);
        return Ok(updated);
    }

    [HttpPost("{id:int}/work")]
    public async Task<ActionResult<Valera>> GoToWork(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.GoToWork());
    }

    [HttpPost("{id:int}/nature")]
    public async Task<ActionResult<Valera>> ContemplateNature(
        int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.ContemplateNature());
    }

    [HttpPost("{id:int}/wine")]
    public async Task<ActionResult<Valera>> DrinkWine(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.DrinkWineAndWatchSeries());
    }

    [HttpPost("{id:int}/bar")]
    public async Task<ActionResult<Valera>> GoToBar(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.GoToBar());
    }

    [HttpPost("{id:int}/marginals")]
    public async Task<ActionResult<Valera>>
        DrinkWithMarginalPersonalities(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.DrinkWithMarginalPersonalities());
    }

    [HttpPost("{id:int}/metro")]
    public async Task<ActionResult<Valera>> SingInMetro(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.SingInMetro());
    }

    [HttpPost("{id:int}/sleep")]
    public async Task<ActionResult<Valera>> Sleep(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.Sleep());
    }

    private async Task<ActionResult<Valera>> ExecuteAction(
        int id,
        Action<Valera> action)
    {
        try
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing is null) return NotFound();
            if (!CanAccess(existing)) return Forbid();
            var valera =
                await _service.ExecuteActionAsync(id, action);

            if (valera == null)
            {
                return NotFound();
            }

            return Ok(valera);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool CanAccess(Valera valera) =>
        User.IsInRole("Admin") || valera.OwnerUserId == CurrentUserId;
}
