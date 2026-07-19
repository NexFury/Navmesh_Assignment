using UnityEngine;

namespace com.Goosebump.Prototype
{
    public class Billboard : MonoBehaviour
    {
        private Camera cam;

        private void Start()
        {
            if(cam == null)
                cam = Camera.main;
        }

        void LateUpdate()
        {
            transform.forward = cam.transform.forward;
        }
    }
}