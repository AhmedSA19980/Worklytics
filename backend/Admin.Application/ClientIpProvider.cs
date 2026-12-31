using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Admin.Core.interfaces.clientprovider;
using Microsoft.AspNetCore.Http;

namespace Admin.Application
{
    public class ClientIpProvider :IClientIpProvider
    {

        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClientIpProvider(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetClientIpAddress()
        {
            var ipAddress = _httpContextAccessor
                .HttpContext?
                .Connection
                .RemoteIpAddress;

            if (ipAddress is null)
                return null;

            if (ipAddress.IsIPv4MappedToIPv6)
                ipAddress = ipAddress.MapToIPv4();

            return ipAddress.ToString();
        }
    }
}
