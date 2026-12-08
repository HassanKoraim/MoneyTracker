using System;
using System.Collections.Generic;
using System.Linq;
//using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace MoneyTracker.Application.DTOs.UserDTOs
{
    public class AuthUserResponseDTO
    {
        public string? message { get; set; }
        public bool IsAuthenticated { get; set; }
        public string? UserName { get; set; }
        public string ? Email { get; set; }
        public List<string>? Roles { get; set; }
        public string? Token { get; set; }

        [JsonIgnore]
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiration { get; set; }

    }
}
