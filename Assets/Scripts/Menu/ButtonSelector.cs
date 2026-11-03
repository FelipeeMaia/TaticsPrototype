using System.Collections;
using UnityEngine;

namespace Tactics.Menu
{
    public class ButtonSelector : MonoBehaviour
    {
        [SerializeField] float _slidingTime;
        [SerializeField] MenuButton[] _buttons;

        Coroutine _moving;

        // Start is called before the first frame update
        void Start()
        {
            foreach(var button in _buttons)
            {
                button.OnButtonSelected += MoveTo;
            }
        }

        public void MoveTo(Vector3 newPosition)
        {
            if (_moving != null)
                StopCoroutine(_moving);

            _moving = StartCoroutine(_MoveTo(newPosition));
        }

        private IEnumerator _MoveTo(Vector3 targetPosition)
        {
            float time = 0;
            Vector3 startPosition = transform.position;

            while(time < 1)
            {
                yield return new WaitForFixedUpdate();
                time += Time.fixedDeltaTime / _slidingTime;

                var position = Vector3.Slerp(startPosition, targetPosition, time);
                transform.position = position;
            }

            _moving = null;
        }
    }
}