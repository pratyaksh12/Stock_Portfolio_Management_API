using api.Data;
using api.Dtos.Stock;
using api.Helpers;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IStockRepository _repository;
        public StockController(ApplicationDBContext context, IStockRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            List<Stock> stocks = await _repository.GetAllAsync(query);
            return Ok(stocks.Select(s => s.ToStockDto()));
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            Stock? stock = await _repository.GetByIdAsync(id);

            if(stock is null )
            {
                return NotFound();
            }

            return Ok(stock.ToStockDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreteStockRequestDto stockDto)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
           var stock = stockDto.ToStockFromCreateDto();
           await _repository.CreateAsync(stock);
           return CreatedAtAction(nameof(GetById), new {id = stock.Id}, stock.ToStockDto());
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateDtoRequest stockDto)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            var stock = await _repository.UpdateAsync(id, stockDto);

            if(stock is null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            var stock = await _repository.DeleteAsync(id);
            if(stock is null)
            {
                return NotFound();
            }

            return Ok();
        }


       
    }
}
