using Explores_of_Tomorrow.Domain.Interfaces;

namespace Explores_of_Tomorrow.Service.Interface
{
    public interface IPlayerService
    {
        IPlayer Player { get; }
        void StartService();
    }
}