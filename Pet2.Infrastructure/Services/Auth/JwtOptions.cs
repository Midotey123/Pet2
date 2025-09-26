using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Services.Auth
{
    public class JwtOptions
    {
        public string SecretKey { get; set; }
        //public int ExpiresMinutes { get; set; }
        public int ExpiresHours { get; set; }
    }
}
