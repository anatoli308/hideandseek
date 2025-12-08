using Unity.Netcode;

namespace Tolik.HideAndSeek.Runtime
{
    internal interface ICharacter
    {
        NetworkObject NetworkObject { get; }
    }
}
