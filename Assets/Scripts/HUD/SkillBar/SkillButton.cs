using System;
using Tactics.Commands;
using UnityEngine;
using UnityEngine.UI;

namespace Tactics.SkillBar
{
    public class SkillButton : MonoBehaviour
    {
        [SerializeField] Button _button;
        [SerializeField] Image _icon;

        public Action<Command> OnButtonClick;
        private Command _myCommand;

        public void SetupButton(Command newCommand)
        {
            _myCommand = newCommand;
            _button.interactable = true;
            _icon.sprite = newCommand.icon;
            _icon.color = _button.colors.normalColor;

            gameObject.SetActive(true);
        }

        public void EnableDisable(bool status)
        {
            _button.interactable = status;
            var iconColor = status ? _button.colors.normalColor : _button.colors.disabledColor;
            _icon.color = iconColor;
        }

        public void SendCommand()
        {
            OnButtonClick?.Invoke(_myCommand);
        }

        private void Start()
        {
            _button.onClick.AddListener(SendCommand);
        }
    }
}