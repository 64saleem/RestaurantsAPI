using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Domain.Entities
{
    public class ApiKey
    {
        public int Id { get; set; }
        public string Key { get; set; } = default!;
        public string ClientID { get; set; } = default!;
        public DateTime CreationTime { get; set; } = default!;
    }
}
