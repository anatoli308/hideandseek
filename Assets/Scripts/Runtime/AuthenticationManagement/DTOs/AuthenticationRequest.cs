using System;

namespace Tolik.HideAndSeek.Runtime
{
    [Serializable]
    public class AuthenticationRequest
    {
        public string username;
        public string password;
        public string email;
    }
}