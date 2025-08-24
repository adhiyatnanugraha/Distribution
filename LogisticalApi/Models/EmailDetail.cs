using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LogisticalApi.Models
{
    public record EmailDetail
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
