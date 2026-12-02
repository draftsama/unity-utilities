namespace Modules.Utilities
{
    /// <summary>
    /// The text a DataTransceiver server broadcasts so clients can find it: <c>{tag}|{port}</c>.
    /// The tag must not contain '|'.
    /// </summary>
    public static class DiscoveryBeacon
    {
        public static string Format(string tag, int port) => $"{tag}|{port}";

        /// <summary>
        /// True when <paramref name="text"/> is a beacon whose tag equals <paramref name="tag"/>
        /// exactly (ordinal) and whose port is in 1–65535.
        /// </summary>
        public static bool TryRead(string text, string tag, out int port)
        {
            port = 0;
            if (string.IsNullOrEmpty(text) || tag == null) return false;

            var separator = text.IndexOf('|');
            if (separator < 0 || separator != tag.Length) return false;
            if (string.CompareOrdinal(text, 0, tag, 0, tag.Length) != 0) return false;

            var portText = text.Substring(separator + 1);
            if (!int.TryParse(portText, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var parsed)) return false;
            if (parsed < 1 || parsed > 65535) return false;

            port = parsed;
            return true;
        }
    }
}
