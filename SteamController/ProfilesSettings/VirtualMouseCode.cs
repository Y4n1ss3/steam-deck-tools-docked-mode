namespace SteamController.ProfilesSettings
{
    public enum VirtualMouseCode
    {
        None = 0,

        MOUSE_LEFT,
        MOUSE_RIGHT,
        MOUSE_MIDDLE
    }

    public static class VirtualMouseCodeExtensions
    {
        private static readonly Dictionary<VirtualMouseCode, Devices.MouseController.Button> codeToButton = new Dictionary<VirtualMouseCode, Devices.MouseController.Button>()
        {
            { VirtualMouseCode.MOUSE_LEFT, Devices.MouseController.Button.Left },
            { VirtualMouseCode.MOUSE_RIGHT, Devices.MouseController.Button.Right },
            { VirtualMouseCode.MOUSE_MIDDLE, Devices.MouseController.Button.Middle }
        };

        public static Devices.MouseController.Button? ToMouseButton(this VirtualMouseCode code)
        {
            if (codeToButton.TryGetValue(code, out var button))
                return button;
            return null;
        }
    }
}
