

using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddFilter(
    "Microsoft.AspNetCore.Authentication",
    LogLevel.Debug);
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme =
        CookieAuthenticationDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = 403;
        return Task.CompletedTask;
    };
})
.AddOpenIdConnect(options =>
{
    options.Authority =
        "http://localhost:8081/realms/college-realm";

    options.ClientId = "college-app";

    // Keep your actual regenerated Client Secret here.
    options.ClientSecret = builder.Configuration["Keycloak:ClientSecret"]
    ?? throw new InvalidOperationException("Keycloak Client Secret is missing.");
    options.ResponseType = "code";
    options.RequireHttpsMetadata = false;
    options.CorrelationCookie.SecurePolicy =
    CookieSecurePolicy.None;

    options.NonceCookie.SecurePolicy =
    CookieSecurePolicy.None;
    options.CorrelationCookie.SameSite =
    SameSiteMode.Lax;

    options.NonceCookie.SameSite =
    SameSiteMode.Lax;
    options.SaveTokens = true;
    options.Events.OnRemoteFailure = context =>
    {
    Console.WriteLine("REMOTE LOGIN ERROR: " + context.Failure);
    return Task.CompletedTask;
    };
    options.GetClaimsFromUserInfoEndpoint = true;

    options.Scope.Add("profile");
    options.Scope.Add("email");

    options.ClaimActions.MapJsonKey("groups", "groups");
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("StudentOnly", policy =>
        policy.RequireClaim("groups", "/Students"));

    options.AddPolicy("TeacherOnly", policy =>
        policy.RequireClaim("groups", "/Teachers"));

    options.AddPolicy("AdminOnly", policy =>
        policy.RequireClaim("groups", "/Admins"));
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// Home page
app.MapGet("/", (ClaimsPrincipal user) =>
{
    if (user.Identity?.IsAuthenticated == true)
        return Results.Redirect("/profile");

    return Results.Content("""
        <!DOCTYPE html>
        <html>
        <head>
            <title>Centralized Identity Provider</title>
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <style>
                body {
                    margin: 0;
                    font-family: Arial, sans-serif;
                    background: linear-gradient(135deg, #101827, #243b55);
                    color: white;
                    min-height: 100vh;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    text-align: center;
                }
                .container {
                    max-width: 650px;
                    padding: 45px 30px;
                    background: rgba(255,255,255,0.08);
                    border: 1px solid rgba(255,255,255,0.15);
                    border-radius: 20px;
                    box-shadow: 0 15px 40px rgba(0,0,0,0.3);
                }
                h1 { font-size: 32px; margin-bottom: 15px; }
                p { color: #cbd5e1; line-height: 1.7; }
                .login {
                    display: inline-block;
                    margin-top: 22px;
                    padding: 14px 35px;
                    background: #3b82f6;
                    color: white;
                    text-decoration: none;
                    border-radius: 8px;
                    font-weight: bold;
                }
                .login:hover { background: #2563eb; }
                .features {
                    margin-top: 30px;
                    color: #bfdbfe;
                    line-height: 2;
                }
            </style>
        </head>
        <body>
            <div class="container">
                <h1>Centralized Identity Provider</h1>
                <p>Secure Authentication and Role-Based Access Management System</p>
                <p>One secure login platform for Students, Teachers and Administrators.</p>
                <a class="login" href="/login">Login with Keycloak</a>
                <div class="features">
                    ✓ Centralized Authentication<br>
                    ✓ Secure User Management<br>
                    ✓ Role-Based Dashboard Access
                </div>
            </div>
        </body>
        </html>
        """, "text/html");
});

// Login
app.MapGet("/login", () =>
    Results.Challenge(
        new AuthenticationProperties
        {
            RedirectUri = "/profile"
        },
        new[] { OpenIdConnectDefaults.AuthenticationScheme }
    )
);

// Automatically redirect users to their own dashboard
app.MapGet("/profile", (ClaimsPrincipal user) =>
{
    var groups = user.FindAll("groups")
        .Select(c => c.Value)
        .ToList();

    if (groups.Contains("/Students"))
        return Results.Redirect("/student-dashboard");

    if (groups.Contains("/Teachers"))
        return Results.Redirect("/teacher-dashboard");

    if (groups.Contains("/Admins"))
        return Results.Redirect("/admin-dashboard");

    return Results.Forbid();
}).RequireAuthorization();
// Student dashboard
app.MapGet("/student-dashboard", () =>
{
    return Results.Content("""
        <!DOCTYPE html>
        <html>
        <head>
            <title>Student Dashboard</title>
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <style>
                body {
                    margin: 0;
                    font-family: Arial, sans-serif;
                    background: #f1f5f9;
                    color: #1e293b;
                }
                header {
                    background: #172554;
                    color: white;
                    padding: 22px 40px;
                }
                main {
                    max-width: 950px;
                    margin: 50px auto;
                    padding: 20px;
                }
                .welcome {
                    background: white;
                    padding: 35px;
                    border-radius: 14px;
                    box-shadow: 0 5px 20px #00000010;
                }
                .cards {
                    display: flex;
                    flex-wrap: wrap;
                    gap: 20px;
                    margin-top: 25px;
                }
                .card {
                    flex: 1;
                    min-width: 180px;
                    background: white;
                    padding: 25px;
                    border-radius: 12px;
                }
                a {
                    display: inline-block;
                    margin-top: 20px;
                    background: #2563eb;
                    color: white;
                    padding: 12px 24px;
                    border-radius: 7px;
                    text-decoration: none;
                }
            </style>
        </head>
        <body>
            <header>
                <h2>Student Portal</h2>
            </header>
            <main>
                <div class="welcome">
                    <h1>Welcome, Student!</h1>
                    <p>You have successfully logged in through Keycloak.</p>
                    <p>Your account has Student-level access.</p>
                    <a href="/logout">Logout</a>
                </div>
                <div class="cards">
                    <div class="card">
                        <h3>My Profile</h3>
                        <p>Student account information</p>
                    </div>
                    <div class="card">
                        <h3>My Courses</h3>
                        <p>View your learning activities</p>
                    </div>
                    <div class="card">
                        <h3>Security</h3>
                        <p>Protected by Keycloak authentication</p>
                    </div>
                </div>
            </main>
        </body>
        </html>
        """, "text/html");
})
.RequireAuthorization("StudentOnly");
// Teacher dashboard
app.MapGet("/teacher-dashboard", () =>
{
    return Results.Content("""
        <!DOCTYPE html>
        <html>
        <head>
            <title>Teacher Dashboard</title>
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <style>
                body {
                    margin: 0;
                    font-family: Arial, sans-serif;
                    background: #f0fdf4;
                    color: #14532d;
                }
                header {
                    background: #166534;
                    color: white;
                    padding: 22px 40px;
                }
                main {
                    max-width: 950px;
                    margin: 50px auto;
                    padding: 20px;
                }
                .welcome {
                    background: white;
                    padding: 35px;
                    border-radius: 14px;
                    box-shadow: 0 5px 20px #00000010;
                }
                .cards {
                    display: flex;
                    flex-wrap: wrap;
                    gap: 20px;
                    margin-top: 25px;
                }
                .card {
                    flex: 1;
                    min-width: 180px;
                    background: white;
                    padding: 25px;
                    border-radius: 12px;
                }
                a {
                    display: inline-block;
                    margin-top: 20px;
                    background: #16a34a;
                    color: white;
                    padding: 12px 24px;
                    border-radius: 7px;
                    text-decoration: none;
                }
            </style>
        </head>
        <body>
            <header>
                <h2>Teacher Portal</h2>
            </header>
            <main>
                <div class="welcome">
                    <h1>Welcome, Teacher!</h1>
                    <p>You have successfully logged in through Keycloak.</p>
                    <p>Your account has Teacher-level access.</p>
                    <a href="/logout">Logout</a>
                </div>
                <div class="cards">
                    <div class="card">
                        <h3>My Classes</h3>
                        <p>Manage your classes</p>
                    </div>
                    <div class="card">
                        <h3>Students</h3>
                        <p>View student information</p>
                    </div>
                    <div class="card">
                        <h3>Security</h3>
                        <p>Protected by Keycloak authentication</p>
                    </div>
                </div>
            </main>
        </body>
        </html>
        """, "text/html");
})
.RequireAuthorization("TeacherOnly");


// Admin dashboard
app.MapGet("/admin-dashboard", () =>
{
    return Results.Content("""
        <!DOCTYPE html>
        <html>
        <head>
            <title>Admin Dashboard</title>
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <style>
                body {
                    margin: 0;
                    font-family: Arial, sans-serif;
                    background: #fff7ed;
                    color: #7c2d12;
                }
                header {
                    background: #9a3412;
                    color: white;
                    padding: 22px 40px;
                }
                main {
                    max-width: 950px;
                    margin: 50px auto;
                    padding: 20px;
                }
                .welcome {
                    background: white;
                    padding: 35px;
                    border-radius: 14px;
                    box-shadow: 0 5px 20px #00000010;
                }
                .cards {
                    display: flex;
                    flex-wrap: wrap;
                    gap: 20px;
                    margin-top: 25px;
                }
                .card {
                    flex: 1;
                    min-width: 180px;
                    background: white;
                    padding: 25px;
                    border-radius: 12px;
                }
                a {
                    display: inline-block;
                    margin-top: 20px;
                    background: #ea580c;
                    color: white;
                    padding: 12px 24px;
                    border-radius: 7px;
                    text-decoration: none;
                }
            </style>
        </head>
        <body>
            <header>
                <h2>Administrator Portal</h2>
            </header>
            <main>
                <div class="welcome">
                    <h1>Welcome, Administrator!</h1>
                    <p>You have successfully logged in through Keycloak.</p>
                    <p>Your account has Administrator-level access.</p>
                    <a href="/logout">Logout</a>
                </div>
                <div class="cards">
                    <div class="card">
                        <h3>User Management</h3>
                        <p>Manage system users</p>
                    </div>
                    <div class="card">
                        <h3>Role Management</h3>
                        <p>Manage access groups</p>
                    </div>
                    <div class="card">
                        <h3>Security</h3>
                        <p>Centralized authentication and access control</p>
                    </div>
                </div>
            </main>
        </body>
        </html>
        """, "text/html");
})
.RequireAuthorization("AdminOnly");


// View user claims
app.MapGet("/claims", (ClaimsPrincipal user) =>
{
    var claims = string.Join("",
        user.Claims.Select(c =>
            $"<li>{WebUtility.HtmlEncode(c.Type)}: " +
            $"{WebUtility.HtmlEncode(c.Value)}</li>"
        )
    );

    return Results.Content(
        $"<h2>Login Successful</h2><ul>{claims}</ul>" +
        "<a href='/logout'>Logout</a>",
        "text/html"
    );
}).RequireAuthorization();

// Logout
app.MapGet("/logout", () =>
    Results.SignOut(
        new AuthenticationProperties { RedirectUri = "/" },
        new[]
        {
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme
        }
    )
);

app.Run();
