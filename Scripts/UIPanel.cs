using SWP.MadExtensions;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace SWP.MadUI
{
    [RequireComponent(typeof(CanvasGroup))]
    [RequireComponent(typeof(Animator))]
    public class UIPanel : MonoBehaviour
    {
        [Tooltip("Panel will stay open and inactive if another panel is opened.")]
        [SerializeField] bool persistentPanel = true;
        [SerializeField] Animator animator;
        [SerializeField] CanvasGroup mainCanvasGroup, keyboardCanvasGoup, gamepadCanvasGroup;
        [Tooltip("Optional. If assigned this selectable will be selected if controlled by a gamepad")]
        [SerializeField] Selectable gamepadSelectable;
        [Tooltip("Optional. Use for OK / Cancel type panels")]
        [SerializeField] Button confirmBtn;
        [Tooltip("Optional. Use for OK / Cancel type panels")]
        [SerializeField] Button cancelBtn;
        [Tooltip("Optional. Use to close panels without any extra logic")]
        [SerializeField] Button closeBtn;

        protected bool isActive;
        private UIPanel activateOnClose;
        private Action cancelBtnCallback, confirmBtnCallback, closeBtnCallback, panelCloseCallback;
        private AsyncOperationHandle<GameObject> spawnHandle;
        private Selectable currentGamepadSelectable;
        protected bool isHidden;

        protected Button ConfirmButton => confirmBtn;
        protected Button CancelButton => cancelBtn;
        protected Button CloseButton => closeBtn;
        protected Animator PanelAnimator => animator;

        protected UIPanel ActivateOnClosePanel => activateOnClose;
        protected virtual bool CloseOnUICancel { get; } = true;
        internal bool PersistentPanel => persistentPanel;

        protected virtual void Awake()
        {
            mainCanvasGroup.alpha = 0f;
            if (confirmBtn) confirmBtn.onClick.AddListener(ConfirmButtonLogic);
            if (cancelBtn) cancelBtn.onClick.AddListener(CancelButtonLogic);
            if (closeBtn) closeBtn.onClick.AddListener(CloseButtonLogic);
        }

        protected virtual void OnEnable() => SubscribeToEvents(true);

        protected virtual void OnDisable() => SubscribeToEvents(false);

        protected virtual void SubscribeToEvents(bool subscribe)
        {
            if (subscribe)
            {
                PanelClosedBehaviour.OnPanelClosed += DisposeCheck;
                InputManagerBase.OnSchemeSet += SchemeSwitch;
                InputManagerBase.OnGamepadBtnInput += GamepadInput;
                InputManagerBase.OnUICancelInput += UICancelInput;
            }
            else
            {
                PanelClosedBehaviour.OnPanelClosed -= DisposeCheck;
                InputManagerBase.OnSchemeSet -= SchemeSwitch;
                InputManagerBase.OnGamepadBtnInput -= GamepadInput;
                InputManagerBase.OnUICancelInput -= UICancelInput;
            }
        }

        protected virtual void UICancelInput()
        {
            if (CloseOnUICancel && isActive)
                StartCoroutine(GamepadClose());
        }

        /// <summary>
        /// Closes panel without invoking closing panel event
        /// </summary>
        public virtual void ClosePanel()
        {
            if (!isActive) return;
            animator.SetTrigger(InteractiveUIManager.CloseTrigger);
            Deactivate();
            if (activateOnClose) activateOnClose.SetAsActive();
            else InteractiveUIManager.RegisterLastPanelClose();
            panelCloseCallback?.Invoke();
        }

        /// <summary>
        /// Selectable set here will have higher priority than gamepadSelectable assigned in the inspector. Useful for dynamic solution
        /// </summary>
        public void OverrideGamepadSelectable(Selectable selectable) => currentGamepadSelectable = selectable;

        /// <summary>
        /// Closes panel with invoking confirm panel event
        /// </summary>
        protected virtual void ConfirmButtonLogic()
        {
            ClosePanel();
            confirmBtnCallback?.Invoke();
        }

        /// <summary>
        /// Closes panel with invoking cancel panel event
        /// </summary>
        protected virtual void CancelButtonLogic()
        {
            ClosePanel();
            cancelBtnCallback?.Invoke();
        }

        /// <summary>
        /// Closes panel with invoking close panel event
        /// </summary>
        protected virtual void CloseButtonLogic()
        {
            ClosePanel();
            closeBtnCallback?.Invoke();
        }

        /// <summary>
        /// Input captured from gamepad. Base method invokes CloseButtonLogic on EastButton
        /// </summary>
        protected virtual void GamepadInput(GamepadButton input, bool on) {  }

        private IEnumerator GamepadClose()
        {
            yield return null;
            CloseButtonLogic();
        }

        internal void Initialize(AsyncOperationHandle<GameObject> handle, UIPanel activateOnClose, Action confirmBtnCallback, Action cancelBtnCallback, Action closeBtnCallback, Action panelCloseCallback)
        {
            spawnHandle = handle;
            this.activateOnClose = activateOnClose;
            this.confirmBtnCallback = confirmBtnCallback;
            this.cancelBtnCallback = cancelBtnCallback;
            this.closeBtnCallback = closeBtnCallback;
            this.panelCloseCallback = panelCloseCallback;
            animator.SetTrigger(InteractiveUIManager.OpenTrigger);
            SetAsActive();
        }

        internal void SetAsActive()
        {
            isActive = true;
            mainCanvasGroup.interactable = true;
            mainCanvasGroup.blocksRaycasts = true;
            InteractiveUIManager.SetPanelAsActive(this);
            animator.SetBool(InteractiveUIManager.ActiveBoolean, true);
            SchemeSwitch(InputManagerBase.CurrentScheme);
        }

        internal void Deactivate()
        {
            isActive = false;
            mainCanvasGroup.interactable = false;
            mainCanvasGroup.blocksRaycasts = false;
            animator.SetBool(InteractiveUIManager.ActiveBoolean, false);
        }

        private void DisposeCheck(Animator animator)
        {
            if (animator == this.animator && !isHidden && spawnHandle.IsValid())
                Addressables.Release(spawnHandle);
        }

        protected void ReleasePanel()
        {
            if (spawnHandle.IsValid())
                Addressables.Release(spawnHandle);
        }

        protected virtual void SchemeSwitch(ControlScheme newScheme)
        {
            if (!isActive) return;
            var gamepadControlled = newScheme == ControlScheme.Gamepad;
            if (gamepadControlled)
            {
                if (currentGamepadSelectable)
                    StartCoroutine(SelectSelectable(currentGamepadSelectable));

                else
                    StartCoroutine(SelectSelectable(gamepadSelectable));
            }
            else
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
            gamepadCanvasGroup.alpha = gamepadControlled ? 1f : 0f;
            gamepadCanvasGroup.interactable = gamepadControlled;
            gamepadCanvasGroup.blocksRaycasts = gamepadControlled;
            keyboardCanvasGoup.alpha = gamepadControlled ? 0f : 1f;
            keyboardCanvasGoup.interactable = !gamepadControlled;
            keyboardCanvasGoup.blocksRaycasts = !gamepadControlled;
        }

        private IEnumerator SelectSelectable(Selectable selectable)
        {
            if (selectable)
            {
                yield return new WaitUntil(() => selectable.interactable);
                EventSystem.current.SetSelectedGameObject(selectable.gameObject);
            }
        }

        protected virtual void SetHide(bool hide)
        {
            if (!isActive) return;
            isHidden = hide;
            if (hide)
            {
                animator.SetTrigger(InteractiveUIManager.CloseTrigger);
                Deactivate();
            }
            else
            {
                animator.SetTrigger(InteractiveUIManager.OpenTrigger);
                SetAsActive();
            }
        }
    }
}
