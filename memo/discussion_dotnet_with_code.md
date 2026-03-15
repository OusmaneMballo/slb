# Discussion: Concepts en .NET et ASP.NET Core

## Q1: C'est quoi la différence entre IEnumerable et IQueryable en C# .Net?

En C#/.NET, `IEnumerable` et `IQueryable` servent tous les deux à représenter des collections de données qu’on peut parcourir, mais ils ont des différences fondamentales dans leur fonctionnement et leurs usages.

- **`IEnumerable`** : Exécution en mémoire, idéal pour les collections déjà chargées.
Les requêtes LINQ (`Where`, `Select`, etc.) s'exécutent côté client c’est-à-dire en mémoire, après avoir chargé toutes les données.
Coté performance, les `IEnumerable` ne sont pas optimal si la source de données est volumineuse (exemple : une base de données), car tout est récupéré avant d’être filtré.

- **`IQueryable`** : Exécution déléguée à la source de données (ex: SQL ).
Les requêtes sont traduites (ex: en SQL) via Entity Framework et exécutées côté serveur. Les `IQuerable` sont bien plus efficace pour les grandes sources externes, car seule la donnée filtrée est ramenée.

### Exemple :

``` csharp
IEnumerable<Customer> customers = db.Customers.ToList(); // Chargé en mémoire

IQueryable<Customer> customers = db.Customers; // Pas encore exécuté
var filtered = customers.Where(c => c.City == "Paris"); // Traduit en SQL
var result = filtered.ToList(); // Exécution SQL: SELECT * FROM Customers WHERE City = 'Paris'
// Ici, seuls les clients parisiens sont ramenés de la base, ce qui est bien plus performant.
```

------------------------------------------------------------------------

## Q2: Que signifie LINQ?

**R:**\
LINQ = **Language Integrated Query**. Permet d'écrire des requêtes
intégrées dans C# de manière fortement typée. Il unifie les accès aux
données (collections, SQL, XML, etc.).

### Exemple :

``` csharp
//Syntaxe de requête (style SQL)
var result = from p in products
             where p.Price > 50
             orderby p.Name
             select p;


//Syntaxe de méthode (chaînage)
var result = customers
             .Where(c => c.City == "Paris")
             .OrderBy(c => c.Name);

```
------------------------------------------------------------------------

- **LINQ to Objects** → pour les collections en mémoire (List, Array, etc.)
- **LINQ to SQL** → traduit en SQL et exécuté sur une base de données
- **LINQ to Entities** → pour Entity Framework, souvent utilisé avec IQueryable


## Q3: Comment le Garbage Collector marche dans le .NET CLR?

**R:**\
Le Garbage Collector (GC) dans le .NET CLR (Common Language Runtime) est un mécanisme automatique de gestion de la mémoire qui libère la mémoire des objets qui ne sont plus utilisés par l’application.
Il évite aux développeurs d’avoir à gérer manuellement l’allocation et la libération de mémoire (comme en C/C++ avec malloc/free).

1. **Allocation des objets**
    - Quand tu crées un objet `(new)`, il est placé dans le tas managé (managed heap).
    - Le CLR réserve un grand bloc de mémoire pour ce tas.
    - L’allocation est très rapide (presque juste un "pointeur qui avance").
2. **Racines (roots)**
    Le GC détermine si un objet est encore utilisé en suivant les références accessibles depuis :
    - Les variables locales dans la pile (stack)
    - Les paramètres de méthode
    - Les objets statiques
    - Les références de threads
    Tout objet atteignable par ce graphe de références est considéré comme vivant.
3. **Collecte**
    Quand la mémoire devient insuffisante, le GC se déclenche :
    - `Marquage (Mark)` : Le GC explore toutes les racines et marque les objets atteignables.
    - `Balayage (sweep)` : Les objets non marqués sont considérés comme inutilisés et leur mémoire devient libérable.
    - `Compactage (Compaction)` : Le GC déplace les objets vivants pour qu’ils soient contigus en mémoire → cela réduit la fragmentation.
4. **Generations**
    - Gen 0 : objets jeunes (courte durée de vie, ex. variables locales)
    - Gen 1 : objets qui ont survécu à un GC dans Gen 0
    - Gen 2 : objets de longue durée de vie (ex. singletons, cache)
5. **Large Object Heap (LOH)**
    - Les objets > 85 KB sont stockés dans un tas séparé.
    - Ils ne sont pas compactés souvent (car déplacer des gros objets est coûteux).

------------------------------------------------------------------------

## Q4: C'est quoi async/await et comment ça peut augmenter les performances ?

**R:**\
En C#/.NET, les mots-clés `async` et `await` sont liés à la programmation **asynchrone**. Ils ne rendent pas le code "plus rapide" directement, mais ils permettent d’utiliser les ressources (threads, CPU, I/O) de manière beaucoup plus efficace, ce qui améliore les performances globales d’une application, surtout quand il y a beaucoup d’attente (I/O, réseau, disque…).
- `async` : utilisé pour déclarer une méthode asynchrone. Une telle méthode retourne généralement un `Task` ou `Task<T>`.
- `await` : suspend l’exécution d’une méthode asynchrone jusqu’à ce que la tâche attendue soit terminée, sans bloquer le thread.

### Exemple :

``` csharp
public async Task<string> GetDataAsync()
{
    using var client = new HttpClient();
    var response = await client.GetStringAsync("https://api.example.com/data");
    return response;
}
```

------------------------------------------------------------------------

## Q5: Explique le Dependency Injection (DI) en .NET Core.

