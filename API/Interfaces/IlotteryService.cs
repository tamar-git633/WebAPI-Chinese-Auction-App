using API.DTOs;

namespace API.Interfaces
{
    public interface IlotteryService
    {
        Task<PersonDTOs> MakeLottery(int presentId);
    }
}
