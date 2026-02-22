using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOs;
using API.Interfaces;
using API.Models;
using Microsoft.Extensions.Logging;

namespace API.Services
{
    public class PresentService : IpresentService
    {
        private readonly IpresentRepository _presentRepository;
        private readonly IdonorRepository _donorRepository;
        private readonly ILogger<PresentService> _logger;

        public PresentService(IpresentRepository presentRepository, IdonorRepository donorRepository, ILogger<PresentService> logger)
        {
            _presentRepository = presentRepository;
            _donorRepository = donorRepository;
            _logger = logger;
        }

        public async Task AddPictureUrl(int presentId, string pictureUrl)
        {
            try
            {
                await _presentRepository.AddPictureUrl(presentId, pictureUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding picture URL for present ID {PresentId}", presentId);
                throw;
            }
        }

        public async Task AddPresent(PresentDTOs presentDto)
        {
            try
            {
                var present = new Present
                {
                    Name = presentDto.Name,
                    Description = presentDto.Description,
                    Price = presentDto.Price,
                    DonorId = presentDto.DonorId,
                    PurchacesAmount = presentDto.PurchacesAmount,
                    PictureUrl = presentDto.PictureUrl,
                    Category = presentDto.CategoryId
                };
                await _presentRepository.AddPresent(present);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new present: {PresentName}", presentDto.Name);
                throw;
            }
        }

        public async Task DeletePresent(int id)
        {
            try
            {
                await _presentRepository.DeletePresent(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting present with ID {PresentId}", id);
                throw;
            }
        }

        public async Task<List<PresentDTOs>> GetAllPresents()
        {
            try
            {
                var presents = await _presentRepository.GetAllPresents();
                var dtos = new List<PresentDTOs>();
                foreach (var p in presents)
                {
                    dtos.Add(MapToDTO(p));
                }
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all presents");
                throw;
            }
        }

        public async Task<DonorDTOs?> GetDonorOfPresent(string presentName)
        {
            var donor = await _presentRepository.GetDonorOfPresent(presentName);
            if (donor == null)
            {
                return null;
            }

            return new DonorDTOs
            {
                Id = donor.Id,
                FirstName = donor.FirstName,
                LastName = donor.LastName,
                Email = donor.Email,
                Phone = donor.Phone
            };
        }

        public async Task<PresentDTOs?> GetPresentById(int id)
        {
            var present = await _presentRepository.GetPresentById(id);
            if (present == null)
            {
                return null;
            }
            return MapToDTO(present);
        }

        // מימושים חדשים שהיו חסרים כדי למנוע שגיאות מול ה-Interface:

        public async Task<PresentDTOs?> GetPresentByName(string name)
        {
            var present = await _presentRepository.GetPresentByName(name);
            if (present == null) return null;
            return MapToDTO(present);
        }

        public async Task<PresentDTOs?> GetPresentByDonor(string donorName)
        {
            var present = await _presentRepository.GetPresentByDonor(donorName);
            if (present == null) return null;
            return MapToDTO(present);
        }

        public async Task<PresentDTOs?> GetPresentByAmount(int amount)
        {
            var present = await _presentRepository.GetPresentByAmount(amount);
            if (present == null) return null;
            return MapToDTO(present);
        }

        public async Task<int?> GetPresentPrice(int id)
        {
            return await _presentRepository.GetPresentPrice(id);
        }

        public async Task UpdatePresent(int id, PresentDTOs presentDto)
        {
            try
            {
                var present = await _presentRepository.GetPresentById(id);
                if (present == null)
                {
                    return;
                }

                present.Name = presentDto.Name;
                present.Description = presentDto.Description;
                present.Price = presentDto.Price;
                present.DonorId = presentDto.DonorId;
                present.PurchacesAmount = presentDto.PurchacesAmount;
                present.PictureUrl = presentDto.PictureUrl;
                present.Category = presentDto.CategoryId;

                await _presentRepository.UpdatePresent(present);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating present with ID {Id}", id);
                throw;
            }
        }

        public async Task<List<PresentDTOs>> GetPresentsSortedByPopularity()
        {
            var presents = await _presentRepository.GetPresentsSortedByPopularity();
            var dtos = new List<PresentDTOs>();
            foreach (var p in presents)
            {
                dtos.Add(MapToDTO(p));
            }
            return dtos;
        }

        private static PresentDTOs MapToDTO(Present present)
        {
            if (present == null) return null;
            return new PresentDTOs
            {
                Id = present.Id,
                Name = present.Name,
                Description = present.Description,
                DonorId = present.DonorId,
                Price = present.Price,
                PurchacesAmount = present.PurchacesAmount,
                PictureUrl = present.PictureUrl,
                CategoryId = present.Category
            };
        }
    }
}