using MoonWorks;
using OfExultAndLament;

var appInfo = new AppInfo("Nizi", "Of Exult And Lament");
var windowCreateInfo = new WindowCreateInfo("Of Exult And Lament", 1920, 1080, ScreenMode.Windowed, true, false, true);
var framePacingSettings = FramePacingSettings.CreateUncapped(60, 5000);
new MyGame(appInfo, windowCreateInfo, framePacingSettings).Run();