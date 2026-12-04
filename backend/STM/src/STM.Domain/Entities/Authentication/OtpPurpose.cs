using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Entities.Authentication
{
    public enum OtpPurpose
    {
        SignUp = 1,

        ForgotPassword = 2,

        ResetPassword = 3,

        ChangeEmail = 4
    }
}
