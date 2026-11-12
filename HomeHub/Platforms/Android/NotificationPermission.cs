using Android;
using Microsoft.Maui.ApplicationModel;

namespace HomeHub.Platforms.Android;

public class NotificationPermission : Permissions.BasePlatformPermission
{
    public override (string androidPermission, bool isRuntime)[] RequiredPermissions
    {
        get
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(33))
            {
                return new[]
                {
                    ("android.permission.POST_NOTIFICATIONS", true)
                };
            }

            return Array.Empty<(string androidPermission, bool isRuntime)>();
        }
    }
}
