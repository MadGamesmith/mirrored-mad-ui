using SWP.MadExtensions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SWP.MadUI
{
    [CreateAssetMenu(fileName = nameof(MadUISettings), menuName = "Libraries/" + nameof(MadUISettings))]
    public class MadUISettings : Library<MadUISettings>
    {
        [Header("Interactive UI Settings")]
        [SerializeField] GameObject uiContainerPrefab;

        [Header("Blackuout Settings")]
        [SerializeField] bool startOnBlackout;
        [SerializeField] float defaultTransitionTime = 1f;
        [SerializeField] GameObject blackoutCanvasPrefab;

        public static GameObject UiContainerPrefab => Instance.uiContainerPrefab;
        public static GameObject BlackoutCanvasPrefab => Instance.blackoutCanvasPrefab;
        public static bool StartOnBlackout => Instance.startOnBlackout;
        public static float DefaultTransitionTime => Instance.defaultTransitionTime;
    }
}
