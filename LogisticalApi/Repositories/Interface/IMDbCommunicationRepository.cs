using LogisticalApi.Models;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbCommunicationRepository
    {
        IEnumerable<Communication> GetCommunication();
        Communication GetCommunicationById(Guid id);
        Communication CreateCommunication(Communication communication);
        Communication UpdateCommunication(Communication communication);
        bool DeleteCommunication(Guid id);
    }
}
