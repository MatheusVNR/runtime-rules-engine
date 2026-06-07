using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RulesEngine.Api.DTOs;
using RulesEngine.Api.Infrastructure;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace RulesEngine.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            ServiceDescriptor? descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={_dbPath}"));
        });
    }

    protected override void ConfigureClient(HttpClient client)
    {
        using IServiceScope scope = Services.CreateScope();
        AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }
}

public class EvaluateEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public EvaluateEndpointTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static readonly string WorkflowJson = @"[{
        ""WorkflowName"": ""frete"",
        ""Rules"": [
            {
                ""RuleName"": ""FreteGratis"",
                ""Expression"": ""input.GetProperty(\""valor\"").GetDecimal() > 300"",
                ""SuccessEvent"": ""frete_gratis""
            }
        ]
    }]";

    [Fact]
    public async Task Evaluate_ExistingWorkflow_ReturnsResults()
    {
        HttpResponseMessage create = await _client.PostAsJsonAsync("/workflows", new CreateWorkflowRequest("frete", WorkflowJson));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        string payload = JsonSerializer.Serialize(new { valor = 350 });
        StringContent content = new(payload, System.Text.Encoding.UTF8, "application/json");
        HttpResponseMessage response = await _client.PostAsync("/evaluate/frete", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        EvaluateResponse? result = await response.Content.ReadFromJsonAsync<EvaluateResponse>();
        Assert.NotNull(result);
        Assert.Equal("frete", result.WorkflowName);
        Assert.Single(result.Results);
        Assert.True(result.Results[0].Passed);
    }

    [Fact]
    public async Task Evaluate_NonExistingWorkflow_ReturnsNotFound()
    {
        StringContent payload = new("{}", System.Text.Encoding.UTF8, "application/json");
        HttpResponseMessage response = await _client.PostAsync("/evaluate/nao-existe", payload);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}