using RailroaderModSettings;

namespace better_ui_mod;

public sealed class Settings
{
	[ModSetting("Show max capacity on cargo wagons, tenders, diesel locomotives, coaling towers and diesel fuel stands")]
	public bool ShowComsumablesCapacity = true;
	
	[ModSetting("Show a button in the 'Employees' menu that takes you to the steam profile of the selected player")]
	public bool ShowSteamProfileButton = true;
	
	[ModSetting("Setting the reverser to -10% will sometimes make the control window show 'N', and sometimes -10. This tweak makes it consistently show -10.")]
	public bool NeutralTweak = true;
	
	// Logging
	
	[ModSetting("Log messages to the in-game console as well as Player.log", Section = "Logging")]
	public bool LogToConsole = false;
}