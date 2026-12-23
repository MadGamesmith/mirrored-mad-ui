using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SWP.MadUI
{
    public class WorldCanvasManger : MonoBehaviour
    {
        private static WorldCanvasManger instance;

        private Camera mainCamera;

        public static void InstanceCheck()
        {
            if (!instance)
                instance = new GameObject(nameof(WorldCanvasManger)).AddComponent<WorldCanvasManger>();
        }

        private void Update()
        {
            if (!mainCamera)
            {
                mainCamera = Camera.main;
                return;
            }

            for (int i = 0; i < WorldCanvas.All.Count; i++)
            {
                WorldCanvas.All[i].UpdateRotation(mainCamera.transform.rotation);
            }
        }
    }
}