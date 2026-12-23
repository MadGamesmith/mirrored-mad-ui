using SWP.MadExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SWP.MadUI
{
    public class MadButton : Button
    {
        public enum ButtonStyle
        {
            /// <summary>
            /// Normal button function
            /// </summary>
            Normal = 0,
            /// <summary>
            /// Submit is registered on input down
            /// </summary>
            Rapid = 1,
            /// <summary>
            /// Button has to be "filled" before submit
            /// </summary>
            Fill = 2,
        }

        [SerializeField] GamepadButton assignedGamepadInput;
        [SerializeField] ButtonStyle buttonStyle;
        [SerializeField] Image lockedOverlay;
        [SerializeField] Image fill;
        [SerializeField] [Range(1f, 10f)] float speed = 1f;
        [SerializeField] int effectIndex = 0;
        [SerializeField] bool useAudio;

        private bool isPressed;
        private float timer;
        private bool isLocked;
        private ButtonStyle currentButtonStyle;

        public event Action<BaseEventData> OnSelectCallback;
        public event Action<BaseEventData> OnDeselectCallback;
        public event Action<BaseEventData> OnPointerEnterCallback;
        public event Action<BaseEventData> OnPointerExitCallback;

        protected override void Awake()
        {
            base.Awake();
            currentButtonStyle = buttonStyle;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            InputManagerBase.OnGamepadBtnInput += GamepadInput;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            InputManagerBase.OnGamepadBtnInput -= GamepadInput;
        }

        private void Update()
        {
            if (currentButtonStyle == ButtonStyle.Fill && isPressed)
            {
                SetTimer(timer + Time.unscaledDeltaTime * speed);
                if (timer == 1f) PerformEvent();
            }
        }

        /// <summary>
        /// Use to lock the button without disabling interaction 
        /// </summary>
        public void SetLock(bool locked)
        {
            isLocked = locked;
            if (lockedOverlay) lockedOverlay.enabled = locked;
        }

        public void OverrideButtonStyle(ButtonStyle newStyle) => currentButtonStyle = newStyle;

        public void OverrideGamepadInput(GamepadButton button) => assignedGamepadInput = button;

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (isLocked || !interactable) return;

            switch (currentButtonStyle)
            {
                case ButtonStyle.Normal:
                    base.OnPointerClick(eventData);
                    break;
                case ButtonStyle.Rapid:
                case ButtonStyle.Fill:
                    break;
            }

            if (useAudio)
                AudioManagerBase.PlayUI_S(AudioManagerBase.UISound.Confirm);
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            if (isLocked || !interactable) return;

            switch (currentButtonStyle)
            {
                case ButtonStyle.Normal:
                    base.OnPointerDown(eventData);
                    break;
                case ButtonStyle.Rapid:
                    base.OnSubmit(eventData);
                    InteractiveUIManager.RegisterButtonSubmit(effectIndex);
                    break;
                case ButtonStyle.Fill:
                    base.OnPointerDown(eventData);
                    isPressed = true;
                    break;
            }
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            switch (currentButtonStyle)
            {
                case ButtonStyle.Normal:
                    base.OnPointerUp(eventData);
                    InteractiveUIManager.RegisterButtonSubmit(effectIndex);
                    break;
                case ButtonStyle.Rapid:
                    break;
                case ButtonStyle.Fill:
                    base.OnPointerUp(eventData);
                    isPressed = false;
                    SetTimer(0f);
                    break;
            }
        }

        public override void OnSubmit(BaseEventData eventData)
        {
            if (isLocked || !interactable) return;
            switch (currentButtonStyle)
            {
                case ButtonStyle.Normal:
                    base.OnSubmit(eventData);
                    InteractiveUIManager.RegisterButtonSubmit(effectIndex);
                    if (useAudio)
                        AudioManagerBase.PlayUI_S(AudioManagerBase.UISound.Confirm);
                    break;
                case ButtonStyle.Rapid:
                    if (InputManagerBase.CurrentScheme == ControlScheme.Gamepad)
                    {
                        base.OnSubmit(eventData);
                        InteractiveUIManager.RegisterButtonSubmit(effectIndex);
                    }
                    if (useAudio)
                        AudioManagerBase.PlayUI_S(AudioManagerBase.UISound.Confirm);
                    break;
                case ButtonStyle.Fill:
                    break;
            }
        }

        public override void OnSelect(BaseEventData eventData)
        {
            if (isLocked || !interactable) return;
            if (InputManagerBase.CurrentScheme == ControlScheme.Gamepad)
            {
                base.OnSelect(eventData);
                InteractiveUIManager.RegisterButtonHighlight(effectIndex);
                OnSelectCallback?.Invoke(eventData);
                if (useAudio)
                    AudioManagerBase.PlayUI_S(AudioManagerBase.UISound.SelectHighlight);
            }
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            if (isLocked || !interactable) return;
            if (InputManagerBase.CurrentScheme == ControlScheme.Gamepad)
            {
                base.OnDeselect(eventData);
                OnDeselectCallback?.Invoke(eventData);
            }
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            if (isLocked || !interactable) return;
            base.OnPointerEnter(eventData);
            InteractiveUIManager.RegisterButtonHighlight(effectIndex);
            if (useAudio)
                AudioManagerBase.PlayUI_S(AudioManagerBase.UISound.SelectHighlight);
             OnPointerEnterCallback?.Invoke(eventData);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            if (isLocked || !interactable) return;
            base.OnPointerExit(eventData);
            OnPointerExitCallback?.Invoke(eventData);
        }

        public bool TryGetLabel(out TextMeshProUGUI label)
        {
            label = GetComponentInChildren<TextMeshProUGUI>();
            return label != null;
        }

        private void GamepadInput(GamepadButton input, bool on)
        {
            if (isLocked || !interactable) return;
            bool register;

            if (assignedGamepadInput == GamepadButton.NONE && currentSelectionState == SelectionState.Selected)
                register = input == GamepadButton.South;
            else
                register = input == assignedGamepadInput;

            if (register)
            {
                if (currentButtonStyle == ButtonStyle.Fill)
                {
                    isPressed = on;
                    SetTimer(0f);
                }
            }
        }

        private void SetTimer(float time)
        {
            timer = Mathf.Clamp01(time);
            fill.fillAmount = time;
        }

        private void PerformEvent()
        {
            isPressed = false;
            SetTimer(0f);
            onClick?.Invoke();
            InteractiveUIManager.RegisterButtonSubmit(effectIndex);
        }
    }
}