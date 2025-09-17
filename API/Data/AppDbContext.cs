using System;
using API.entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace API.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
   public DbSet<AppUser> Users { get; set;}
}
