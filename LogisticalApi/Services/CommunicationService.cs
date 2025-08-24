using System;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using System.Collections.Generic;
using LogisticalApi.Models;

namespace LogisticalApi.Services
{
    public class CommunicationService : ICommunicationService
    {
        private readonly IMDbCommunicationRepository repository;
        public CommunicationService(IMDbCommunicationRepository repository)
        {
            this.repository = repository;
        }

        public IEnumerable<Communication> GetCommunication()
        {
            return repository.GetCommunication();
        }

        public Communication GetCommunicationById(Guid id)
        {
            return repository.GetCommunicationById(id);
        }

        public Communication CreateCommunication(Communication communication)
        {
            return repository.CreateCommunication(communication);
        }

        public Communication UpdateCommunication(Communication item)
        {
            return repository.UpdateCommunication(item);
        }

        public bool DeleteCommunication(Guid Id)
        {
            return repository.DeleteCommunication(Id);
        }
    }
}
