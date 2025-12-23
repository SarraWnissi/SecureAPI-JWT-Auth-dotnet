🚀 SecureAPI-JWT-Auth
[![ASP.NET Core]
✨ Fonctionnalités Principales
// ✅ Inscription complète avec rôles automatiques
POST /api/auth/register → Token JWT instantané

// ✅ Login sécurisé
POST /api/auth/login → { "token": "eyJhbGciOiJIUzI1Ni...", "roles": ["User"] }

// ✅ Protection endpoints
[Authorize] → Tout utilisateur connecté
[Authorize(Roles = "Admin")] → Admin seulement

// ✅ Swagger avec bouton Authorize Bearer
https://localhost:7xxx/swagger → Testez en 1 clic !
👥 Gestion utilisateurs : Inscription, login, assignation rôles

🔐 JWT complet : Header + Payload + Signature (HMAC SHA256)

🛡️ Protection : [Authorize] + rôles (User/Admin)

📊 Swagger UI : Tests visuels avec bouton Authorize

🗄️ SQL Server : Entity Framework Core + migrations
🏗️ Architecture Pro


📁 SecureAPI_JWT/
├── Controllers/
│   ├── AuthController.cs     # /register /login /addrole
│   └── WeatherForecastController.cs  # [Authorize] tests
├── Models/
│   ├── ApplicationUser.cs    # + FirstName/LastName
│   ├── RegisterModel.cs
│   ├── TokenRequestModel.cs
│   └── AddRoleModel.cs
├── Services/
│   ├── IAuthService.cs
│   └── AuthService.cs        # RegisterAsync() + CreateJwtToken()
├── Helpers/
│   └── JWT.cs                # Key, Issuer, Audience, Duration
├── Data/
│   └── ApplicationDbContext.cs  # IdentityDbContext
├── appsettings.json          # DB + JWT config
└── Program.cs                # Services + JWT Bearer Middleware
Monolithique → Prêt microservices

🚀 Installation en 5 min
1. Clone & Ouvrir
bash
git clone https://github.com/votreusername/SecureAPI-JWT-Auth.git
code SecureAPI-JWT  # ou Visual Studio 2022
2. Packages NuGet (déjà inclus)
xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" />
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" />
<PackageReference Include="System.IdentityModel.Tokens.Jwt" />
3. Configurer appsettings.json
json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SecureAPI_JWT;Trusted_Connection=true;"
  },
  "JWT": {
    "Key": "sz8eI70dHBrjrIo89jnTW/rQyO1OvY0pAQ2wDKQZw/0=",
    "Issuer": "SecureApi",
    "Audience": "SecureApiUser", 
    "DurationInDays": 30
  }
}
4. Migrations DB
powershell
# Package Manager Console
Add-Migration InitialCreate
Update-Database
5. Lancer !
bash
dotnet run
# ou F5 dans Visual Studio
✅ URL Swagger : https://localhost:7xxx/swagger



🛠️ Stack Technique
Composant	Technologie
Framework	ASP.NET Core 8+
Auth	Identity + JWT Bearer
DB	SQL Server + EF Core
API Doc	Swagger/OpenAPI
Test	Postman + Swagger UI
🚀 Roadmap
✅ Auth JWT complète (Register/Login/Token)

✅ Rôles (User/Admin)

✅ Swagger Authorize

🔄 Refresh Tokens

🔄 Email Confirmation

🔄 Docker + CI/CD

⭐ Star ce repo si utile !
🐛 Issues & PRs bienvenues

<div align="center"> <b>Fait avec ❤️ pour les devs ASP.NET</b> </div>
