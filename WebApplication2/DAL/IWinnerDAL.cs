using System.Reflection;
using WebApplication2.Models;
using WebApplication2.Models.DTO;

namespace WebApplication2.DAL
{
    public interface IWinnerDAL
    {
        Task AddWinner(WinnerModel winner);
        Task DeleteWinner(int userId);
        //public   Task UpdateWinner(WinnerModel winner);
        Task<WinnerModel?> WinnerBYId(int userId);
        // פונקציה חדשה לשליפת כל הזוכים
        Task<List<WinnerModel>> GetAllWinners();
        Task<bool> IsGiftAlreadyWonAsync(int giftId);
}
}
