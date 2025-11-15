using System.Security.Cryptography.X509Certificates;
using api.Dtos.Comment;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _repository;
        private readonly IStockRepository _stock_repository;
        private readonly UserManager<AppUser> _userManager;

        public CommentController(ICommentRepository repository, IStockRepository stock_repository, UserManager<AppUser> userManager)
        {
            _repository = repository;
            _stock_repository = stock_repository;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            var comments = await _repository.GetAllAsync();
            var commentDtos = comments.Select(comment => comment.ToCommentDto());

            return Ok(commentDtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {

            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            var comment = await _repository.GetByIdAsync(id);
            if(comment is null)
            {
                return NotFound();
            }

            return Ok(comment.ToCommentDto());
        }

        [HttpPost("{stockId:int}")]
        public async Task<IActionResult> Create([FromRoute] int stockId, CreateCommentDto commentDto)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            if(!await _stock_repository.StockExists(stockId))
            {
               return BadRequest("Stock doesn't exist"); 
            }

            var comment = commentDto.ToCommentFromCreate(stockId);
            var username =  User.GetUserName();
            var appUser = await _userManager.FindByNameAsync(username);
            
            comment.AppUserId = appUser!.Id;

            await _repository.CreateAsync(comment);
            return CreatedAtAction(nameof(GetById), new{id = comment.Id}, comment.ToCommentDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute]int id, [FromBody] UpdateCommentRequestDto comment)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            var updatedComment = await _repository.UpdteAsync(id, comment.ToCommentFromUpdate());

            if(updatedComment is null)
            {
                return NotFound("Comment not found");
            }

            return Ok(updatedComment.ToCommentDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            var comment = await  _repository.DeleteAsync(id);
            if(comment is null)
            {
                return NotFound("Comment not found");
            }

            return NoContent();
        }
    }
}