**R:**\
Dependency Injection est une forme d’Inversion de Control (IoC). L’idée est que tes classes ne créent pas elles-mêmes leurs dépendances, mais qu’elles les reçoivent de l’extérieur (injection).
Cela permet :

   - de découpler les classes
   - de faciliter les tests unitaires (on peut injecter des "mocks"),
   - de rendre le code plus flexible et maintenable.

### Exemple :

``` csharp
builder.Services.AddScoped<IProductService, ProductService>();

public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_service.GetAll());
}
```
- **Durrées de vie des services (lifetime) :**
    - `Transient` : une nouvelle instance à chaque injection (AddTransient)
    - `Scoped` : une instance unique par requête HTTP (AddScoped)
    - `Singleton` : pour un cache partagé ou une config.

------------------------------------------------------------------------

## Q6: Difference entre ref, out, and in paramètres en C# ?

**R:**\
- `ref` : passé par référence, doit être initialisé avant et modifiable.
- `in` : passé par référence, doit être initialisé avant et **lecture seule**.
- `out` : passé par référence, non initialisé, **doit être assigné**
dans la méthode.

### Exemple 1 ref :

``` csharp
void Increment(ref int number)
{
    number++;
}

int x = 10;
Increment(ref x);
Console.WriteLine(x); // 11
```

### Exemple 2 in :

``` csharp
void PrintPoint(in Point p)
{
    // p.X = 100; // ❌ Erreur : in = lecture seule
    Console.WriteLine($"X: {p.X}, Y: {p.Y}");
}

struct Point { public int X; public int Y; }

Point pt = new Point { X = 3, Y = 4 };
PrintPoint(in pt); // Pas de copie, juste passage par ref
```

### Exemple 3 out :

``` csharp
void GetCoordinates(out int x, out int y)
{
    x = 5;
    y = 10;
}

GetCoordinates(out int a, out int b);
Console.WriteLine($"{a}, {b}"); // 5, 10
```
------------------------------------------------------------------------

## Q7: Quelle est la différence entre ControllerBase vs Controller?

**R:**\
- `ControllerBase` : base minimale, idéale pour les **API REST**. Donne l'accés au `HttpContect`, au mecanise de model binding, validation et attribut de routage.

### Exemple :

``` csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        if (id <= 0) return BadRequest();
        return Ok(new { Id = id, Name = "Produit Test" });
    }
}

```

- `Controller` : hérite de `ControllerBase`, ajoute la gestion des
**vues Razor** avec les controllers MVC. Fournit en plus :
    - La propriété `ViewBag`, `ViewData`, `TempData`
    - La méthode `View()` pour retourner une vue
    - La méthode `PartialView()` pour des vues partielles
    - `File()` pour renvoyer un fichier, etc.

### Exemple :

``` csharp
public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Message = "Bienvenue !";
        return View(); // Retourne une vue Razor (Index.cshtml)
    }
}


```
------------------------------------------------------------------------

## Q8: C'est quoi le Global exception handling ?

**R:**\
Gestion centralisée des exceptions. Permet de logger et renvoyer une
réponse cohérente.

### Exemple avec middleware :

``` csharp
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("Une erreur est survenue.");
    });
});
```

------------------------------------------------------------------------

## Q9: Middleware pipeline comment ça marche?

**R:**\
- Le pipeline est une chaîne de middlewares.\
- Chaque middleware peut exécuter du code **avant et après** le
suivant.\
- Méthodes : `Use`, `Run`, `Map`.

### Exemple :

``` csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("Middleware 1 avant");
    await next();
    Console.WriteLine("Middleware 1 après");
});

app.Run(async context =>
{
    await context.Response.WriteAsync("Réponse finale");
});
```

------------------------------------------------------------------------

## Q10: Les Action Filters c'est quoi ?

**R:**\
Filtres MVC qui s'exécutent **avant/après** une action de contrôleur.\
- Utiles pour logging, validation, audit.

### Exemple :

``` csharp
public class LogActionFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("Avant action");
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("Après action");
    }
}
```

------------------------------------------------------------------------

## Q11: La différence entre gRPC vs REST ?

**R:**\
- **REST** : HTTP/1.1, JSON, lisible, largement utilisé.\
- **gRPC** : HTTP/2, Protobuf (binaire, rapide), fortement typé,
supporte le streaming.

### Exemple REST :

``` http
GET /api/products/1
{
  "id": 1,
  "name": "Produit Test",
  "price": 10.5
}
```

### Exemple gRPC (.proto) :

``` proto
service ProductService {
  rpc GetProduct(ProductRequest) returns (ProductResponse);
}

message ProductRequest { int32 id = 1; }
message ProductResponse { int32 id = 1; string name = 2; double price = 3; }
```

------------------------------------------------------------------------

## Q12: Quelles sont les stratégies de Caching?

**R:**\
- **In-Memory Cache** (rapide, local au serveur).\
- **Distributed Cache** (Redis, SQL, multi-serveur).\
- **Response Caching** (mise en cache des réponses HTTP).\
- **Client/Proxy Cache** (headers HTTP : Cache-Control, ETag).\
- **CDN Cache** (contenus statiques).\
- **Expiration absolue ou glissante**.

### Exemple In-Memory :

``` csharp
public class ProductService
{
    private readonly IMemoryCache _cache;
    public ProductService(IMemoryCache cache) { _cache = cache; }

    public Product GetProduct(int id)
    {
        return _cache.GetOrCreate($"product_{id}", entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return LoadProductFromDatabase(id);
        });
    }
}
```

### Exemple Distributed (Redis) :

``` csharp
await _distributedCache.SetStringAsync("product_1", jsonData);
var cachedData = await _distributedCache.GetStringAsync("product_1");
```

------------------------------------------------------------------------
