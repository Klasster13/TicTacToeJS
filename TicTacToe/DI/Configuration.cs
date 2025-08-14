using TicTacToe.DataSource.Repositories.Impl;
using TicTacToe.DataSource.Repositories;
using TicTacToe.Domain.Services.Impl;
using TicTacToe.Domain.Services;
using TicTacToe.DataSource.Service;
using TicTacToe.DataSource.Service.Impl;
using TicTacToe.Web.Controllers;
using TicTacToe.Web.Controllers.Impl;
using TicTacToe.DataSource.Storage;
using TicTacToe.DataSource.Storage.Impl;

namespace TicTacToe.DI;

public static class DependencyConfiguration
{
    public static IServiceCollection ConfigureServices(this IServiceCollection services)
    {
        services.AddSingleton<IGameStorage, GameStorage>();
        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IDataService, DataService>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IWebController, WebController>();

        return services;
    }
}