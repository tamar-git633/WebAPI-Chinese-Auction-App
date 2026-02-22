using API.DTOs;
using API.Interfaces;
using API.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Services
{
    public class PurchaseService : IpurchaseService
    {
        private readonly IpurchaseRepository _purchaseRepository;
        private readonly ILogger<PurchaseService> _logger;

        public PurchaseService(IpurchaseRepository purchaseRepository, ILogger<PurchaseService> logger)
        {
            _purchaseRepository = purchaseRepository;
            _logger = logger;
        }

        public async Task AddPurchase(int personId, int basketId)
        {
            try
            {
                await _purchaseRepository.AddPurchase(personId, basketId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add purchase for person {PersonId} with basket {BasketId}", personId, basketId);
                throw;
            }
        }

        public async Task<List<PersonDTOs>> GetBuyersOfPresent(int presentId)
        {
            try
            {
                var buyers = await _purchaseRepository.GetBuyersOfPresent(presentId);
                var dtos = new List<PersonDTOs>();

                if (buyers == null) return dtos;

                foreach (var buyer in buyers)
                {
                    if (buyer != null)
                    {
                        dtos.Add(new PersonDTOs
                        {
                            Id = buyer.Id,
                            FirstName = buyer.FirstName,
                            LastName = buyer.LastName,
                            Email = buyer.Email,
                            Phone = buyer.Phone,
                            UserName = buyer.UserName
                        });
                    }
                }
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching buyers for present ID: {PresentId}", presentId);
                throw;
            }
        }

        public async Task<List<PurchaseDTOs>> GetPurchasesOfPresent(int presentId)
        {
            try
            {
                var purchases = await _purchaseRepository.GetPurchasesOfPresent(presentId);
                var dtos = new List<PurchaseDTOs>();

                if (purchases == null) return dtos;

                foreach (var purchase in purchases)
                {
                    dtos.Add(MapToDTO(purchase));
                }
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching purchases for present ID: {PresentId}", presentId);
                throw;
            }
        }

        public async Task<List<PresentDTOs>> GetSortPresentByPopular()
        {
            try
            {
                var presents = await _purchaseRepository.GetSortPresentByPopular();
                var dtos = new List<PresentDTOs>();

                foreach (var present in presents)
                {
                    dtos.Add(new PresentDTOs
                    {
                        Id = present.Id,
                        Name = present.Name,
                        Description = present.Description,
                        Price = present.Price,
                        PurchacesAmount = present.PurchacesAmount,
                        PictureUrl = present.PictureUrl,
                    });
                }
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching presents sorted by popularity");
                throw;
            }
        }

        public async Task<List<PresentDTOs>> GetSortPresentByPrice()
        {
            try
            {
                var presents = await _purchaseRepository.GetSortPresentByPrice();
                var dtos = new List<PresentDTOs>();

                foreach (var present in presents)
                {
                    dtos.Add(new PresentDTOs
                    {
                        Id = present.Id,
                        Name = present.Name,
                        Description = present.Description,
                        Price = present.Price,
                        PurchacesAmount = present.PurchacesAmount,
                        PictureUrl = present.PictureUrl,
                    });
                }
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching presents sorted by price");
                throw;
            }
        }

        public async Task<List<PersonDTOs>> GetAllPurchasers()
        {
            try
            {
                var people = await _purchaseRepository.GetAllPurchasers();
                var dtos = new List<PersonDTOs>();

                if (people == null) return dtos;

                foreach (var p in people)
                {
                    if (p != null)
                    {
                        dtos.Add(new PersonDTOs
                        {
                            Id = p.Id,
                            FirstName = p.FirstName,
                            LastName = p.LastName,
                            Email = p.Email
                        });
                    }
                }
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all purchasers");
                throw;
            }
        }

        private static PurchaseDTOs MapToDTO(Purchase purchase)
        {
            return new PurchaseDTOs
            {
                Id = purchase.Id,
                Present = purchase.Present,
                Person = purchase.Person,
                PurchaseDate = purchase.PurchaseDate
            };
        }
    }
}