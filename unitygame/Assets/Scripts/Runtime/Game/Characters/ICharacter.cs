using Unity.Netcode;

namespace Tolik.SoF2Remake.Runtime
{
    internal interface ICharacter
    {
        NetworkObject NetworkObject { get; }
    }
}
