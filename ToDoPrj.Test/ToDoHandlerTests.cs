using Microsoft.EntityFrameworkCore;
using ToDoPrj.Application.Commands;
using ToDoPrj.Application.Commands.Handlers;
using ToDoPrj.Application.Queries;
using ToDoPrj.Application.Queries.Handlers;
using ToDoPrj.Domain.Entities;
using ToDoPrj.Infrastructure.Context;
using ToDoPrj.Infrastructure.Repositories;

namespace ToDoPrj.Test;

public class ToDoHandlerTests
{
    private static ToDoDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ToDoDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ToDoDbContext(options);
    }

    [Fact]
    public async Task CreateAndGetById_ShouldPersistAndReturnToDo()
    {
        await using var context = CreateInMemoryContext();
        var repo = new EfToDoRepository(context);
        var createHandler = new CreateHandler(repo);
        var getByIdHandler = new GetByIdHandler(repo);

        var deadline = DateTime.UtcNow.AddDays(2);
        var created = await createHandler.Handle(new CreateCommand
        {
            Title = "Test Görevi",
            Description = "Açıklama",
            Deadline = deadline
        }, CancellationToken.None);

        var fetched = await getByIdHandler.Handle(new GetByIdQuery(created.Id), CancellationToken.None);

        Assert.Equal(created.Id, fetched.Id);
        Assert.Equal("Test Görevi", fetched.Title);
        Assert.Equal("Açıklama", fetched.Description);
        Assert.False(fetched.IsCompleted);
    }

    [Fact]
    public async Task UpdateCompleteAndUncomplete_ShouldUpdateStateProperly()
    {
        await using var context = CreateInMemoryContext();
        var repo = new EfToDoRepository(context);
        var todo = new ToDo("İlk Başlık", "İlk Açıklama", DateTime.UtcNow.AddDays(1));
        await repo.AddAsync(todo);

        var completeHandler = new CompletedHandler(repo);
        var completed = await completeHandler.Handle(new CompletedCommand(todo.Id), CancellationToken.None);
        Assert.True(completed.IsCompleted);

        var updateHandler = new UpdateHandler(repo);
        var updated = await updateHandler.Handle(new UpdateCommand
        {
            Id = todo.Id,
            Title = "Güncel Başlık",
            Description = "Güncel Açıklama",
            IsCompleted = true,
            Deadline = DateTime.UtcNow.AddDays(3)
        }, CancellationToken.None);

        Assert.Equal("Güncel Başlık", updated.Title);
        Assert.True(updated.IsCompleted);

        var notCompleteHandler = new NotCompletedHandler(repo);
        var uncompleted = await notCompleteHandler.Handle(new NotCompletedCommand(todo.Id), CancellationToken.None);
        Assert.False(uncompleted.IsCompleted);
    }

    [Fact]
    public async Task Delete_ShouldRemoveToDo_AndSubsequentGetShouldThrow()
    {
        await using var context = CreateInMemoryContext();
        var repo = new EfToDoRepository(context);
        var todo = new ToDo("Silinecek", null, DateTime.UtcNow.AddDays(1));
        await repo.AddAsync(todo);

        var deleteHandler = new DeleteHandler(repo);
        await deleteHandler.Handle(new DeleteCommand { Id = todo.Id }, CancellationToken.None);

        var getByIdHandler = new GetByIdHandler(repo);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => getByIdHandler.Handle(new GetByIdQuery(todo.Id), CancellationToken.None));
    }

    [Fact]
    public async Task GetAll_ShouldSortByTitleAscendingAndDescending()
    {
        await using var context = CreateInMemoryContext();
        var repo = new EfToDoRepository(context);
        await repo.AddAsync(new ToDo("Beta", null, DateTime.UtcNow.AddDays(2)));
        await repo.AddAsync(new ToDo("Alfa", null, DateTime.UtcNow.AddDays(1)));
        await repo.AddAsync(new ToDo("Gama", null, DateTime.UtcNow.AddDays(3)));

        var getAllHandler = new GetAllHandler(repo);

        var asc = await getAllHandler.Handle(new GetAllQuery { SortBy = "title", Descending = false }, CancellationToken.None);
        Assert.Equal(new[] { "Alfa", "Beta", "Gama" }, asc.Select(x => x.Title).ToArray());

        var desc = await getAllHandler.Handle(new GetAllQuery { SortBy = "title", Descending = true }, CancellationToken.None);
        Assert.Equal(new[] { "Gama", "Beta", "Alfa" }, desc.Select(x => x.Title).ToArray());
    }
}
