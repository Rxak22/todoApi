using Microsoft.EntityFrameworkCore;

namespace TodoApi.Data
{
    public class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
    {
        public DbSet<Todo> Todos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Todo>().HasData(
                new Todo
                {
                    id = 1,
                    title = "Do Something",
                    isCompleted = true,
                },
                new Todo
                {
                    id=2,
                    title = "hello world",
                    isCompleted = false,
                },
                new Todo
                {
                    id = 3,
                    title = "kon papa",
                    isCompleted= false,
                }
            );
        }
    }
}
