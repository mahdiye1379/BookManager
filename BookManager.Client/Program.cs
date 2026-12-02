using BookManager.Client.Authentication;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddRestInjection();

IServiceCollection serviceCollection = builder.Services.AddScoped<CustomAuthStatProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(
    sp => sp.GetRequiredService<CustomAuthStatProvider>());

await builder.Build().RunAsync();
