using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BlazorStackDemo.Core.Entities;
using BlazorStackDemo.Core.Interfaces;
using BlazorStackDemo.Web.Components;
using BlazorStackDemo.Web.Components.Account;
using BlazorStackDemo.Web.Data;
using BlazorStackDemo.Web.Services;
using Microsoft.Data.Sqlite;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add inside builder.Services setup:
builder.Services.AddMudServices();

builder.Services.AddScoped<ISupportTicketOperations, SupportTicketOperations>();
builder.Services.AddScoped<IDevelopmentTaskOperations, DevelopmentTaskOperations>();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("SupportAgentOrSupervisor", policy => policy.RequireRole("SupportAgent", "Supervisor"));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
var databasePath = new SqliteConnectionStringBuilder(connectionString).DataSource;
if (!string.IsNullOrWhiteSpace(databasePath) && databasePath != ":memory:")
{
    var databaseDirectory = Path.GetDirectoryName(Path.GetFullPath(databasePath));
    if (!string.IsNullOrEmpty(databaseDirectory))
    {
        Directory.CreateDirectory(databaseDirectory);
    }
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount =
            builder.Configuration.GetValue<bool?>("Identity:RequireConfirmedAccount") ?? builder.Environment.IsProduction();
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/health", async (ApplicationDbContext db, CancellationToken cancellationToken) =>
    await db.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "Healthy" })
        : Results.StatusCode(StatusCodes.Status503ServiceUnavailable))
    .AllowAnonymous();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await db.Database.MigrateAsync();

    foreach (var roleName in new[] { "SupportAgent", "Supervisor" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create the {roleName} role: {string.Join(", ", result.Errors.Select(error => error.Description))}");
            }
        }
    }

    if (!await db.SupportTickets.AnyAsync())
    {
        var createdAt = DateTime.UtcNow;
        db.SupportTickets.AddRange(
            new()
            {
                Reference = "SUP-1042",
                CustomerName = "Mina Patel",
                Subject = "Unable to reset account password",
                Description = "The password reset link expires before it can be used.",
                Status = "Open",
                Priority = TicketPriority.High,
                CreatedAtUtc = createdAt.AddHours(-2),
                AssignedTo = "Jordan Lee"
            },
            new()
            {
                Reference = "SUP-1041",
                CustomerName = "Daniel Brooks",
                Subject = "Report export is missing recent entries",
                Description = "The weekly activity export does not include updates made this morning.",
                Status = "In progress",
                Priority = TicketPriority.Normal,
                CreatedAtUtc = createdAt.AddHours(-8),
                AssignedTo = "Alex Morgan"
            },
            new()
            {
                Reference = "SUP-1039",
                CustomerName = "Aisha Khan",
                Subject = "Update notification preferences",
                Description = "Please help turn off email alerts for completed requests.",
                Status = "Resolved",
                Priority = TicketPriority.Low,
                CreatedAtUtc = createdAt.AddDays(-1),
                AssignedTo = "Taylor Chen"
            });
        await db.SaveChangesAsync();
    }

    if (!await db.DevelopmentTasks.AnyAsync())
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var updatedAt = DateTime.UtcNow;
        db.DevelopmentTasks.AddRange(
            new()
            {
                Key = "DEV-214",
                Title = "Add rate limiting to the public API",
                Project = "Platform API",
                Assignee = "Jordan Lee",
                Status = "In progress",
                Priority = TaskPriority.Urgent,
                StoryPoints = 5,
                DueDate = today.AddDays(1),
                UpdatedAtUtc = updatedAt.AddHours(-1)
            },
            new()
            {
                Key = "DEV-213",
                Title = "Improve ticket search query performance",
                Project = "Support Console",
                Assignee = "Alex Morgan",
                Status = "In review",
                Priority = TaskPriority.High,
                StoryPoints = 3,
                DueDate = today.AddDays(2),
                UpdatedAtUtc = updatedAt.AddHours(-3)
            },
            new()
            {
                Key = "DEV-212",
                Title = "Add integration tests for CSV export",
                Project = "Reporting API",
                Assignee = "Taylor Chen",
                Status = "To do",
                Priority = TaskPriority.Normal,
                StoryPoints = 5,
                DueDate = today.AddDays(5),
                UpdatedAtUtc = updatedAt.AddHours(-5)
            },
            new()
            {
                Key = "DEV-211",
                Title = "Replace legacy authentication token flow",
                Project = "Identity Service",
                Assignee = "Sam Rivera",
                Status = "In progress",
                Priority = TaskPriority.High,
                StoryPoints = 8,
                DueDate = today.AddDays(4),
                UpdatedAtUtc = updatedAt.AddHours(-7)
            },
            new()
            {
                Key = "DEV-210",
                Title = "Document deployment health checks",
                Project = "Platform API",
                Assignee = "Mina Patel",
                Status = "Done",
                Priority = TaskPriority.Low,
                StoryPoints = 2,
                DueDate = today.AddDays(-1),
                UpdatedAtUtc = updatedAt.AddDays(-1)
            },
            new()
            {
                Key = "DEV-209",
                Title = "Add keyboard navigation to admin sidebar",
                Project = "Support Console",
                Assignee = "Daniel Brooks",
                Status = "To do",
                Priority = TaskPriority.Normal,
                StoryPoints = 3,
                DueDate = today.AddDays(6),
                UpdatedAtUtc = updatedAt.AddDays(-1)
            },
            new()
            {
                Key = "DEV-208",
                Title = "Build ticket status summary widget",
                Project = "Support Console",
                Assignee = "Aisha Khan",
                Status = "Done",
                Priority = TaskPriority.Normal,
                StoryPoints = 3,
                DueDate = today.AddDays(-2),
                UpdatedAtUtc = updatedAt.AddDays(-2)
            },
            new()
            {
                Key = "DEV-207",
                Title = "Refresh component theme tokens",
                Project = "Design System",
                Assignee = "Chris Walker",
                Status = "To do",
                Priority = TaskPriority.Low,
                StoryPoints = 2,
                DueDate = today.AddDays(8),
                UpdatedAtUtc = updatedAt.AddDays(-2)
            });
        await db.SaveChangesAsync();
    }
}

app.Run();
