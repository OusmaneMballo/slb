# Managing a local database with a plugin

In this tutorial we will explain step by step how your plugin can use SQLite database with some code examples.

For this tutorial we will use the Helloworld-Plugin and we will cover:

- Add SQLite to the plugin project
- Create the SQLite database in the plugin
- Add Items and getting Items in the SQLite database

## Add SQLite to the project

Open your Visual Studio, go to the Nuget Package Management and install the following dependencies

```CODE
Microsoft.EntityFrameworkCore

Microsoft.EntityFrameworkCore.Design

Microsoft.EntityFrameworkCore.Sqlite

Microsoft.EntityFrameworkCore.Tools
```

## Create the SQLite database

Create an object you will save into the database. Create a class named `Item`

```C# title="C#" linenums="1"
public class Item
{

    public string Id { get; }
    public string Name { get; set; }

    public Item(string name)
    { 
        Id = Guid.NewGuid().ToString();
        Name = name;
    }
}
```

Create a new folder `Configuration` in the plugin project and add a new file `ItemConfiguration.cs`

```C# title="C#" linenums="1"
public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(30);
    }
}
```

Create another folder `Data` in the plugin project and add a new file `SqliteDatabase.cs`

```C# title="C#" linenums="1"
public static class SqliteDatabase
{
    public static readonly string DirectoryPath = InitializeDirectory();
    public static readonly string Name = "helloworld.db";

    public static string GetFilePath(IConfiguration configuration)
    {
        var dataFolder = configuration["dataFolder"];
        return string.IsNullOrWhiteSpace(dataFolder) ? Path.Combine(DirectoryPath, Name) : Path.Combine(dataFolder, Name);
    }

    private static string InitializeDirectory() => new FileInfo(typeof(SqliteDatabase).Assembly.Location).DirectoryName;
}
```

Create a new class named `DatabaseContext.cs` and past the following

```C# title="C#" linenums="1"
public class DatabaseContext : DbContext
{
    public DbSet<Item> Items { get; set; }
    
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options){ }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new ItemConfiguration());
    }
}
```

At the root of the plugin project create a new class `DatabaseManager.cs` and copy the code

```C# title="C#" linenums="1"
public static class DatabaseManager
{
    public static WebApplication Migrate(this WebApplication host)
    {
        using var scope = host.Services.CreateScope();
        using var databaseContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        databaseContext.Database.Migrate();

        return host;
    }
}
```

In the `Program.cs` file of the plugin add the following code

```C# title="C#"
builder.Services.AddDbContext<DatabaseContext>(x => x.UseSqlite($"Data Source={SqliteDatabase.GetFilePath(builder.Configuration)}"));

app.SetupMiddleware()
    .AddSystemEndpoints()
    .Migrate()
    .Go();
```

In Visual C# prompt type the folling commands to create the SQLite database an enable migrations.

```TXT
Enable-Migrations

Add-Migration InitialCreate

Update-Database
```

in your plugin project new files related to the `SQLite` database should appears

![SQLite creation](./attachments/db-creation.png)

## Add Item and getting Items in the SQLite database

Create a new folder `Repositories`. In this folder,

Create the `IRepository.cs` interface and copy the following code

```C# title="C#" linenums="1"
public interface IRepository<TEntity> where TEntity : class
    {
        Task<TEntity> GetByIdAsync(string id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task AddAsync(TEntity entity);
        void UpdateAsync(TEntity entity);
        void Delete(TEntity entity);
    }
```

Create the implementation `ItemRepository.cs` of the `IRepository` interface.

```C# title="C#" linenums="1"
public class ItemRepository : IRepository<Item>
{
    private readonly DatabaseContext _context;

    public ItemRepository(DatabaseContext context) => _context = context;

    public async Task AddAsync(Item entity)
    {
        if(entity == null) throw new ArgumentNullException(nameof(entity));

        await _context.Items.AddAsync(entity);
        _context.SaveChanges();
    }

    public void Delete(Item entity) => throw new NotImplementedException();


    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        return await _context.Items.ToListAsync();
    }
    public async Task<Item> GetByIdAsync(string id)
    {
        if (id == null) throw new ArgumentNullException(nameof(id));

        return await _context.Items.FirstOrDefaultAsync(i => i.Id == id);
    }


    public void UpdateAsync(Item entity) => throw new NotImplementedException();
}
```

In the same NameSpace create a `ItemDto` with the following attributes

```C# title="C#"
public class ItemDto
{
    public string Name { get; set; }

    public ItemDto(string name) => Name = name;
}
```

In the main `Program.cs` file inject the repository service

```C# title="C#" linenums="1"
builder.Services.AddTransient<IRepository<Item>, ItemRepository>();
```

In your controller file `HelloworldController.cs`, inject the IRepository service

```C# title="C#" linenums="1"
private static List<Message> _listMessage = new();

private readonly IRepository<Item> _itemRepository;
public HelloworldController(IRepository<Item> repository)
{
    _itemRepository = repository;
}
```

you can then add the 2 functions `GetItems` and `AddItem(ItemDto request)`.

```C# title="C#" linenums="1"
[HttpGet("items")]
public ActionResult<IEnumerable<Item>> GetItems()
{
    return Ok(_itemRepository.GetAllAsync().Result);
}

[HttpPost("items")]
public ActionResult<IEnumerable<Item>> AddItem(ItemDto request)
{
    var item = new Item(request.Name);
    _itemRepository.AddAsync(item);

    return Ok(_itemRepository.GetAllAsync().Result);
}
```

You can now build and execute you new plugin that uses a SQLite database.
You can test it with `Postmam` or `Insomnia`

![Database request](./attachments/database-request.png)

## Tools

You can inspect your SQLite databases using the tools listed [Here](../how-to/view-sqlite-db.md)

## References

- `https://docs.microsoft.com/en-us/ef/core/cli/dotnet`
- `https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/?tabs=dotnet-core-cli#create-your-first-migration`
