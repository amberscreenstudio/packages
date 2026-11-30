using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AmberScreen.Dev.Demo
{
    /// <summary>
    /// Shows the 0.5.0 additions: open blocking, a multi-line readout, a remembered choice,
    /// and per-session open key / sort order. Needs the AMBERSCREEN_DEVCONSOLE define.
    /// </summary>
    public sealed class DevConsoleParityDemo : MonoBehaviour
    {
        static readonly string[] k_Colours = { "Red", "Green", "Blue", "Yellow" };
        static readonly Key[] k_Keys = { Key.F1, Key.F3, Key.Backquote };

        const float k_BoxW = 380f;
        const float k_BoxH = 110f; // controls only: tickbox + two buttons
        const float k_Gap = 12f;

        /// <summary>
        /// Demo box rect in IMGUI screen pixels (top-left origin): top-left corner of the screen, or just
        /// right of the Debug HUD rail when that rail is showing (just below it in portrait).
        /// <paramref name="hudRail"/> is <see cref="DevHud.RailScreenRect"/> (bottom-left origin).
        /// </summary>
        public static Rect ComputeBoxRect(Rect hudRail, float screenWidth, float screenHeight)
        {
            float x = k_Gap;
            float y = k_Gap;
            if (hudRail.width > 1f && hudRail.height > 1f)
            {
                if (screenHeight > screenWidth)
                    y = (screenHeight - hudRail.yMin) + k_Gap; // HUD is a top strip
                else
                    x = hudRail.xMax + k_Gap;                   // HUD is a left rail
            }
            return new Rect(x, y, k_BoxW, k_BoxH);
        }

        /// <summary>The demo's readouts, shown as Debug HUD lines (F2 shows and hides them).</summary>
        public static void RegisterHudLines()
        {
            DevHud.SetLine("Demo", "Open key", () => DevConsole.OpenKey.ToString(), 0);
            DevHud.SetLine("Demo", "Sort order", () => DevConsole.SortingOrder.ToString(), 1);
            DevHud.SetLine("Demo", "Console open", () => DevConsole.IsOpen ? "yes" : "no", 2);
            DevHud.SetLine("Demo", "Paused (opening blocked)", () => DevConsole.IsOpenBlocked ? "yes" : "no", 3);
            DevHud.SetLine("Demo", "Picked colour",
                () => k_Colours[Mathf.Max(0, DevConsole.GetChoice("Demo", "Colour"))], 4);
        }

        public static void UnregisterHudLines() => DevHud.ClearSection("Demo");

        bool m_Paused;
        Rect m_LastHudRail; // last rect seen with the HUD on, so the box does not jump on F2
        int m_KeyIndex;
        bool m_HighSort;
        readonly StringBuilder m_Sb = new StringBuilder();

        void OnEnable()
        {
            DevConsole.OpenBlocked = () => m_Paused;
            DevConsole.RegisterMultilineReadout("Demo", "Scene objects", ListObjects, 1f, 8);
            DevConsole.RegisterChoice("Demo", "Colour", () => k_Colours,
                i => DevConsole.Note("Picked " + k_Colours[i]));
            DevConsole.Register("Demo", "Use picked colour", () =>
                DevConsole.Note("Using " + k_Colours[Mathf.Max(0, DevConsole.GetChoice("Demo", "Colour"))]));
            // Give F2 something to show/hide even when no other game HUD lines are registered.
            RegisterHudLines();
            DevConsole.LeftReservePixels = ComputeBoxRect(DevHud.RailScreenRect, Screen.width, Screen.height).xMax;
        }

        void OnDisable()
        {
            DevConsole.OpenBlocked = null;
            DevConsole.ClearSection("Demo");
            UnregisterHudLines();
            DevConsole.LeftReservePixels = 0f;
            DevConsole.ClearOverrides();
        }

        string ListObjects()
        {
            m_Sb.Clear();
            var roots = gameObject.scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (i > 0) m_Sb.Append('\n');
                m_Sb.Append(roots[i].name).Append(" (").Append(roots[i].transform.childCount).Append(" children)");
            }
            m_Sb.Append("\nTime ").Append(Time.realtimeSinceStartup.ToString("0.0")).Append(" s");
            return m_Sb.ToString();
        }

        void OnGUI()
        {
            // Always place the box where it sits with the HUD on (F2 must not move it).
            Rect hud = DevHud.RailScreenRect;
            if (hud.width > 1f && hud.height > 1f)
                m_LastHudRail = hud;
            Rect box = ComputeBoxRect(m_LastHudRail, Screen.width, Screen.height);
            // Tell the console about the box so its rail and section window stay to the right of it
            // (only re-lays out the console when the value changes).
            if (Event.current.type == EventType.Layout)
                DevConsole.LeftReservePixels = box.xMax;
            GUILayout.BeginArea(box, GUI.skin.box);
            bool paused = GUILayout.Toggle(m_Paused, " Pretend the game is paused (console must not open)");
            if (paused != m_Paused)
            {
                m_Paused = paused;
                Time.timeScale = paused ? 0f : 1f;
            }

            if (GUILayout.Button("Change open key"))
            {
                m_KeyIndex = (m_KeyIndex + 1) % k_Keys.Length;
                DevConsole.SetOpenKey(k_Keys[m_KeyIndex]);
            }

            if (GUILayout.Button(m_HighSort ? "Sort order back to settings" : "Sort order 1050"))
            {
                m_HighSort = !m_HighSort;
                if (m_HighSort) DevConsole.SetSortingOrder(1050);
                else DevConsole.ClearOverrides();
                m_KeyIndex = m_HighSort ? m_KeyIndex : 0;
            }

            GUILayout.EndArea();
        }

        void OnDestroy()
        {
            Time.timeScale = 1f;
        }
    }
}
