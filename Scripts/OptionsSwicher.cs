using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SWP.MadExtensions;
using System;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SWP.MadUI
{
    public class OptionsSwicher : Selectable
    {
        [SerializeField] TextMeshProUGUI label;
        [SerializeField] MadButton leftBtn;
        [SerializeField] MadButton rightBtn;
        [SerializeField] int effectIndex;

        private string[] options;
        private int currentIndex;
        private Action<int> callback;

        private int gamepadNavigate;
        private float gamepadInputCooldown;
        private const float GamepadInputCooldownTime = 0.2f;
        private RangeInteger clampValues;

        protected override void Start()
        {
            base.Start();
            leftBtn.onClick.AddListener(() => Navigate(-1));
            rightBtn.onClick.AddListener(() => Navigate(1));
            SchemeSwitch(InputManagerBase.CurrentScheme);
        }

        private void Update()
        {
            if (gamepadNavigate == 0)
                gamepadInputCooldown = 0f;
            else
            {
                gamepadInputCooldown -= Time.unscaledDeltaTime;
                if (gamepadInputCooldown < 0f)
                {
                    Navigate(gamepadNavigate);
                    gamepadInputCooldown = GamepadInputCooldownTime;
                }
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            InputManagerBase.OnSchemeSet += SchemeSwitch;
            InputManagerBase.OnGamepadUINavigateInput += GamepadNavigate;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            InputManagerBase.OnSchemeSet -= SchemeSwitch;
            InputManagerBase.OnGamepadUINavigateInput -= GamepadNavigate;
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            InteractiveUIManager.RegisterButtonHighlight(effectIndex);
        }

        private void SchemeSwitch(ControlScheme scheme)
        {
            interactable = scheme == ControlScheme.Gamepad;
        }

        private void GamepadNavigate(Vector2 navigate)
        {
            if (currentSelectionState != SelectionState.Selected)
                return;

            if (navigate.x > 0.2f) gamepadNavigate = 1;
            else if (navigate.x < -0.2f) gamepadNavigate = -1;
            else gamepadNavigate = 0;
        }

        public void Initialize(int index, Action<int> callback, string[] options, int rangeFrom = default, int rangeTo = default)
        {
            this.options = options;
            this.callback = callback;
            if (options != null && options.ContainsIndex(index))
            {
                currentIndex = index;
            }
            else
            {
                currentIndex = 0;
                Debug.LogWarning("Switcher initialization error");
            }
            SetButtons();
            SetLabel();

            if (rangeFrom == default && rangeTo == default)
                clampValues = new RangeInteger(0, options.Length - 1);
            else
                clampValues = new RangeInteger(rangeFrom, rangeTo);
        }

        public void SetCurrentIndex(int index)
        {
            currentIndex = index;
            SetButtons();
            SetLabel();
        }

        private void Navigate(int dir)
        {
            if (options == null || options.Length == 0)
            {
                Debug.LogWarning("Switcher has to initialized before navigating");
                return;
            }
            var newIndex = Mathf.Clamp(currentIndex + dir, clampValues.From, clampValues.To);
            if (newIndex != currentIndex)
            {
                currentIndex = newIndex;
                callback?.Invoke(currentIndex);
                SetButtons();
                SetLabel();
                InteractiveUIManager.RegisterButtonSubmit(effectIndex);
            }
        }

        private void SetButtons()
        {
            leftBtn.interactable = currentIndex != 0;
            rightBtn.interactable = currentIndex != options.Length - 1;
        }

        private void SetLabel()
        {
            label.text = options[currentIndex];
        }
    }
}
