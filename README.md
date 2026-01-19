# microservices-cqrs
# .NET Microservices CQRS Template

Enterprise-grade microservices template using:
- .NET 8
- CQRS + MediatR
- Clean Architecture
- Docker
- RabbitMQ
- API Gateway (YARP)

CQRS Best Practices

✔ Separate Read DB and Write DB
✔ No business logic in Controllers
✔ Use Domain Events
✔ Use Event Bus for sync between services
✔ Use Outbox Pattern
✔ Use Saga Pattern for transactions

Step  — Install Packages
dotnet add package MediatR.Extensions.Microsoft.DependencyInjection
dotnet add package Swashbuckle.AspNetCore
dotnet add package MediatR
dotnet add package FluentValidation
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Dapper

Program.cs
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly));

# Db

builder.Services.AddDbContext<ECommDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

# MediatR

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly));

# Fluent Validation

builder.Services.AddValidatorsFromAssembly(typeof(Validator).Assembly);

# Pipeline

builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddScoped<IOrderService, OrderService>();

# Repository
builder.Services.AddScoped<IOrderRepository, OrderRepository>();


"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=ECommServiceDb;Trusted_Connection=True;TrustServerCertificate=True"
},

## Run Project
docker-compose up --build
## Services
- API Gateway → http://localhost:7000
- Order API → http://localhost:5001
- RabbitMQ UI → http://localhost:15672
<img width="422" height="396" alt="image" src="https://github.com/user-attachments/assets/e1a7a615-b486-4e07-97d3-a5917505353d" />

