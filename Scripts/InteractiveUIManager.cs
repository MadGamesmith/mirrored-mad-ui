using SWP.MadExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SWP.MadUI 
{
    public static class InteractiveUIManager // 2DO replace inputs to InputManagerBase
    {
        private static ControlScheme controlScheme;
        private static GamepadLayout selectedLayout;
        private static Canvas panelsContainer;
        private static bool panelIsSpawning, cancelPanelSpawn, panelIsActive;
        private static UIPanel currentActivePanel;

        internal const string OpenTrigger = "Open";
        internal const string CloseTrigger = "Close";
        internal const string ActiveBoolean = "Active";

        /// <summary>
        /// Inkokes on panel opening or closing panel initialized
        /// </summary>
        public static event Action<bool> OnPanelOpenedInitalized;
        /// <summary>
        /// Ivoked on successful spawn of the panel prefab
        /// </summary>
        public static event Action<UIPanel> OnPanelSpawned;
        /// <summary>
        /// Invoked on <see cref="MadButton"/> highlight
        /// </summary>
        public static event Action<int> OnButtonHighlight;
        /// <summary>
        /// Invoked on <see cref="MadButton"/> submit
        /// </summary>
        public static event Action<int> OnButtonSubmit;

        public static Canvas PanelsContainer
        {
            get
            {
                ContainerCheck();
                return panelsContainer;
            }
        }

        /// <summary>
        /// Invoke on game state change
        /// </summary>
        public static void ClearSpawning()
        {
            if (panelIsSpawning)
            {
                cancelPanelSpawn = true;
            }
        }

        /// <summary>
        /// Use to open UI panel
        /// </summary>
        /// <param name="panelAsset">AssetReference to the panel asset</param>
        /// <param name="activateOnClose">Reference to the panel that will be activated after closing this panel</param>


        public static async void SpawnPanel(
            AssetReference panelAsset, UIPanel activateOnClose = null, Action<UIPanel> spawnedCallback = null,
            Action confirmBtnCallback = null, Action cancelBtnCallback = null, Action closeBtnCallback = null, Action panelCloseCallback = null)
        {
            ContainerCheck();

            if (!panelIsActive) OnPanelOpenedInitalized?.Invoke(true);
            panelIsActive = true;
            panelIsSpawning = true;

            await Task.Delay(100);

            var handle = panelAsset.InstantiateAsync(panelsContainer.transform);
            await handle.Task;
            if (cancelPanelSpawn)
            {
                Addressables.Release(handle);
                cancelPanelSpawn = false;
            }
            else
            {
                var panel = handle.Result.GetComponent<UIPanel>();
                panel.Initialize(handle, activateOnClose, confirmBtnCallback, cancelBtnCallback, closeBtnCallback, panelCloseCallback);
                spawnedCallback?.Invoke(panel);
                OnPanelSpawned?.Invoke(panel);
            }
            panelIsSpawning = false;
        }

        internal static void RegisterLastPanelClose()
        {
            OnPanelOpenedInitalized?.Invoke(false);
            panelIsActive = false;
        }

        internal static void SetPanelAsActive(UIPanel panel)
        {
            if (currentActivePanel)
            {
                if (currentActivePanel.PersistentPanel) currentActivePanel.Deactivate();
                else currentActivePanel.ClosePanel();
            }
            EventSystem.current.SetSelectedGameObject(null);
            currentActivePanel = panel;
        }

        private static void ContainerCheck()
        {
            if (!panelsContainer)
            {
                var containerGO = GameObject.Instantiate(MadUISettings.UiContainerPrefab);
                GameObject.DontDestroyOnLoad(containerGO);
                panelsContainer = containerGO.GetComponent<Canvas>();
            }
        }

        internal static void RegisterButtonHighlight(int effectIndex) => OnButtonHighlight?.Invoke(effectIndex);

        internal static void RegisterButtonSubmit(int effectIndex) => OnButtonSubmit?.Invoke(effectIndex);
    }
}
