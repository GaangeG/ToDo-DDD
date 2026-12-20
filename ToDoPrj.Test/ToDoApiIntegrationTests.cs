using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ToDoPrj.Application.Commands;
using ToDoPrj.Application.DTOs;
using ToDoPrj.Infrastructure.Context;

namespace ToDoPrj.Test;

public class CustomWebApplicationFactory : WebApplicationFactory<ToDoPrj.WebApi.Program>
{
    private readonly string _dbName = $"ToDoApiTestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ToDoDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ToDoDbContext>>();
            services.RemoveAll<ToDoDbContext>();

            services.AddDbContext<ToDoDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });
    }
}

public class ToDoApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ToDoApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FullCrudFlow_ShouldWorkEndToEnd()
    {
        // Create
        var createCommand = new CreateCommand
        {
            Title = "API Entegrasyon Görevi",
            Description = "Uçtan uca test",
            Deadline = DateTime.UtcNow.AddDays(5)
        };

        var createResponse = await _client.PostAsJsonAsync("/api/todo", createCommand);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ToDoDto>();
        Assert.NotNull(created);
        Assert.Equal("API Entegrasyon Görevi", created.Title);
        Assert.False(created.IsCompleted);

        // GetById
        var getResponse = await _client.GetAsync($"/api/todo/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        // Complete
        var completeResponse = await _client.PatchAsync($"/api/todo/{created.Id}/complete", null);
        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);
        var completed = await completeResponse.Content.ReadFromJsonAsync<ToDoDto>();
        Assert.NotNull(completed);
        Assert.True(completed.IsCompleted);

        // Update preserving completion status
        var updateCommand = new UpdateCommand
        {
            Id = created.Id,
            Title = "Güncellenmiş Görev",
            Description = "Yeni açıklama",
            IsCompleted = true,
            Deadline = DateTime.UtcNow.AddDays(7)
        };
        var updateResponse = await _client.PutAsJsonAsync($"/api/todo/{created.Id}", updateCommand);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<ToDoDto>();
        Assert.NotNull(updated);
        Assert.Equal("Güncellenmiş Görev", updated.Title);
        Assert.True(updated.IsCompleted);

        // Uncomplete
        var uncompleteResponse = await _client.PatchAsync($"/api/todo/{created.Id}/uncomplete", null);
        Assert.Equal(HttpStatusCode.OK, uncompleteResponse.StatusCode);
        var uncompleted = await uncompleteResponse.Content.ReadFromJsonAsync<ToDoDto>();
        Assert.NotNull(uncompleted);
        Assert.False(uncompleted.IsCompleted);

        // GetAll
        var listResponse = await _client.GetFromJsonAsync<List<ToDoDto>>("/api/todo?sortBy=created&descending=true");
        Assert.NotNull(listResponse);
        Assert.Contains(listResponse, t => t.Id == created.Id);

        // Delete
        var deleteResponse = await _client.DeleteAsync($"/api/todo/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

        // Verify 404 after delete
        var notFoundResponse = await _client.GetAsync($"/api/todo/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, notFoundResponse.StatusCode);
    }

    [Fact]
    public async Task GetById_WithUnknownId_ShouldReturnNotFound()
    {
        var response = await _client.GetAsync($"/api/todo/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
