Migrations are intentionally not checked in as generated binary/model snapshots in this starter package.

After installing the .NET 10 SDK and EF Core CLI, run:

dotnet tool install --global dotnet-ef

dotnet ef migrations add InitialCreate \
  --project src/SaaS.Infrastructure \
  --startup-project src/SaaS.Api \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project src/SaaS.Infrastructure \
  --startup-project src/SaaS.Api
