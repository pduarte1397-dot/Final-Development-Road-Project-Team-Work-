using UnityEngine;
using UnityEngine.EventSystems;

namespace LeosDreamHome
{
    public class DreamHomeAutoBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoLaunch()
        {
            // Prevent duplicate initialization if user already placed a bootstrapper in scene
            if (FindObjectOfType<DreamHomeGameManager>() != null) return;

            GameObject root = new GameObject("LeosDreamHome_System");
            DontDestroyOnLoad(root);

            // 1. Core Economy & Save Manager
            root.AddComponent<DreamHomeGameManager>();

            // 2. Ensure Camera is configured for 2D
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.backgroundColor = new Color(0.55f, 0.82f, 0.96f);
            cam.transform.position = new Vector3(0f, -0.55f, -10f);

            // 3. Ensure EventSystem exists for UI & Drag-and-Drop
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }

            // 4. Build 2D House Cross-Section & Leo Character
            GameObject houseGo = new GameObject("HouseWorld");
            HouseWorldBuilder worldBuilder = houseGo.AddComponent<HouseWorldBuilder>();

            // 5. Build Complete UI (HUD, Furniture Catalog, Block Blast + Emoji Solitaire Minigame)
            GameObject uiGo = new GameObject("DreamHomeCanvas");
            DreamHomeUIController uiCtrl = uiGo.AddComponent<DreamHomeUIController>();
            uiCtrl.Initialize(worldBuilder);
        }
    }
}
