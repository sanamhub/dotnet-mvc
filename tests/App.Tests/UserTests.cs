using App.Base.Configurations;
using App.Base.Exceptions;
using App.Base.Repositories;
using App.Data;
using App.User.Configurations;
using App.User.Dtos;
using App.User.Exceptions;
using App.User.Services.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public sealed class UserTests : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly ServiceProvider _provider;
    private readonly IServiceScope _scope;
    private readonly IUserService _users;

    public UserTests()
    {
        _connection.Open();

        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        services.AddScoped<DbContext>(x => x.GetRequiredService<AppDbContext>());
        services.AddBase();
        services.AddUser();

        _provider = services.BuildServiceProvider();
        _scope = _provider.CreateScope();
        _scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
        _users = _scope.ServiceProvider.GetRequiredService<IUserService>();
    }

    public void Dispose()
    {
        _scope.Dispose();
        _provider.Dispose();
        _connection.Dispose();
    }

    private static UserDto Sam => new("sam", "sam@example.com", "a long password");

    [Fact]
    public async Task A_registered_user_can_log_in()
    {
        await _users.RegisterAsync(Sam);

        await _users.LoginAsync(Sam);
    }

    [Fact]
    public async Task Login_fails_with_a_wrong_password()
    {
        await _users.RegisterAsync(Sam);

        await Assert.ThrowsAnyAsync<BaseException>(() => _users.LoginAsync(Sam with { Password = "wrong" }));
    }

    [Fact]
    public async Task Login_fails_for_an_unknown_email() =>
        await Assert.ThrowsAsync<UserNotExistsException>(() => _users.LoginAsync(Sam));

    [Fact]
    public async Task Email_and_username_must_each_be_new()
    {
        await _users.RegisterAsync(Sam);

        await Assert.ThrowsAsync<EmailAlreadyExistsException>(() => _users.RegisterAsync(Sam with { Username = "other" }));
        await Assert.ThrowsAsync<UsernameAlreadyExistsException>(() => _users.RegisterAsync(Sam with { Email = "other@example.com" }));
    }

    [Fact]
    public async Task The_password_is_stored_hashed()
    {
        await _users.RegisterAsync(Sam);

        var context = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var stored = await context.Database
            .SqlQueryRaw<string>("SELECT password AS Value FROM users")
            .SingleAsync(TestContext.Current.CancellationToken);

        Assert.NotEqual(Sam.Password, stored);
    }

    [Fact]
    public async Task Repository_reads_do_not_track_unless_asked()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var context = new NoteContext(new DbContextOptionsBuilder().UseSqlite("Data Source=:memory:").Options);
        await context.Database.OpenConnectionAsync(cancellationToken);
        await context.Database.EnsureCreatedAsync(cancellationToken);
        var repository = new Repository<Note>(context);
        await repository.BulkInsertAsync([new Note()], cancellationToken);
        context.ChangeTracker.Clear();

        var read = Assert.Single(await repository.GetAsync(cancellationToken: cancellationToken));
        Assert.Empty(context.ChangeTracker.Entries());
        Assert.NotNull(repository.GetById(read.Id));
        context.ChangeTracker.Clear();

        await repository.BulkDeleteAsync([read], cancellationToken);
        Assert.Equal(0, await repository.GetCountAsync(cancellationToken: cancellationToken));
    }

    [Fact]
    public void Migrations_match_the_model()
    {
        using var context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql("Host=unused").Options);

        Assert.False(context.Database.HasPendingModelChanges());
    }

    private sealed class Note
    {
        public long Id { get; set; }
    }

    private sealed class NoteContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Note> Notes => Set<Note>();
    }
}
