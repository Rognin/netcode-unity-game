using System;
using System.Collections.Generic;

namespace PlayerUI
{
    public static class MapRegistry
    {
        private static List<MapMarkerManager> mapManagers = new List<MapMarkerManager>();

        public static event Action<MapMarkerManager> OnMapRegistered;

        public static void RegisterMap(MapMarkerManager map)
        {
            mapManagers.Add(map);
            OnMapRegistered?.Invoke(map);
        }

        public static void UnregisterMap(MapMarkerManager map)
        {
            mapManagers.Remove(map);
        }

        public static IEnumerable<MapMarkerManager> AllMapManagers => mapManagers;
    }
}