using InsuranceQuote.Models;
using Microsoft.EntityFrameworkCore;

namespace InsuranceQuote.Data;

public class InsuranceContext(DbContextOptions<InsuranceContext> options)
    : DbContext(options)
{
    public DbSet<Insuree> Insurees => Set<Insuree>();
}
