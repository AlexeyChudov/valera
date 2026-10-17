using Microsoft.AspNetCore.Mvc;
using ValeraApi.Models;
using ValeraApi.Services;

namespace ValeraApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ValeraController : ControllerBase
{
    private readonly ValeraService _service;

    public ValeraController(ValeraService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Valera>>> GetAll()
    {
        var valeras = await _service.GetAllAsync();

        return Ok(valeras);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Valera>> GetById(int id)
    {
        var valera = await _service.GetByIdAsync(id);

        if (valera == null)
        {
            return NotFound();
        }

        return Ok(valera);
    }

    [HttpPost]
    public async Task<ActionResult<Valera>> Create(
        Valera valera)
    {
        var createdValera =
            await _service.CreateAsync(valera);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdValera.Id },
            createdValera);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id}/work")]
    public async Task<ActionResult<Valera>> GoToWork(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.GoToWork());
    }

    [HttpPost("{id}/nature")]
    public async Task<ActionResult<Valera>> ContemplateNature(
        int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.ContemplateNature());
    }

    [HttpPost("{id}/wine")]
    public async Task<ActionResult<Valera>> DrinkWine(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.DrinkWineAndWatchSeries());
    }

    [HttpPost("{id}/bar")]
    public async Task<ActionResult<Valera>> GoToBar(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.GoToBar());
    }

    [HttpPost("{id}/marginals")]
    public async Task<ActionResult<Valera>>
        DrinkWithMarginalPersonalities(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.DrinkWithMarginalPersonalities());
    }

    [HttpPost("{id}/metro")]
    public async Task<ActionResult<Valera>> SingInMetro(int id)
    {
        return await ExecuteAction(
            id,
            valera => valera.SingInMetro());
    }

    [HttpPost("{id}/sleep")]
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
}
