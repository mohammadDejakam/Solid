using Infrastracture.Model;
using Microsoft.EntityFrameworkCore;

namespace Infrastracture.Context;

public class AppContext: DbContext
{
    public AppContext(DbContextOptions<AppContext> options)
        : base(options)
    {
    }
    public DbSet<Customer> Users => Set<Customer>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Message> Messages => Set<Message>();

}