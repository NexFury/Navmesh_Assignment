using UnityEngine;

namespace com.Goosebump.Prototype
{
    public class Turret : Building
    {
        [SerializeField] private ParticleSystem destroyParticles;

        protected override void DestroyUnit()
        {
            base.DestroyUnit();
            destroyParticles.Play();
        }
    }
}