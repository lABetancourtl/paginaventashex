using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Identity.Application.Addresses.Dtos;
using PaginaVentasNet.Api.Modules.Identity.Application.Addresses.Ports;
using PaginaVentasNet.Api.Modules.Identity.Domain;

namespace PaginaVentasNet.Api.Modules.Identity.Infrastructure;

public class DireccionRepository : IDireccionRepository
{
    private readonly AppDbContext _context;
    private Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? _transaction;


    public DireccionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Direccion direccion)
    {
        await _context.Direcciones.AddAsync(direccion);
    }

    public async Task<List<DireccionResponseDto>> GetByUsuarioIdAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        return await _context.Direcciones
            .Where(d => d.UsuarioId == usuarioId)
            .Include(d => d.Departamento)
            .Include(d => d.Municipio)
            .OrderByDescending(d => d.EsPrincipal)
            .ThenBy(d => d.CreadoEn)
            .Select(d => new DireccionResponseDto
            {
                Id = d.Id,
                DepartamentoCodigo = d.DepartamentoCodigo,
                DepartamentoNombre = d.Departamento!.Nombre,
                MunicipioCodigo = d.MunicipioCodigo,
                MunicipioNombre = d.Municipio!.Nombre,
                DireccionTexto = d.DireccionTexto,
                InformacionAdicional = d.InformacionAdicional,
                Barrio = d.Barrio,
                NombreQuienRecibe = d.NombreQuienRecibe,
                EsPrincipal = d.EsPrincipal
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Direccion?> GetEntityByIdAsync(int id)
    {
        return await _context.Direcciones.FindAsync(id);
    }

    public async Task<Direccion?> GetPrincipalByUsuarioIdAsync(int usuarioId)
    {
        return await _context.Direcciones
            .Where(d => d.UsuarioId == usuarioId && d.EsPrincipal)
            .FirstOrDefaultAsync();
    }

    public Task RemoveAsync(Direccion direccion)
    {
        _context.Direcciones.Remove(direccion);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<string> GetDepartamentoNombreAsync(int departamentoCodigo)
    {
        var nombre = await _context.Departamentos
            .Where(d => d.Codigo == departamentoCodigo)
            .Select(d => d.Nombre)
            .FirstOrDefaultAsync();
        return nombre ?? string.Empty;
    }

    public async Task<string> GetMunicipioNombreAsync(int municipioCodigo)
    {
        var nombre = await _context.Municipios
            .Where(m => m.Codigo == municipioCodigo)
            .Select(m => m.Nombre)
            .FirstOrDefaultAsync();
        return nombre ?? string.Empty;
    }   

    public async Task<IDisposable> BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
        return _transaction;
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction is not null)
            await _transaction.CommitAsync();
    }

    public Task DetachAsync(Direccion direccion)
    {
        _context.Entry(direccion).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
        return Task.CompletedTask;
    }
}