using System;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Presentation.Common;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Input
{
    /// <summary>
    /// Bridges virtual joystick, action button, and keyboard controls into <see cref="IGameInput"/>.
    /// </summary>
    public sealed class UnityGameInputAdapter : MonoBehaviour, IGameInput
    {
        [SerializeField]
        private JoystickController _joystick = null;

        [SerializeField]
        private ActionButtonController _actionButton = null;

        [SerializeField]
        private float _directionDeadzone = 0.35f;

        [SerializeField]
        private bool _enableKeyboard = true;

        private bool _isEnabled = true;

        public event Action<GridDirection> MoveRequested;
        public event Action DigRequested;

        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled == value)
                {
                    return;
                }

                _isEnabled = value;
                if (!_isEnabled && _joystick != null)
                {
                    _joystick.ResetInput();
                }
            }
        }

        private void Awake()
        {
            Bind(_joystick, _actionButton);
        }

        private void OnDestroy()
        {
            Unbind();
        }

        public void Bind(JoystickController joystick, ActionButtonController actionButton)
        {
            Unbind();

            _joystick = joystick;
            _actionButton = actionButton;

            if (_joystick != null)
            {
                _joystick.DirectionHeld += HandleJoystickHeld;
            }

            if (_actionButton != null)
            {
                _actionButton.OnInteract += HandleActionButtonClicked;
            }
        }

        private void Update()
        {
            if (!_isEnabled || !_enableKeyboard)
            {
                return;
            }

            if (TryGetKeyboardDirection(out GridDirection direction))
            {
                MoveRequested?.Invoke(direction);
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Space) ||
                UnityEngine.Input.GetKeyDown(KeyCode.E) ||
                UnityEngine.Input.GetKeyDown(KeyCode.Return))
            {
                DigRequested?.Invoke();
            }
        }

        private void HandleJoystickHeld(Vector2 rawDirection)
        {
            if (!_isEnabled)
            {
                return;
            }

            if (GridCoordConverter.TryGetDirection(rawDirection, out GridDirection direction, _directionDeadzone))
            {
                MoveRequested?.Invoke(direction);
            }
        }

        private void HandleActionButtonClicked()
        {
            if (!_isEnabled)
            {
                return;
            }

            DigRequested?.Invoke();
        }

        private void Unbind()
        {
            if (_joystick != null)
            {
                _joystick.DirectionHeld -= HandleJoystickHeld;
            }

            if (_actionButton != null)
            {
                _actionButton.OnInteract -= HandleActionButtonClicked;
            }
        }

        private static bool TryGetKeyboardDirection(out GridDirection direction)
        {
            if (UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.UpArrow))
            {
                direction = GridDirection.Up;
                return true;
            }

            if (UnityEngine.Input.GetKey(KeyCode.S) || UnityEngine.Input.GetKey(KeyCode.DownArrow))
            {
                direction = GridDirection.Down;
                return true;
            }

            if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow))
            {
                direction = GridDirection.Left;
                return true;
            }

            if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow))
            {
                direction = GridDirection.Right;
                return true;
            }

            direction = GridDirection.Down;
            return false;
        }
    }
}

