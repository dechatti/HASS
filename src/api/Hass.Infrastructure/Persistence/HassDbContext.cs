using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

using Hass.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hass.Infrastructure.Persistence;

public class HassDbContext(DbContextOptions<HassDbContext> options) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HassDbContext).Assembly);
    }
}
