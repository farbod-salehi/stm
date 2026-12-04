using System;
using System.Collections.Generic;
using System.Text;

namespace STM.Domain.Entities.Authentication
{
    public enum OtpPurpose
    {
        SignUp = 1,
        
        SignIn = 2,

        ForgotPassword = 3,

        ResetPassword = 4,

        ChangeEmail = 5,

    }
}
