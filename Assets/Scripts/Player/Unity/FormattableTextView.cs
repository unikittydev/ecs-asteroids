using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Asteroids.Player.Unity
{
    public class FormattableTextView : UIBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField, TextArea] private string _unformattedText;

        public void SetTextFormat(params object[] args)
        {
            _text.SetText(string.Format(_unformattedText, args));
        }
    }
}