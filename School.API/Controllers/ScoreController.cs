using Microsoft.AspNetCore.Mvc;
using School.Application.DTOs.Score;
using School.Application.Interfaces;

namespace School.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScoreController : Controller
    {
        private readonly IScoreService _scoreService;
        public ScoreController(IScoreService scoreService)
        {
            _scoreService = scoreService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateScore(ScorePostDTO scorePostDTO)
        {
            var createdScore = await _scoreService.AddAsync(scorePostDTO);
            if (createdScore == null)
                return BadRequest("Não foi possível criar a nota.");
            return Ok(new { message = "Nota criada com sucesso!" });
        }

        [HttpPut]
        public async Task<ActionResult> UpdateScore(ScorePutDTO scorePutDTO)
        {
            var updatedScore = await _scoreService.UpdateAsync(scorePutDTO);
            if (updatedScore == null)
                return BadRequest("Ocorreu um erro ao alterar esta nota.");
            return Ok(new { message = "Nota atualizada com sucesso" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteScore(int id)
        {
            var deletedScore = await _scoreService.DeleteAsync(id);
            if (deletedScore == null)
                return BadRequest("Ocorreu um erro ao excluir esta nota.");
            return Ok(new { message = "Nota excluída com sucesso" });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetScoreById(int id)
        {
            var scoreEntity = await _scoreService.GetByIdAsync(id);
            if (scoreEntity == null)
                return NotFound("Nota não encontrada.");
            return Ok(scoreEntity);
        }

        [HttpGet]
        public async Task<ActionResult> GetAllScores()
        {
            var scores = await _scoreService.GetAllAsync();
            return Ok(scores);
        }
    }
}
