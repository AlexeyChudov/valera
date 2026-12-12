using Microsoft.EntityFrameworkCore;
using ValeraApi.Data;
using ValeraApi.Models;
using ValeraApi.DTOs;

namespace ValeraApi.Services;

public class ValeraService
{
    private readonly AppDbContext _context;

    public ValeraService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Valera>> GetAllAsync()
    {
        return await _context.Valeras.ToListAsync();
    }

    public async Task<List<Valera>> GetMineAsync(int userId)
    {
        return await _context.Valeras.Where(valera => valera.OwnerUserId == userId).ToListAsync();

    }

    public async Task<Valera?> GetByIdAsync(int id)
    {
        return await _context.Valeras.FindAsync(id);
    }

    public async Task<Valera> CreateAsync(Valera valera, int ownerUserId)
    {
        valera.OwnerUserId = ownerUserId;
        _context.Valeras.Add(valera);

        await _context.SaveChangesAsync();

        return valera;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var valera = await _context.Valeras.FindAsync(id);

        if (valera == null)
        {
            return false;
        }

        _context.Valeras.Remove(valera);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Valera?> UpdateAsync(int id, ValeraCreateDto dto)
    {
        var valera = await _context.Valeras.FindAsync(id);
        if (valera is null) return null;
        valera.UpdateProfile(dto.Name, dto.Health, dto.Alcohol, dto.Happiness, dto.Fatigue, dto.Money);
        await _context.SaveChangesAsync();
        return valera;
    }

    public async Task<Valera?> ExecuteActionAsync(
        int id,
        Action<Valera> action)
    {
        var valera = await _context.Valeras.FindAsync(id);

        if (valera == null)
        {
            return null;
        }

        action(valera);

        await _context.SaveChangesAsync();

        return valera;
    }
}
