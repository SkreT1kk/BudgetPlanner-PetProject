using System.Data.Common;
using Microsoft.EntityFrameworkCore;
namespace BudgetPlanerWeb.Data;
public class BudgetContext : DbContext
{
    public DbSet<BudgetEntry> BudgetEntries {get; set;} //Будем добалвлять записи и читать историю
    public BudgetContext(DbContextOptions<BudgetContext> options) : base(options)
    {
        
    }
}