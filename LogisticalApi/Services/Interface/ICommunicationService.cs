using System;
using LogisticalApi.Models;

namespace LogisticalApi.Services.Interface
{
    public interface ICommunicationService
    {
        IEnumerable<Communication> GetCommunication();
        Communication GetCommunicationById(Guid id);
        Communication CreateCommunication(Communication item);
        Communication UpdateCommunication(Communication item);
        bool DeleteCommunication(Guid Id);
    }
}
