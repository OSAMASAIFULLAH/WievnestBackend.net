using Microsoft.EntityFrameworkCore;
using TodoList.Models;
namespace TodoList.Dbfolder
{
    public class Tododbcontext:DbContext
    {
        public Tododbcontext(DbContextOptions option):base(option)
        {
        }
  public DbSet<Todo> todos { get; set; }
    }
}
