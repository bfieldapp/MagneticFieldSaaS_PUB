using MagneticFieldSaaS.UI.Models;
using MagneticFieldSaaS.UI.Services;
using MagneticFieldSaaS.UI.Services.Feedback;
using MagneticFieldSaaS.UI.Services.Content;


using Serilog;
using MagneticFieldSaaS.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.File(
        path: "Logs/magneticfield-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,
        fileSizeLimitBytes: 10_000_000,
        rollOnFileSizeLimit: true,
        shared: true
    ));

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.Configure<ApiOptions>(
    builder.Configuration.GetSection("MagneticFieldApi"));

builder.Services.AddSingleton<IFeedbackWriter, FileFeedbackWriter>();
builder.Services.AddSingleton<IModelDescriptionProvider, JsonModelDescriptionProvider>();


builder.Services.AddScoped<IFieldCalculator, FieldCalculator>();
builder.Services.AddScoped<IFieldApiClient, LocalFieldApiClient>();


builder.Services.AddControllers();

// Typed HttpClient for WebAPI
//builder.Services.AddHttpClient<IFieldApiClient, FieldApiClient>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.MapControllers();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
