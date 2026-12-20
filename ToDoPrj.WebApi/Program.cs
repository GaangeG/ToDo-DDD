using MediatR;
using Microsoft.EntityFrameworkCore;
using ToDoPrj.Application.Commands.Handlers;
using ToDoPrj.Domain.Repositories;
using ToDoPrj.Infrastructure.Context;

namespace ToDoPrj.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(CreateHandler).Assembly));

            builder.Services.AddDbContext<ToDoPrj.Infrastructure.Context.ToDoDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IToDoRepository, ToDoPrj.Infrastructure.Repositories.EfToDoRepository>();


            var app = builder.Build();

            // Automatically apply pending migrations for relational databases
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ToDoDbContext>();
                if (dbContext.Database.IsRelational())
                {
                    dbContext.Database.Migrate();
                }
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
