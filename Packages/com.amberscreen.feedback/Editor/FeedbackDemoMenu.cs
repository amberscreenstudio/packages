using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmberScreen.Feedback.Editor
{
    public static class FeedbackDemoMenu
    {
        [MenuItem("Tools/AmberScreen/Feedback/Create Feedback Demo Scene")]
        public static void CreateDemoScene()
        {
            int sceneCount = EditorSceneManager.sceneCount;
            for (int i = 0; i < sceneCount; i++)
            {
                if (EditorSceneManager.GetSceneAt(i).isDirty)
                {
                    Debug.LogWarning("Save or discard your scene changes first, then run Create Feedback Demo Scene again.");
                    return;
                }
            }

            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var rig = new GameObject("CameraRig");
            var camera = Camera.main;
            if (camera != null)
            {
                camera.transform.SetParent(rig.transform, true);
                rig.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                camera.transform.localPosition = new Vector3(0f, 1.5f, -7f);
                camera.transform.LookAt(new Vector3(0f, 0.5f, 0f));
            }

            var mover = new GameObject("Mover");
            mover.transform.position = new Vector3(0f, 0.5f, 0f);
            mover.AddComponent<FeedbackDemoMotion>();
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Visual";
            visual.transform.SetParent(mover.transform, false);
            visual.transform.localScale = Vector3.one;
            Tint(visual);

            var canvasGo = new GameObject("Feedback Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var labelGo = CreateText("Sample Label", canvasGo.transform, "Landing", 42, TextAnchor.MiddleCenter);
            var labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.28f, 1f);
            labelRect.anchorMax = new Vector2(0.72f, 1f);
            labelRect.pivot = new Vector2(0.5f, 1f);
            labelRect.sizeDelta = new Vector2(0f, 80f);
            labelRect.anchoredPosition = new Vector2(0f, -28f);
            labelGo.AddComponent<CanvasGroup>();

            var flashGo = new GameObject("Flash", typeof(RectTransform), typeof(Image));
            flashGo.transform.SetParent(canvasGo.transform, false);
            var flashRect = flashGo.GetComponent<RectTransform>();
            flashRect.anchorMin = Vector2.zero;
            flashRect.anchorMax = Vector2.one;
            flashRect.offsetMin = Vector2.zero;
            flashRect.offsetMax = Vector2.zero;
            var flash = flashGo.GetComponent<Image>();
            flash.color = new Color(1f, 0.95f, 0.85f, 0f);
            flash.raycastTarget = false;
            flashGo.transform.SetAsFirstSibling();

            var buttons = new GameObject("Buttons", typeof(RectTransform), typeof(VerticalLayoutGroup));
            buttons.transform.SetParent(canvasGo.transform, false);
            var buttonRect = buttons.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(1f, 0f);
            buttonRect.anchorMax = new Vector2(1f, 1f);
            buttonRect.pivot = new Vector2(1f, 0.5f);
            buttonRect.sizeDelta = new Vector2(240f, 0f);
            buttonRect.anchoredPosition = new Vector2(-20f, 0f);
            var layout = buttons.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 6f;
            layout.padding = new RectOffset(0, 0, 24, 24);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            string[] names =
            {
                "Impact", "Hit-stop", "Slow motion", "Punch", "Squash", "Text pop",
                "Flash", "Tool click", "Half impact", "Reduce shake", "Reduce flashes"
            };
            for (int i = 0; i < names.Length; i++)
                CreateButton(buttons.transform, names[i]);

            var events = new GameObject("EventSystem", typeof(EventSystem));
            var inputModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputModule != null)
                events.AddComponent(inputModule);
            else
                events.AddComponent<StandaloneInputModule>();

            var host = new GameObject("Feedback Demo");
            var demo = host.AddComponent<FeedbackDemo>();
            demo.buttons = buttonRect;
            demo.impact = CreatePlayer(host.transform, "Impact",
                Shake(rig.transform),
                Rumble(0.4f, FullThenFall(), PeakEarly()));
            demo.hitStop = CreatePlayer(host.transform, "Hit-stop", new HitStopFeedback { label = "Hit-stop", duration = 0.15f });
            demo.slowMotion = CreatePlayer(host.transform, "Slow motion", new TimeScaleRampFeedback
            {
                label = "Slow motion",
                duration = 2.1f,
                targetScale = 0.3f,
                easeIn = 0.4f,
                hold = 1.2f,
                easeOut = 0.5f
            });
            demo.punch = CreatePlayer(host.transform, "Punch", new PunchFeedback
            {
                label = "Punch",
                target = visual.transform,
                duration = 0.8f,
                punchPosition = true,
                punchScale = true,
                positionStrength = new Vector3(0f, 0.45f, 0f),
                scaleStrength = new Vector3(0.28f, 0.28f, 0.28f),
                frequency = 5f,
                damping = 0.45f
            });
            demo.squash = CreatePlayer(host.transform, "Squash", new SquashStretchFeedback
            {
                label = "Squash",
                target = visual.transform,
                duration = 0.4f,
                axis = Vector3.up,
                strength = 0.55f
            });
            demo.textPop = CreatePlayer(host.transform, "Text pop", new TextPopFeedback
            {
                label = "Text pop",
                target = labelGo.GetComponent<Text>(),
                duration = 0.55f,
                punchStrength = 0.35f,
                fadeDuration = 0.28f
            });
            demo.flash = CreatePlayer(host.transform, "Flash", new ScreenFlashFeedback
            {
                label = "Flash",
                image = flash,
                duration = 0.4f,
                colour = new Color(1f, 0.92f, 0.75f, 1f),
                peakAlpha = 0.75f,
                alphaCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.12f, 1f), new Keyframe(1f, 0f))
            });
            demo.toolClick = CreatePlayer(host.transform, "Tool click",
                new PunchFeedback
                {
                    label = "Tool click",
                    target = visual.transform,
                    duration = 0.14f,
                    punchPosition = true,
                    punchScale = true,
                    positionStrength = new Vector3(0.08f, 0.04f, 0f),
                    scaleStrength = new Vector3(0.06f, 0.06f, 0.06f),
                    frequency = 9f,
                    damping = 0.55f
                },
                Rumble(0.12f, FullThenFall(), PeakEarly()));

            Selection.activeGameObject = host;
            EditorSceneManager.MarkSceneDirty(host.scene);
            Debug.Log("Feedback demo scene created (unsaved). Press Play. Buttons sit on the right. F2 opens the Feedback HUD when the dev console is installed. Keys 1-9 play the same actions, 0 toggles reduce shake, - toggles reduce flashes.");
        }

        static FeedbackPlayer CreatePlayer(Transform parent, string name, params Feedback[] entries)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var player = go.AddComponent<FeedbackPlayer>();
            player.intensity = 1f;
            player.chance = 100f;
            player.durationMultiplier = 1f;
            var so = new SerializedObject(player);
            var list = so.FindProperty("feedbacks");
            list.arraySize = entries.Length;
            for (int i = 0; i < entries.Length; i++)
                list.GetArrayElementAtIndex(i).managedReferenceValue = entries[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return player;
        }

        static CameraShakeFeedback Shake(Transform target)
        {
            return new CameraShakeFeedback
            {
                label = "Impact",
                target = target,
                duration = 0.45f,
                amplitude = 0.35f,
                frequency = 16f,
                direction = new Vector3(1f, 0.35f, 0f),
                amplitudeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.65f, 1f), new Keyframe(1f, 0f)),
                useImpulse = false
            };
        }

        static RumbleFeedback Rumble(float duration, AnimationCurve low, AnimationCurve high)
        {
            return new RumbleFeedback
            {
                label = "Rumble",
                duration = duration,
                lowCurve = low,
                highCurve = high
            };
        }

        static AnimationCurve FullThenFall()
        {
            return new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.35f, 1f), new Keyframe(1f, 0f));
        }

        static AnimationCurve PeakEarly()
        {
            return new AnimationCurve(new Keyframe(0f, 0.15f), new Keyframe(0.12f, 1f), new Keyframe(1f, 0f));
        }

        static void CreateButton(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color(0.14f, 0.15f, 0.17f, 0.94f);
            go.GetComponent<LayoutElement>().preferredHeight = 36f;
            var text = CreateText("Caption", go.transform, name, 16, TextAnchor.MiddleCenter);
            var rect = text.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static GameObject CreateText(string name, Transform parent, string value, int size, TextAnchor anchor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.text = value;
            text.font = BuiltinFont();
            text.fontSize = size;
            text.alignment = anchor;
            text.color = Color.white;
            text.raycastTarget = false;
            return go;
        }

        static Font BuiltinFont()
        {
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return font;
        }

        static void Tint(GameObject cube)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("HDRP/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            if (shader == null)
                return;
            var material = new Material(shader);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", new Color(0.86f, 0.46f, 0.22f));
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", new Color(0.86f, 0.46f, 0.22f));
            cube.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
