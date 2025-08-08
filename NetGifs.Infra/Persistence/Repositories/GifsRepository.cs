using System;
using Microsoft.EntityFrameworkCore;
using NetGifs.Domain.Entities;
using NetGifs.Domain.Repositories;
using NetGifs.Infra.Persistence.Context;

namespace NetGifs.Infra.Persistence.Repositories;

public class GifsRepository : IRepository
{
    private readonly NetGifsDbContext _context;

    public GifsRepository(NetGifsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public DbSet<Gifs> Gifs => _context.Gifs;
    
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
