using System.Text.Json.Serialization;
using LibraryManagement.Api.Infrastructure;
using LibraryManagement.Application;
using LibraryManagement.Infrastructure;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddScoped<ValidationFilter>();
builder.Services.AddControllers(options => options.Filters.Add<ValidationFilter>())
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Library Management API",
        Version = "v1",
        Description = """
            Assessment-ready REST API for a generic library management system.

            **Workflow:** create catalog metadata → add a physical inventory item → register a member → borrow, return, renew, or reserve.

            **Generic design:** `CatalogItem` supports books, DVDs, equipment, and future item types. Type-specific metadata is stored through dynamic attributes.

            **Errors:** validation and domain failures use RFC 7807 `application/problem+json`. GUIDs shown in examples are illustrative unless they match documented seed IDs.
            """
    });
    options.OperationFilter<SwaggerDocumentationFilter>();
    options.OrderActionsBy(api => $"{api.ActionDescriptor.RouteValues["controller"]}_{api.RelativePath}_{api.HttpMethod}");
    options.TagActionsBy(api => [api.ActionDescriptor.RouteValues["controller"] ?? "Library"]);
    var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "Library Management API Documentation";
        options.DisplayRequestDuration();
        options.EnableDeepLinking();
        options.EnableFilter();
        options.ShowExtensions();
        options.DefaultModelsExpandDepth(2);
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
    });
}
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

public partial class Program { }
