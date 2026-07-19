using UnityEngine;

namespace com.Goosebump.Prototype
{
    public class Building : Unit
    {
        [SerializeField] private GameObject mesh;

        protected override void DestroyUnit()
        {
            base.DestroyUnit();
            if(mesh.activeSelf)
                mesh.SetActive(false);
        }
    }
}