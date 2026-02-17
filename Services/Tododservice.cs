using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoList.Dbfolder;
using TodoList.Dtos;
using TodoList.Models;

namespace TodoList.Services
{
    public class Tododservice
    {
      private readonly Tododbcontext _context;
        public Tododservice(Tododbcontext context)
        {
            _context = context;
        }
        public async Task<List<Models.Todo>> Gettodo()
        {
            var data = await _context.todos.ToListAsync();
            return data;
        }
        public async Task<string> Addtodo(Tododtos todo)
        {
            var todoentity = new Todo()
            {
                Title=todo.Title,
                Description = todo.Description,
                CreatedDate=todo.CreatedDate,
                UpdatedDate=todo.UpdatedDate,
                periority=todo.periority,
                status=todo.status,
            };
            await _context.todos.AddAsync(todoentity);
            await _context.SaveChangesAsync();
         return "todo add succesfully";
        }
        public async Task<string> Deletetodo(int id)
        {
            var deletdata = await _context.todos.FindAsync(id);
            _context.todos.Remove(deletdata);
            await _context.SaveChangesAsync();
            return "todo is deleted successfully";

        }
        public async Task<string> Update(Tododtos todo,int id)
        {
            var existTodo = await _context.todos.FindAsync(id);
            if (todo.Title != null)
            {
                existTodo.Title = todo.Title;  
            }
            if (todo.Description != null)
            {
                existTodo.Description = todo.Description;  
            }
            if (todo.periority != null)
            {
                existTodo.periority = todo.periority;  
            }
            if (todo.status != null)
            {
                existTodo.status = todo.status;  
            }
            existTodo.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return "the list is update successfully";
        }
        public async Task<List<Models.Todo>> Getbypriority(string periority)
        {
            var data =await _context.todos.Where(m => m.periority == periority).ToListAsync();
            return data;
        }
    }
}
