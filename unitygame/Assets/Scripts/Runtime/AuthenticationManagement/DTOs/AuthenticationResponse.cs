using System;

namespace Tolik.SoF2Remake.Runtime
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
