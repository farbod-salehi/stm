using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Entities.Users
{
    public static class UserLoginAttemptConstants
    {
        public const int EmailMaxLength = 256;
        public const int IpAddressMaxLength = 64;
        public const int UserAgentMaxLength = 512;
        public const int DeviceIdMaxLength = 64;
    }
}
