using API.Models;

namespace API.Interfaces
{
    public interface IlotteryRepository
    {
        Task<Person> MakeLottery(int presentId);
        Task UpdatePresentWinner(int presentId, int winnerId);
    }
}
