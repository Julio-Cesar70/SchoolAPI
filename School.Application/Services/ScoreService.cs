using School.Application.DTOs.Score;
using School.Application.Interfaces;
using School.Domain.Entities;
using School.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.Services
{
    public class ScoreService : IScoreService
    {
        private readonly IScoreRepository _scoreRepository;

        public ScoreService(IScoreRepository scoreRepository)
        {
            _scoreRepository = scoreRepository;
        }

        public async Task<ScoreGetDTO> AddAsync(ScorePostDTO scorePostDTO)
        {
            var score = new Score
            {
                RegistrationId = scorePostDTO.RegistrationId,
                ScoreValue = scorePostDTO.ScoreValue,
                ScoreDate = DateTime.Now,
                IsAproved = scorePostDTO.ScoreValue >= 60
            };
            var createdScore = await _scoreRepository.AddScoreAsync(score);
            return new ScoreGetDTO
            {
                Id = createdScore.Id,
                RegistrationId = createdScore.RegistrationId,
                ScoreValue = createdScore.ScoreValue,
                ScoreDate = createdScore.ScoreDate,
                IsAproved = createdScore.IsAproved
            };
        }

        public async Task<ScoreGetDTO> DeleteAsync(int id)
        {
            var deletedScore = await _scoreRepository.DeleteScoreAsync(id);
            if (deletedScore == null)
                throw new ArgumentException("Score not found");
            return new ScoreGetDTO
            {
                Id = deletedScore.Id,
                RegistrationId = deletedScore.RegistrationId,
                ScoreValue = deletedScore.ScoreValue,
                ScoreDate = deletedScore.ScoreDate,
                IsAproved = deletedScore.IsAproved
            };
        }

        public async Task<List<ScoreGetDTO>> GetAllAsync()
        {
            var scores = await _scoreRepository.GetAllScoresAsync();
            var scoreGetDTOs = new List<ScoreGetDTO>();
            scoreGetDTOs.AddRange(scores.Select(score => new ScoreGetDTO
            {
                Id = score.Id,
                RegistrationId = score.RegistrationId,
                ScoreValue = score.ScoreValue,
                ScoreDate = score.ScoreDate,
                IsAproved = score.IsAproved
            }));
            return scoreGetDTOs;
        }

        public async Task<ScoreGetDTO> GetByIdAsync(int id)
        {
            var score = await _scoreRepository.GetScoreByIdAsync(id);
            if (score == null)
                throw new ArgumentException("Score not found");
            return new ScoreGetDTO
            {
                Id = score.Id,
                RegistrationId = score.RegistrationId,
                ScoreValue = score.ScoreValue,
                ScoreDate = score.ScoreDate,
                IsAproved = score.IsAproved
            };
        }

        public async Task<ScoreGetDTO> UpdateAsync(ScorePutDTO scorePutDTO)
        {
            var existingScore = await _scoreRepository.GetScoreByIdAsync(scorePutDTO.Id);
            if (existingScore == null)
                throw new ArgumentException("Score not found");

            existingScore.ScoreValue = scorePutDTO.ScoreValue;
            existingScore.IsAproved = scorePutDTO.ScoreValue >= 60;

            var updatedScore = await _scoreRepository.UpdateScoreAsync(existingScore);
            return new ScoreGetDTO
            {
                Id = updatedScore.Id,
                RegistrationId = updatedScore.RegistrationId,
                ScoreValue = updatedScore.ScoreValue,
                ScoreDate = updatedScore.ScoreDate,
                IsAproved = updatedScore.IsAproved
            };
        }
    }
}
