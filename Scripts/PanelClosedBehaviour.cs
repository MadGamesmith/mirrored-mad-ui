using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SWP.MadUI
{
    internal class PanelClosedBehaviour : StateMachineBehaviour
    {
        internal static event Action<Animator> OnPanelClosed;
        
        override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            OnPanelClosed?.Invoke(animator);
        }
    }
}
