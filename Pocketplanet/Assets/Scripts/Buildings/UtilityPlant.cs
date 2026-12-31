using UnityEngine;

namespace Buildings
{
    public sealed class UtilityPlant : Building
    {
        [SerializeField] UtilityKind service;

        public UtilityKind Service => service;
        public override bool IsOperational => Ready;

        protected override void Start()
        {
            base.Start();
            Utilities.Register(this);
        }

        void OnDestroy()
        {
            if (Utilities != null)
                Utilities.Unregister(this);
        }
    }
}
