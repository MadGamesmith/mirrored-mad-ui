using SWP.MadExtensions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SWP.MadUI
{
    public class WorldCanvas : SubscribeBehaviour
    {
        public static readonly List<WorldCanvas> All = new();

        protected override void SubscribeToEvents(bool subscribe)
        {
            if (subscribe)
            {
                WorldCanvasManger.InstanceCheck();
                All.Add(this);
            }
            else
            {
                All.Remove(this);
            }
        }

        public virtual void UpdateRotation(Quaternion rotation)
        {
            transform.rotation = rotation;
        }
    }
}