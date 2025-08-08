using System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NetGifs.Domain.Entities;

namespace NetGifs.Infra.Persistence.Context;

public class NetGifsDbContext : IdentityDbContext
{
    public NetGifsDbContext(DbContextOptions<NetGifsDbContext> options) : base(options) { }
    
    public DbSet<Gifs> Gifs { get; set; }
}
