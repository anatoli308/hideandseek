using UnityEngine;

namespace Tolik.HideAndSeek.Runtime
{
    /// <summary>
    /// Main view of the <see cref="MetagameApplication"></see>
    /// Globaler View für die Metagame-Anwendung. Beinhaltet die Hauptansichten
    /// </summary>
    public class MetagameView : View<MetagameApplication>
    {
        [SerializeField]
        LoginView m_LoginView;

        internal LoginView LoginView => m_LoginView;

        [SerializeField]
        RegisterView m_RegisterView;

        internal RegisterView RegisterView => m_RegisterView;
    }
}
