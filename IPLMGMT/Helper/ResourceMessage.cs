using System.Net.NetworkInformation;
using System.Resources;

namespace IPLMGMT.Helper
{
    public static class ResourceMessage
    {
        private static ResourceManager? _commonResourceManager;
        private static ResourceManager? _serviceResourceManager;

        private static string _defaultResourceFilePath = ResourceConstant.CommonResourceFilePath;

        static ResourceMessage()
        {
            // Sets the common resource file path and initializes the ResourceManager
            _commonResourceManager = new ResourceManager(_defaultResourceFilePath, typeof(ResourceMessage).Assembly);
        }

        // Sets the service specific resource file path and initializes the ResourceManager
        public static void Initialize(string resourceFilePath)
        {
            if (string.IsNullOrEmpty(resourceFilePath))
            {
                throw new ArgumentException(ResourceConstant.ResourceFileEmptyMsg, nameof(resourceFilePath));
            }

            _serviceResourceManager = new ResourceManager(resourceFilePath, typeof(ResourceMessage).Assembly);
        }

        public static string GetMessage(string key, params object?[] obj)
        {
            if (key == null)
            {
                return string.Empty;
            }

            var formatString = _serviceResourceManager?.GetString(key) ?? _commonResourceManager?.GetString(key);

            return string.Format(formatString ?? string.Empty, obj);
        }
     
    }
}
