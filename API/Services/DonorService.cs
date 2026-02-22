using API.DTOs;
using API.Interfaces;
using API.Models;
using Microsoft.Extensions.Logging;

namespace API.Services
{
    public class DonorService(IdonorRepository donorRepository, ILogger<DonorService> logger) : IdonorService
    {
        private readonly IdonorRepository _donorRepository = donorRepository;
        private readonly ILogger<DonorService> _logger = logger;

        public async Task<List<DonorDTOs>> GetAllDonors()
        {
            try
            {
                var donors = await _donorRepository.GetAllDonors();
                return donors.Select(MapToResponseDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all donors.");
                throw;
            }
        }

        public async Task<DonorDTOs?> GetDonorById(int id)
        {
            var donor = await _donorRepository.GetDonorById(id);
            if (donor == null)
            {
                _logger.LogWarning("Donor with ID {DonorId} was not found.", id);
                return null;
            }
            return MapToResponseDto(donor);
        }

        public async Task AddDonor(DonorDTOs donorDto)
        {
            try
            {
                var donor = new Donor
                {
                    FirstName = donorDto.FirstName,
                    LastName = donorDto.LastName,
                    Email = donorDto.Email,
                    Phone = donorDto.Phone,
                    Password = donorDto.Password,
                    UserName = donorDto.UserName
                };
                await _donorRepository.AddDonor(donor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new donor with email {Email}", donorDto.Email);
                throw;
            }
        }

        public async Task UpdateDonor(int id, DonorDTOs donorDto)
        {
            try
            {
                var donor = await _donorRepository.GetDonorById(id);
                if (donor == null)
                {
                    _logger.LogWarning("Update failed: Donor with ID {DonorId} not found.", id);
                    return;
                }

                donor.FirstName = donorDto.FirstName;
                donor.LastName = donorDto.LastName;
                donor.Email = donorDto.Email;
                donor.Phone = donorDto.Phone;
                donor.Password = donorDto.Password;
                donor.UserName = donorDto.UserName;

                await _donorRepository.UpdateDonor(donor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating donor with ID {DonorId}", id);
                throw;
            }
        }

        public async Task DeleteDonor(int id)
        {
            try
            {
                await _donorRepository.DeleteDonor(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting donor with ID {DonorId}", id);
                throw;
            }
        }

        public async Task<DonorDTOs?> GetDonorByEmail(string email)
        {
            var donor = await _donorRepository.GetDonorByEmail(email);
            if (donor == null)
            {
                _logger.LogWarning("Donor with email {Email} not found.", email);
                return null;
            }
            return MapToResponseDto(donor);
        }

        public async Task<DonorDTOs?> GetDonorByFullName(string firstName, string lastName)
        {
            var donor = await _donorRepository.GetDonorByName(firstName, lastName);
            if (donor == null)
            {
                _logger.LogWarning("Donor with name {FirstName} {LastName} not found.", firstName, lastName);
                return null;
            }
            return MapToResponseDto(donor);
        }

        public async Task<DonorDTOs?> GetDonorByPresent(string presentName)
        {
            var donor = await _donorRepository.GetDonorByPresent(presentName);
            if (donor == null)
            {
                _logger.LogWarning("Donor for present '{PresentName}' not found.", presentName);
                return null;
            }
            return MapToResponseDto(donor);
        }

        public async Task<List<PresentDTOs>> GetDonorsPresents(int id)
        {
            try
            {
                var presents = await _donorRepository.GetDonorsPresents(id);
                return presents.Select(p => new PresentDTOs
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    PictureUrl = p.PictureUrl,
                    PurchacesAmount = p.PurchacesAmount
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching presents for donor ID {DonorId}", id);
                throw;
            }
        }

        private static DonorDTOs MapToResponseDto(Donor donor)
        {
            return new DonorDTOs
            {
                Id = donor.Id,
                FirstName = donor.FirstName,
                LastName = donor.LastName,
                Email = donor.Email,
                Phone = donor.Phone,
                Password = donor.Password,
                UserName = donor.UserName
            };
        }
    }
}