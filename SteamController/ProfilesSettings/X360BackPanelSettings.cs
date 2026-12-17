using System.ComponentModel;
using System.Configuration;

namespace SteamController.ProfilesSettings
{
    internal class X360BackPanelSettings : BackPanelSettings
    {
        private const String MappingsDescription = @"Shortcuts are to be changed in future release.";

        public static X360BackPanelSettings Default { get; } = new X360BackPanelSettings();

        public X360BackPanelSettings() : base("X360BackPanelSettings")
        {
        }

        [Description(MappingsDescription)]
        public VirtualX360Code L4_X360
        {
            get { return Get<VirtualX360Code>("L4_X360", VirtualX360Code.None); }
            set { Set("L4_X360", value); }
        }

        [Description(MappingsDescription)]
        public VirtualX360Code L5_X360
        {
            get { return Get<VirtualX360Code>("L5_X360", VirtualX360Code.None); }
            set { Set("L5_X360", value); }
        }

        [Description(MappingsDescription)]
        public VirtualX360Code R4_X360
        {
            get { return Get<VirtualX360Code>("R4_X360", VirtualX360Code.None); }
            set { Set("R4_X360", value); }
        }

        [Description(MappingsDescription)]
        public VirtualX360Code R5_X360
        {
            get { return Get<VirtualX360Code>("R5_X360", VirtualX360Code.None); }
            set { Set("R5_X360", value); }
        }

        [Description("Lets back paddles click the mouse (at its current position) without letting go of the controller - useful for games with native gamepad support that still need occasional mouse clicks, e.g. 2D MMOs.")]
        public VirtualMouseCode L4_MOUSE
        {
            get { return Get<VirtualMouseCode>("L4_MOUSE", VirtualMouseCode.MOUSE_LEFT); }
            set { Set("L4_MOUSE", value); }
        }

        [Description(MappingsDescription)]
        public VirtualMouseCode L5_MOUSE
        {
            get { return Get<VirtualMouseCode>("L5_MOUSE", VirtualMouseCode.None); }
            set { Set("L5_MOUSE", value); }
        }

        [Description(MappingsDescription)]
        public VirtualMouseCode R4_MOUSE
        {
            get { return Get<VirtualMouseCode>("R4_MOUSE", VirtualMouseCode.MOUSE_RIGHT); }
            set { Set("R4_MOUSE", value); }
        }

        [Description(MappingsDescription)]
        public VirtualMouseCode R5_MOUSE
        {
            get { return Get<VirtualMouseCode>("R5_MOUSE", VirtualMouseCode.None); }
            set { Set("R5_MOUSE", value); }
        }
    }
}