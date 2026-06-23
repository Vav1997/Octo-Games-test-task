

namespace AddressableManagement {
    public static class Paths {

        public static string ScreenPath(this string screenName) {
            return string.Format(screensPath, screenName);
        }

        public static string PopupsPath(this string popupName) {
            return string.Format(popupsPath, popupName, popupName);
        }

        public static string ScriptablesPath(this string scriptableName) {
            return string.Format(scriptablePath, scriptableName);
        }

        public static string screensPath = "Assets/Prefabs/Screens/{0}.prefab";
        public static string popupsPath = "Assets/Prefabs/Popups/{0}/{1}.prefab";
        public static string scriptablePath = "Assets/ScriptableData/{0}.asset";

    }
}