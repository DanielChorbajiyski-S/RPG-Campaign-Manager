# RPG-Campaign-Manager
This is my final project. 

## How to run

### Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (LTS)
- SQL Server: your own installation, or one running in Docker (see step 1)
- The EF Core command-line tool: `dotnet tool install --global dotnet-ef`

All commands below are run from the `CampaignManager` folder (the one containing `CampaignManager.slnx`).

### 1. Start a SQL Server (skip if you already have one)
With Docker installed, this starts SQL Server on port 1433. Choose your own password (at least 8 characters, with upper case, lower case, a digit and a symbol):

```
docker run -d --name campaignmanager-sql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Set your connection string
The connection string is not stored in the repository. Each person sets their own with .NET User Secrets, which keeps it on their own computer:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=RPGCampaignManagerDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;" --project CampaignManager.API
```

Use the same port and password as in step 1, or the details of your own SQL Server.

### 3. Create the database
This creates the database and fills it with the seed data:

```
dotnet ef database update --project CampaignManager.Infrastructure --startup-project CampaignManager.API
```

### 4. Run the API
```
dotnet dev-certs https --trust
dotnet run --project CampaignManager.API --launch-profile https
```

The API runs on `https://localhost:7034`.

### 5. Run the client
In a second terminal:

```
cd CampaignManager.Client
npm install
npm run dev
```

Open the address Vite prints (usually `http://localhost:5173`).



Copyright © 2026. All rights reserved.

No permission is granted to use, copy, modify, or redistribute this software without prior written permission from the copyright holder.
