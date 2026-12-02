using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace HockeyMarket;

// Explicit MAIN/LAUNCHER intent ensures Android shows HockeyMarket in the app drawer.
[Activity(
    Label = "HockeyMarket",
    Icon = "@mipmap/appicon",
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = false,
    Exported = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize
        | ConfigChanges.Orientation
        | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize
        | ConfigChanges.Density)]
[IntentFilter(new[] { Intent.ActionMain }, Categories = new[] { Intent.CategoryLauncher })]
public class MainActivity : MauiAppCompatActivity
{
}
