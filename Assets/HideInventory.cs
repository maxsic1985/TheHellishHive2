using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using UnityStandardAssets.Utility;

namespace Services
{
    public sealed class HideInventory : MonoBehaviour
    {
        private float _positionX;
        private bool _hide;
        private FirstPersonController _fps;
        private void Start()
        {
            _positionX = transform.position.x;
            transform.position = new Vector3(-9999, transform.position.y, transform.position.z);
            _hide = true;
            _fps = FindFirstObjectByType<FirstPersonController>();
        }


        public void ShowInventory()
        {
            if (!_hide)
            {
                transform.position = new Vector3(-9999, transform.position.y, transform.position.z);
                _hide = true;
               
                if(_fps!=null)  ControlsService.UnLockControls(_fps);
            }
            else
            {
                transform.position = new Vector3(_positionX, transform.position.y, transform.position.z);
                _hide = false;
              
                if(_fps!=null)  ControlsService.LockControls(_fps);
            }

          
        }
    }
}