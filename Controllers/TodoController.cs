using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TodoList.Dtos;
using TodoList.Services;

namespace TodoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly Tododservice _tododservice;
        public TodoController(Tododservice tododservice)
        {
            _tododservice = tododservice;
        }
        [HttpGet("gettodos")]
        public async Task<ActionResult> get()
        {
            var allitems = await _tododservice.Gettodo();
            return Ok(allitems);
        }
        [HttpPost("addtodos")]
        public async Task<ActionResult> get(Tododtos todo)
        {
            string message=await _tododservice.Addtodo(todo);
            return Ok(message);
        }
        [HttpDelete("id")]
        public async Task<ActionResult> get(int id)
        {
            string message=await _tododservice.Deletetodo(id);
            return Ok(message);
        }
        [HttpPatch("update")]
        public async Task<ActionResult> Update(Tododtos todo,int id)
        {
            var message = await _tododservice.Update(todo,id);
            return Ok(message);
        }
        [HttpGet("priorityBase")]
        public async Task<ActionResult> Getbypriority(string periority)
        {
            var data = await _tododservice.Getbypriority(periority);
            return Ok(data);
        }
    }
}
