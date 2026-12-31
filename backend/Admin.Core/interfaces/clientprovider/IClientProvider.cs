using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.interfaces.clientprovider
{
    public interface IClientIpProvider
    {
        string? GetClientIpAddress();
    }
}
