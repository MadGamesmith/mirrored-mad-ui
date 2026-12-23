using SWP.MadExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SWP.MadUI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class MadCanvasGroup : MonoBehaviour
    {
        [SerializeField] BuildType visibleInBuildType;
        [SerializeField] ControlScheme visibleInScheme;
        [SerializeField] GamepadLayout visibleInLayout;
        [SerializeField] bool overrideInteractions = true;

        private CanvasGroup canvasGroup;
        private ControlScheme currentScheme;
        private GamepadLayout currentLayout;

        public static event Func<BuildType> BuildType;

        private void OnEnable()
        {
            InputManagerBase.OnSchemeSet += ControlsChange;
        }

        private void OnDisable()
        {
            InputManagerBase.OnSchemeSet -= ControlsChange;
        }

        private void Awake() => canvasGroup = GetComponent<CanvasGroup>();

        private void Start()
        {
            currentScheme = InputManagerBase.CurrentScheme;
            ControlsUpdate();
        }

        private void ControlsChange(ControlScheme scheme)
        {
            currentScheme = scheme;
            ControlsUpdate();
        }

        private void ControllerLayoutUpdate(GamepadLayout layout)
        {
            currentLayout = layout;
            ControlsUpdate();
        }

        private void ControlsUpdate()
        {
            var layoutMatch = visibleInLayout == GamepadLayout.All || currentLayout == visibleInLayout;
            var schemeMatch = visibleInScheme == ControlScheme.All || currentScheme == visibleInScheme;
            var buildMatch = true;

            if (BuildType != null)
                buildMatch = visibleInBuildType == MadExtensions.BuildType.All || BuildType.Invoke() == visibleInBuildType;

            var match = layoutMatch && schemeMatch && buildMatch;

            canvasGroup.alpha = match ? 1f : 0f;
            if (overrideInteractions)
            {
                canvasGroup.interactable = match;
                canvasGroup.blocksRaycasts = match;
            }
        }
    }
}