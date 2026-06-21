using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using GamesApi.Data;
using Microsoft.EntityFrameworkCore;
using GamesApi.DTOs;
using GamesApi.Models;

namespace GamesApi.Controllers
{
    [ApiController]
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    public class GamesController : Controller
    {
        private readonly ApiContext _apiContext;

        public GamesController(ApiContext apiContext)
        {
            _apiContext = apiContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetGames()
        {
            var games = await _apiContext.Games.ToListAsync();
            return Ok(games);
        }

        [HttpGet("genre/{genre}")]
        public async Task<IActionResult> GetByGenre(string genre)
        {
            var games = await _apiContext.Games.Where(g => g.Genre == genre).ToListAsync();
            return Ok(games);
        }

        [HttpPost]
        public async Task<IActionResult> PostGame(GamesDto gameDto)
        {
            var game = new Game
            {
                Name = gameDto.Name,
                Genre = gameDto.Genre,
                Price = gameDto.Price
            };

            _apiContext.AddAsync(game);
            _apiContext.SaveChangesAsync();

            return Created("", game);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var game = await _apiContext.Games.FirstOrDefaultAsync(g => g.Id == id);

            if (game == null)
            {
                return NotFound($"Игра с id {id} не найдена, поэтому не может быть удалена");
            }


            _apiContext.Games.Remove(game);
            _apiContext.SaveChangesAsync();
            return NoContent();
        }

    }
}
