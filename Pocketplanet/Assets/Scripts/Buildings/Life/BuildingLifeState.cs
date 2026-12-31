using UnityEngine;

namespace Buildings
{
    // Sits on the Finished state of the shared building controller, so every standing building gets its ambient motion.
    public sealed class BuildingLifeState : StateMachineBehaviour
    {
        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (animator.TryGetComponent<Building>(out var building))
                BuildingLife.Begin(building);
        }
    }
}
