using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using Tools.Utils.Orthographyes;
using DG.Tweening;

namespace Tools.Utils
{
    public static class Utils
    {
        private static DateTime _lastGCTime = DateTime.Now;
        private static int _successCollect = 0;
        private static int _erroredCollect = 0;

        public static void DisposeAllStatics()
        {
            Orthography.Dispose();
        }
        public static List<T> Shuffle<T>(IEnumerable<T> targets)
        {
            List<T> shuffleList = new List<T>();
            List<T> cloneTargets = new List<T>();

            foreach (T item in targets)
            {
                cloneTargets.Add(item);
            }

            while (cloneTargets.Count > 0)
            {
                T item = cloneTargets[Random.Range(0, cloneTargets.Count)];
                shuffleList.Add(item);
                cloneTargets.Remove(item);
            }

            return shuffleList;
        }

        public static List<T> GetFlags<T>(T number) where T : Enum
        {
            List<T> result = new List<T>();
            int numberInt = Convert.ToInt32(number);

            for (int i = 1; i <= numberInt; i <<= 1)
            {
                if ((numberInt & i) == i)
                {
                    result.Add((T)(object)i);
                }
            }

            return result;
        }

        public static void StopSequence(Sequence sequence)
        {
            if (sequence != null)
            {
                if (sequence.IsActive())
                {
                    sequence.Kill();
                }
            }
        }

        private static async UniTask QuitOnEditor()
        {
            GameObject root = GameObject.Find("_gameRoot");
            GameObject root2 = GameObject.Find("GameSceneContext");

            if (root2 == null)
            {
                Debug.Log("Не найден объект root");
                return;
            }

            Object.Destroy(root);
            Object.Destroy(root2);
            await UniTask.Delay(15000);
            Debug.Log($"errored collect: {_erroredCollect}|||success collect: {_successCollect}||| all: {_erroredCollect + _successCollect}");
            await UniTask.Delay(100);
            // GC.WaitForPendingFinalizers();
            // GC.Collect();

            EditorApplication.isPlaying = false;
        }

        public static void Quit()
        {
#if UNITY_EDITOR
            {
                QuitOnEditor().Forget();
            }
#else
            {
                Application.Quit();
            }
#endif
        }

