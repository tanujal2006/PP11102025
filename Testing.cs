using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

public class OAuthController : Controller
{
    private readonly IConfiguration _configuration;

    public OAuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("login")]
    public IActionResult Login()
    {
        return Challenge(new AuthenticationProperties 
        { 
            RedirectUri = "/home" 
        }, "OAuth");
    }

    [HttpGet("logout")]
    public IActionResult Logout()
    {
        return SignOut(new AuthenticationProperties 
        { 
            RedirectUri = "/" 
        }, "OAuth");
    }
}

public class Startup
{
    public IConfiguration Configuration { get; }

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddAuthentication()
            .AddOAuth("OAuth", options =>
            {
                options.ClientId = Configuration["OAuth:ClientId"];
                options.ClientSecret = Configuration["OAuth:ClientSecret"];
                options.AuthorizationEndpoint = "https://provider.com/oauth/authorize";
                options.TokenEndpoint = "https://provider.com/oauth/token";
                options.CallbackPath = "/oauth-callback";
                options.SaveTokens = true;
            });
    }
}