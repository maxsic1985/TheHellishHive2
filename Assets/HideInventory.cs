using UnityEngine;

namespace Services
{
    public class HideInventory : MonoBehaviour
    {
        private bool firstCicle = false;

        void Update()
        {
            if (firstCicle == false)
            {
                if (SaveHalper.Instance.Savining == 1)
                {
                  //  SaveHalper.Instance.Load();
                }

                gameObject.SetActive(false);
                firstCicle = true;
            }
        }
    }
}