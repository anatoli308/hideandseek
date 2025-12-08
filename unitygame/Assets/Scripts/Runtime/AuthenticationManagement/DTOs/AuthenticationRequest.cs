using System;

namespace Tolik.SoF2Remake.Runtime
{
    [Serializable]
    public class AuthenticationRequest
    {
        public string username;
        public string password;
        public string email;
    }
}