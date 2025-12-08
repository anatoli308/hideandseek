using System;

namespace Tolik.HideAndSeek.Runtime
{
    [Serializable]
    public class AuthenticationResponse
    {
        public string message;
        public string playerId;
        public string username;
        public string token;
    }
}
