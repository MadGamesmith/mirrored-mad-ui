using SWP.MadExtensions;
using System;
using System.Collections;
using UnityEngine;

namespace SWP.MadUI
{
    public class Blackout : ManagerBehaviour<Blackout>
    {
        [SerializeField] CanvasGroup canvasGroup;
        [SerializeField] CanvasGroup simpleGroup;
        [SerializeField] CanvasGroup withLoadingGroup;

        private float alpha;

        public static void FadeToBlack_S(bool instantUnfade = false, Action fadeoutCallback = null, float time = default, bool withLoading = false)
            => Instance.FadeToBlack(instantUnfade, fadeoutCallback, time, withLoading);
        public static void Unfade_S(float unfadeTime = default, float unfadeDelay = default, Action delayCallback = null) => Instance.Unfade(unfadeTime, unfadeDelay, delayCallback);

        public override bool IsPersistent => true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Instantiate()
        {
            if (MadUISettings.Exists)
            {
                var manager = Instantiate(MadUISettings.BlackoutCanvasPrefab).GetComponent<Blackout>();
                manager.Initialize();
            }
        }

        public override void Initialize()
        {
            base.Initialize();
            alpha = MadUISettings.StartOnBlackout ? 1f : 0f;
            canvasGroup.alpha = alpha;
        }

        private void FadeToBlack(bool instantUnfade, Action fadeoutCallback, float time, bool withLoading)
        {
            StopAllCoroutines();

            simpleGroup.alpha = withLoading ? 0f : 1f;
            withLoadingGroup.alpha = withLoading ? 1f : 0f;

            if (time == default)
                time = MadUISettings.DefaultTransitionTime;

            StartCoroutine(FadeToBlackRoutine(instantUnfade, fadeoutCallback, time));
        }

        private void Unfade(float unfadeTime, float unfadeDelay, Action delayCallback)
        {
            StopAllCoroutines();

            if (unfadeTime == default)
                unfadeTime = MadUISettings.DefaultTransitionTime;

            StartCoroutine(UnfadeRoutine(unfadeTime, unfadeDelay, delayCallback));
        }

        private IEnumerator FadeToBlackRoutine(bool instantUnfade, Action fadeoutCallback, float time)
        {
            while (alpha < 1f)
            {
                alpha = Mathf.Clamp01(alpha + Time.unscaledDeltaTime / time);
                canvasGroup.alpha = alpha;
                yield return null;
            }

            fadeoutCallback?.Invoke();

            if (instantUnfade)
                yield return UnfadeRoutine(time, 0f, null);
        }

        private IEnumerator UnfadeRoutine(float unfadeTime, float unfadeDelay, Action delayCallback)
        {
            yield return new WaitForSecondsRealtime(unfadeDelay);
            delayCallback?.Invoke();
            while (alpha > 0f)
            {
                alpha = Mathf.Clamp01(alpha - Time.unscaledDeltaTime / unfadeTime);
                canvasGroup.alpha = alpha;
                yield return null;
            }
        }
    }
}
