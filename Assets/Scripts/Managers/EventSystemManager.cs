using UnityEngine;
using UnityEngine.EventSystems;
using Utilities;


namespace Managers
{
    public class EventSystemManager : Singleton<EventSystemManager>
    {

        private EventSystem _eventSystem;
        private int _disableCount = 0;
        public void Start()
        {
            _eventSystem = GetComponent<EventSystem>();
        }

        public void TurnOff()
        {
            _disableCount++;
            if (_disableCount == 1)
            {
                _eventSystem.enabled = false;
            }
        }

        public void TurnOn()
        {
            if (_disableCount > 0)
            {
                _disableCount--;

                if (_disableCount == 0)
                {
                    _eventSystem.enabled = true;
                }
            }
        }
    }
}