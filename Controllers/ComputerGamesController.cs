using Lesson13.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lesson13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComputerGamesController : ControllerBase
    {
        private static List<ComputerGame> _games = new List<ComputerGame>
        {
            new ComputerGame { Id = 1, Name = "Cyberpunk 2077", Price = 59.99m, Genre = "RPG" },
            new ComputerGame { Id = 2, Name = "Elden Ring", Price = 69.99m, Genre = "Action RPG" },
            new ComputerGame { Id = 3, Name = "Minecraft", Price = 29.99m, Genre = "Sandbox" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<ComputerGame>> GetAll()
        {
            return Ok(_games);
        }

        [HttpGet("{id}")]
        public ActionResult<ComputerGame> GetById(int id)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null)
                return NotFound(new { message = $"Game with id {id} not found." });

            return Ok(game);
        }

        [HttpPost]
        public ActionResult<ComputerGame> Create(ComputerGame newGame)
        {
            if (_games.Any(g => g.Id == newGame.Id))
                return BadRequest(new { message = "Game with this ID already exists." });

            newGame.Id = _games.Max(g => g.Id) + 1;
            _games.Add(newGame);

            return CreatedAtAction(nameof(GetById), new { id = newGame.Id }, newGame);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ComputerGame updatedGame)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null)
                return NotFound(new { message = $"Game with id {id} not found." });

            game.Name = updatedGame.Name;
            game.Price = updatedGame.Price;
            game.Genre = updatedGame.Genre;

            return Ok(game);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null)
                return NotFound(new { message = $"Game with id {id} not found." });

            _games.Remove(game);
            return NoContent();
        }
    }
}