        public static void DestroyCTS(ref CancellationTokenSource cts, [CallerMemberName] string callerMethod = "",
                     [CallerFilePath] string callerFile = "",
                     [CallerLineNumber] int callerLine = 0)
        {
            if (cts == null)
                return;

            // Debug.Log($"DestroyCTS: {callerFile.Substring(callerFile.LastIndexOf('/') + 1).Replace(".cs", "")}.{callerMethod}, {callerLine}");

            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public static void PrintGCInfo()
        {
            int gen0Collections = GC.CollectionCount(0);
            int gen1Collections = GC.CollectionCount(1);
            int gen2Collections = GC.CollectionCount(2);

            Debug.Log($"<b>Количество сборок:</b> Gen0={gen0Collections}, Gen1={gen1Collections}, Gen2={gen2Collections}");
        }

        public static void CheckObjectOnExists(object obj, string name, string ownerPath, int delay = 20000)
        {
#if UNITY_EDITOR
            WeakReference weakRef = new WeakReference(obj);
            UniTask.Delay(delay).ContinueWith(async () =>
            {
                if ((DateTime.Now - _lastGCTime).TotalSeconds > 5)
                {
                    _lastGCTime = DateTime.Now;
                    // await Resources.UnloadUnusedAssets();
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    // await UniTask.Delay(10000);

                }

                if (weakRef.IsAlive)
                {
                    Debug.LogError($"🚨 УТЕЧКА: {name} всё ещё жив!");
                    _erroredCollect++;
                }
                else
                {
                    Debug.Log($"✅ {name} собран GC.");
                    _successCollect++;
                }

                if (ownerPath != null)
                    Debug.Log($"{name}: _owner = {ownerPath}");

            }).Forget();
#endif
        }

        public static void CheckThis_Disposable(bool isDisposed, string typeName)
        {
#if UNITY_EDITOR
            if (isDisposed)
                throw new Exception($"Объект {typeName} is Disposed!");
#endif
        }

        public static bool Dispose_Disposable(ref bool isDisposed, string typeName)
        {
#if UNITY_EDITOR
            if (isDisposed)
            {
                Debug.Log($"⚠️ Лишний Dispose() {typeName}-а");
                return false;
            }

            isDisposed = true;
            Debug.Log($"☑️ Dispose: {typeName}()");
#endif
            return true;
        }

        public static void StartInit_Monobeh(ref bool isInit, string typeName, GameObject gameObject, Action OnDestroyCancellation, ref string ownerPath)
        {
#if UNITY_EDITOR
            if (isInit)
                throw new Exception($"Объект {typeName} уже проинициализирован!");

            isInit = true;

            ownerPath = gameObject.name;
            Transform parent = gameObject.transform.parent;
            Transform current = gameObject.transform;

            while (parent != null)
            {
                int index = current.GetSiblingIndex();
                ownerPath = $"{parent.name}[{index}]/{ownerPath}";
                current = parent;
                parent = current.parent;
            }
#endif
            gameObject.GetCancellationTokenOnDestroy().Register(OnDestroyCancellation);

        }

        public static void StartInit_Serializable(ref bool isInit, string typeName)
        {
#if UNITY_EDITOR
            if (isInit)
                throw new Exception($"Объект {typeName} уже проинициализирован!");

            isInit = true;
#endif
        }

        public static void CheckThisIsInit_Monobeh(bool isInit, string typeName)
        {
#if UNITY_EDITOR
            if (isInit == false)
                throw new Exception($"Объект {typeName} не проинициализирован!");
#endif
        }

        public static void CheckThisIsAlive_Monobeh(MonoBehaviour obj, string typeName)
        {
#if UNITY_EDITOR
            if (obj == null)
                throw new Exception($"Объект {typeName} уже уничтожен!");
#endif
        }

        public static async UniTask WaitUntilDispose(IDisposable disposable, ICompletable completable, CancellationToken token)
        {
            await UniTask.WaitUntil(() => completable.IsComplete, cancellationToken: token);

            disposable.Dispose();
        }

        public static Color GetColorByString(string input, int divisor = 16)
        {
            if (string.IsNullOrWhiteSpace(input))
                return Color.black;

            input = Regex.Replace(input, @"[\p{Cf}\p{Cc}]", "");
            // 1. Делим строку на 6 частей
            List<string> chunks = SplitIntoSixParts(input);

            string hexResult = "#";

            foreach (string chunk in chunks)
            {
                // 2. Переводим часть строки в int (суммируем коды символов) 
                int charCodeSum = 0;
                foreach (char c in chunk)
                {
                    charCodeSum += (int)c;
                }

                // 3. Делим на 16 и получаем остаток (число от 0 до 15)
                //if (hexResult.Length % 2 == 0)
                //{
                int remainder = charCodeSum % divisor;

                // 4. Преобразуем остаток в шестнадцатеричную цифру (0-9, A-F)
                // Формат "X" дает заглавные латинские буквы
                hexResult += remainder.ToString("X");
                //}
                //else
                //{
                //    int remainder = charCodeSum % 8;

                //    // 4. Преобразуем остаток в шестнадцатеричную цифру (0-9, A-F)
                //    // Формат "X" дает заглавные латинские буквы
                //    hexResult += remainder.ToString("X");
                //}

            }

            // Убираем символ '#', если он есть, и добавляем в начало FF отвечающуб за альфа
            // UPD: не убираем решетку
            //string cleanHex = "FF" + hexResult.Replace("#", "");
            string cleanHex = hexResult + "FF";

            // Парсим строку в целое число в шестнадцатеричной системе
            //int argb = int.Parse(cleanHex, System.Globalization.NumberStyles.HexNumber);
            //Debug.Log($"{input}: {cleanHex}");

            if (ColorUtility.TryParseHtmlString(cleanHex, out Color color))
            {
                // Чем больше их сумма, тем более светлый получается цвет на нужном фоне. Поэтому, ставлю ограничения и переделываю с меньшим делителем
                if (color.r + color.g + color.b > 1.2f)
                {
                    return GetColorByString(input, divisor - 1);
                }

                return color;
            }
            else
                return Color.black;
        }

        private static List<string> SplitIntoSixParts(string input)
        {
            List<string> parts = new List<string>();
            int length = input.Length;

            int baseSize = length / 6;   // Базовый размер каждый строки
            int extraChars = length % 6; // Остаток, который нужно распределить

            int currentIndex = 0;
            for (int i = 0; i < 6; i++)
            {
                // Если индекс части меньше остатка, добавляем ей 1 лишний символ
                int currentSize = baseSize + (i < extraChars ? 1 : 0);

                parts.Add(input.Substring(currentIndex, currentSize));
                currentIndex += currentSize;
            }

            return parts;
        }

        //public static async UniTask DoAnimationAsync(CancellationToken ct, Tween tween)
        //{
        //    AutoResetUniTaskCompletionSource tcs = AutoResetUniTaskCompletionSource.Create();

        //    // Подписываемся на завершение твина
        //    tween.OnComplete(() => tcs.TrySetResult());
        //    tween.OnKill(() => tcs.TrySetResult());

        //    // При отмене токена — убиваем твин
        //    using (ct.Register(() => tween.Kill()))
        //    {
        //        await tcs.Task;
        //    }
        //}

        //public static async UniTask CancelledExecute(CancellationToken mainToken, string className, Func<CancellationToken, UniTask> asyncAction, string methodName, CancellationToken? localToken = null)
        //{
        //    if (mainToken.IsCancellationRequested)
        //        return;

        //    localToken ??= mainToken;

        //    try
        //    {
        //        await asyncAction(localToken.Value);
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        Debug.Log($"ОТМЕНА ТОКЕНА: {methodName}: {className}");
        //    }
        //}

        //public static async UniTask<T> CancelledExecute<T>(CancellationToken mainToken, string className, Func<CancellationToken, UniTask<T>> asyncAction, string methodName, CancellationToken? localToken = null)
        //{
        //    if (mainToken.IsCancellationRequested)
        //        return default;

        //    localToken ??= mainToken;

        //    try
        //    {
        //        return await asyncAction(localToken.Value);
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        Debug.Log($"ОТМЕНА ТОКЕНА: {methodName}: {className}");
        //        return default;
        //    }
        //}

        //public static async Task WrapWithCancellation(CancellationToken token,
        //Func<Task> asyncAction,
        //string callerName = null)
        //{
        //    if (token.IsCancellationRequested)
        //        return;

        //    try
        //    {
        //        await asyncAction();
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        Debug.Log($"ОТМЕНА ТОКЕНА: {callerName ?? "Unknown"}");
        //    }
        //}

        //// Версия с возвращаемым значением
        //public static async Task<T> WrapWithCancellation<T>(
        //    CancellationToken token,
        //    Func<Task<T>> asyncAction,
        //    string callerName = null)
        //{
        //    if (token.IsCancellationRequested)
        //        return default;

        //    try
        //    {
        //        return await asyncAction();
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        Debug.Log($"ОТМЕНА ТОКЕНА: {callerName ?? "Unknown"}");
        //        return default;
        //    }
        //}
    }
}