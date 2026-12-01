using Explores_of_Tomorrow.Domain;
using Explores_of_Tomorrow.Domain.Interfaces;
using Explores_of_Tomorrow.Service.Interface;

namespace Explores_of_Tomorrow.Service.Artifact
{
    public class PlayerService : IPlayerService
    {
        public IPlayer Player { get; private set; }
        public void StartService()
        {
            Player = new Player();
        }
    }
}