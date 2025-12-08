namespace Tolik.HideAndSeek.Runtime
{
    /// <summary>
    /// Called when the user clicks the "Register" button on the login view to switch to the registration view
    /// </summary>
    internal class ChangeToRegisterEvent : AppEvent { }

    /// <summary>
    /// Called when the user clicks the "Back" button on the registration view to switch back to the login view
    /// </summary>
    internal class ChangeToLoginEvent : AppEvent { }

    /// <summary>
    /// Called when the user clicks the "Login" button on the login view
    /// </summary>
    internal class PlayerLoginEvent : AppEvent
    {
        public string username;
        public string password;
    }

    /// <summary>
    /// Called when the user clicks the "Register" button on the registration view
    /// </summary>
    internal class PlayerRegisterEvent : AppEvent
    {
        public string username;
        public string password;
        public string confirmPassword;
        public string email;
    }
}
