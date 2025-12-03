using Matchmaking.Application.Interfaces;
using Matchmaking.Application.Services;
using Matchmaking.Application.UseCases.Courts;
using Matchmaking.Application.UseCases.MatchRequests;
using Matchmaking.Application.UseCases.Users;
using Matchmaking.Domain.Dtos;
using Matchmaking.Domain.Enums;
using Matchmaking.Domain.Interfaces;
using Matchmaking.Infrastructure.Persistence;
using Matchmaking.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        // In-memory DB
        builder.Services.AddSingleton<InMemoryDatabase>();
        // ---------------------------
        // Repositories (in-memory)
        // ---------------------------
        builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
        builder.Services.AddSingleton<ICourtRepository, InMemoryCourtRepository>();
        builder.Services.AddSingleton<IAvailabilityRepository, InMemoryAvailabilityRepository>();
        builder.Services.AddSingleton<IMatchRequestRepository, InMemoryMatchRequestRepository>();
        builder.Services.AddSingleton<IInvitationRepository, InMemoryInvitationRepository>();

        // ---------------------------
        // Application Services
        // ---------------------------
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<ICourtService, CourtService>();
        builder.Services.AddScoped<IAvailabilityService, AvailabilityService>();
        builder.Services.AddScoped<IMatchRequestService, MatchRequestService>();
        builder.Services.AddScoped<IInvitationService, InvitationService>();

        // ---------------------------
        // UseCases (Users example)
        // ---------------------------
        builder.Services.AddScoped<CreateUserUseCase>();
        builder.Services.AddScoped<GetUserByIdUseCase>();
        builder.Services.AddScoped<GetAllUsersUseCase>();

        // ---------------------------
        // UseCases (Corts example)
        // ---------------------------
        builder.Services.AddScoped<CreateCourtUseCase>();
        builder.Services.AddScoped<GetCortsUseCase>();

        // ---------------------------
        // UseCases (MatchRequest example)
        // ---------------------------
        builder.Services.AddScoped<CreateMatchRequestUseCase>();
        builder.Services.AddScoped<GetAllMatchesUseCase>();
        builder.Services.AddScoped<GetPendingMatchesUseCase>();


        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        // Seed some default users in memory
        SeedUsers(app.Services);
        SeedCourts(app.Services);
        SeedMatches(app.Services);

        app.MapControllers();

        app.Run();




        // ---------------------------
        // Seed method

        void SeedUsers(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

            var users = new[]
            {
                new UserDto { Name = "Alice" },
                new UserDto { Name = "Bob" },
                new UserDto { Name = "Charlie" },
                new UserDto { Name = "David" }
            };

            foreach (var user in users)
            {
                userService.CreateAsync(user).Wait();
            }
        }

        void SeedCourts(IServiceProvider serviceProvider)
        {
            var scope = serviceProvider.CreateScope();
            var courtService = scope.ServiceProvider.GetRequiredService<ICourtService>();

            var courts = new[]
            {
        new CourtDto { Name = "Court 1", Location = "Central Park, 123 Main St" },
        new CourtDto { Name = "Court 2", Location = "Central Park, 125 Main St" },
        new CourtDto { Name = "Court 3", Location = "Riverside, 10 River Rd" },
        new CourtDto { Name = "Court 4", Location = "Riverside, 12 River Rd" },
        new CourtDto { Name = "Court 5", Location = "Downtown, 45 Market St" },
        new CourtDto { Name = "Court 6", Location = "Downtown, 47 Market St" },
        new CourtDto { Name = "Court 7", Location = "Uptown, 200 Elm St" },
        new CourtDto { Name = "Court 8", Location = "Uptown, 202 Elm St" },
    };

            foreach (var court in courts)
            {
                courtService.CreateAsync(court).Wait();
            }
        }
        void SeedMatches(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var matchService = scope.ServiceProvider.GetRequiredService<IMatchRequestService>();
            var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
            var courtService = scope.ServiceProvider.GetRequiredService<ICourtService>();

            // Get seeded users and courts
            var users = userService.GetAllAsync().Result.ToList();
            var courts = courtService.GetAllAsync().Result.ToList();

            if (!users.Any() || !courts.Any())
                return;

            var matches = new[]
            {
        new MatchRequestDto
        {
            HostUserId = users[0].Id,
            CourtId = courts[0].Id,
            MatchDate = DateTime.Today.AddDays(1),
            MatchTime = new TimeSpan(18,0,0),
            Duration = TimeSpan.FromHours(1),
            PlayersNeeded = 3,
            Status = MatchRequestStatus.Pending
        },
        new MatchRequestDto
        {
            HostUserId = users[1].Id,
            CourtId = courts[1].Id,
            MatchDate = DateTime.Today.AddDays(2),
            MatchTime = new TimeSpan(19,0,0),
            Duration = TimeSpan.FromHours(1),
            PlayersNeeded = 2,
            Status = MatchRequestStatus.Pending
        },
        new MatchRequestDto
        {
            HostUserId= users[2].Id,
            CourtId = courts[2].Id,
            MatchDate = DateTime.Today.AddDays(3),
            MatchTime = new TimeSpan(17 ,0,0),
            Duration = TimeSpan.FromHours(1.5),
            PlayersNeeded = 3,
            Status = MatchRequestStatus.Pending
        }
    };

            foreach (var match in matches)
            {
                matchService.CreateMatchRequestAsync(match).Wait();
            }
        }

    }
}