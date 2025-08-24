using System;
using System.Collections.Generic;
using LogisticalApi.Models;

namespace LogisticalApi.Services.Interface
{
    public interface IContactService
    {
        IEnumerable<Contact> GetContact();
        Contact GetContactById(Guid id);
        Contact CreateContact(Contact item);
        Contact UpdateContact(Contact contact);
        bool DeleteContact(Guid Id);
    }
}
