using BusinessLogic;
using BusinessLogic.Services;
using BusinessLogic.violateSolid;
using Infrastracture.Enum;
using Infrastracture.Model;

public class AppRunner
{
    private readonly IUserService _userService;

    public AppRunner(IUserService userService)
    {
        _userService = userService;
    }

    public Task RunAsync()
    {
        _userService.ChangePrice(11, new Order
        {
            Id = 11,
            Title = "شیر",
            Price = 100 - 000,
            Currency = Currency.IRR
        });
        
        return Task.CompletedTask;
    }
}