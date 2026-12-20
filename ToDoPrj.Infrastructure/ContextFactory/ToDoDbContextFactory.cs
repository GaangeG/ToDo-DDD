using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoPrj.Infrastructure.Context;

namespace ToDoPrj.Infrastructure.ContextFactory
{
    public class ToDoDbContextFactory : IDesignTimeDbContextFactory<ToDoDbContext>
    {
        public ToDoDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ToDoDbContext>();

            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=ToDoPrjDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new ToDoDbContext(optionsBuilder.Options);
        }
    }
}
