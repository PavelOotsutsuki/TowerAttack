using UnityEngine;

namespace Tools.Settings
{
    public static class GameSettings
    {
        public const LanguageType Language = LanguageType.RU;
        public const float DefaultEffectDelayBeforeComplete = 1f;
        public const string HandTransfer_DBLog = "HAND_TRANSFER";
        public static readonly Vector2 CardSize = new Vector2(150f, 210f);
        public static readonly Vector2 CanvasReferenceResolution = new Vector2(1920f, 1080f);
        public static readonly int[] DefaultCardNumbers = new int[50]
        //{
        //     1, 2, 3, 4, 5, 6, 7, 8, 9,10,
        //    11,12,13,14,15,16,17,18,19,20,
        //    21,22,23,24,26,27,28,29,30,
        //    31,32,33,34,35,36,37,38,39,40,
        //    41,42,43,44,45,46,47,48,49,50, 51
        //};
        {
             1, 2, 3, 4, 5, 6, 7, 8, 9,10,
            11,12,13,14,15,16,17,18,19,20,
            21,22,23,24,25,26,27,28,29,30,
            31,32,33,34,35,36,37,38,39,40,
            41,42,43,44,45,46,47,48,49,50
        };
        public const int DelayForCheckObjectOnExists = 10000;
    }
}