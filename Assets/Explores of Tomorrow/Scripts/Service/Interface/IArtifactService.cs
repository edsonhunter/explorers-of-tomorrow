using System.Collections.Generic;
using Explores_of_Tomorrow.Domain.Interfaces;

namespace Explores_of_Tomorrow.Service.Interface
{
    public interface IArtifactService
    {
        IList<IArtifact> Artifacts { get; }

        void StartService();
    }
}