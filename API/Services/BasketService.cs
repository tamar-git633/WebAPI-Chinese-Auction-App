using Api.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.Extensions.Logging;

namespace API.Services
{
    public class BasketService : IbasketService
    {
        private readonly IbasketRepository _basketRepository;
        private readonly ILogger<BasketService> _logger;

        public BasketService(IbasketRepository basketRepository, ILogger<BasketService> logger)
        {
            _basketRepository = basketRepository;
            _logger = logger;
        }

        public async Task AddToBasket(int personId, int presentId)
        {
            try
            {
                if (personId <= 0 || presentId <= 0)
                {
                    _logger.LogWarning("Invalid parameters for AddToBasket: PersonId {PersonId}, PresentId {PresentId}", personId, presentId);
                    return;
                }
                await _basketRepository.AddToBasket(personId, presentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding item {PresentId} to basket for user {PersonId}", presentId, personId);
                throw;
            }
        }

        public async Task RemoveFromBasket(int personId, int presentId)
        {
            try
            {
                await _basketRepository.RemoveFromBasket(personId, presentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing item {PresentId} from basket for user {PersonId}", presentId, personId);
                throw;
            }
        }

        public async Task<List<BasketItemDTOs>> GetMyBasket(int personId)
        {
            var items = await _basketRepository.GetMyBasket(personId);
            if (items == null || items.Count == 0)
            {
                _logger.LogInformation("Basket is empty for user {PersonId}", personId);
                return new List<BasketItemDTOs>();
            }
            return items;
        }

        public async Task ClearItemCompletely(int personId, int presentId)
        {
            try
            {
                await _basketRepository.ClearItemCompletely(personId, presentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing item {PresentId} completely for user {PersonId}", presentId, personId);
                throw;
            }
        }

        public async Task<int?> GetBasketIdByPersonId(int personId)
        {
            var basketId = await _basketRepository.GetBasketIdByPersonId(personId);
            if (basketId == 0)
            {
                _logger.LogWarning("Could not find BasketId for PersonId {PersonId}", personId);
            }
            return basketId;
        }
    }
}