using BusinessLogic;
using BusinessLogic.Services;
using BusinessLogic.Solid;
using BusinessLogic.violateSolid;
using BusinessLogic.violateSolid.Services;
using Infrastracture.Model;
using Infrastracture.Notification;
using Infrastracture.Repository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddTransient<Customer>();
        services.AddTransient<Order>();
        services.AddTransient<INotification,SmsNotification>();
        services.AddTransient<INotification,EmailNotification>();
        services.AddTransient<NotificationService>();
        
        services.AddTransient<IUserService,BusinessLogic.violateSolid.Services.EmployeeService>();
       // services.AddTransient<IUserService,CustomerService>();
        
        services.AddTransient<ICustomerService,BusinessLogic.Solid.Services.CustomerService>();
        services.AddTransient<IEmployeeService,BusinessLogic.Solid.Services.EmployeeService>();
        services.AddScoped<OrderRepository>();
        services.AddScoped<CustomerRepository>();
        services.AddScoped<EmployeeRepository>();
        services.AddScoped<TransactionRepository>();
    })
    .Build();

using var scope = host.Services.CreateScope();
var runner = scope.ServiceProvider.GetRequiredService<AppRunner>();
await runner.RunAsync();