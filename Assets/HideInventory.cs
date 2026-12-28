using UnityEngine;

namespace Services
{
    public class HideInventory : MonoBehaviour
    {
        private float _positionX;
        private bool _hide;
        private void Start()
        {
            _positionX = transform.position.x;
            transform.position = new Vector3(-9999, transform.position.y, transform.position.z);
            _hide = true;
            
        }


        public void ShowInventory()
        {
            if (!_hide)
            {
                transform.position = new Vector3(-9999, transform.position.y, transform.position.z);
                _hide = true;
            }
            else
            {
                transform.position = new Vector3(_positionX, transform.position.y, transform.position.z);
                _hide = false;
            }

          
        }
    }
}