#if AMBERSCREEN_DEVCONSOLE
using AmberScreen.Dev.Demo;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace AmberScreen.Dev.Tests
{
    public class DevHudLayoutTests
    {
        DevConsoleSettings m_Settings;

        [SetUp]
        public void SetUp()
        {
            DevConsole.ResetForTests();
            m_Settings = ScriptableObject.CreateInstance<DevConsoleSettings>();
            m_Settings.ApplyCompactDefaults();
            m_Settings.layout = DevConsoleLayout.Rail;
            m_Settings.rememberState = false;
            m_Settings.hudShowOnStart = true;
            DevConsoleHost.ReloadCachedSettings(m_Settings);
        }

        [TearDown]
        public void TearDown()
        {
            if (DevConsole.IsOpen)
                DevConsole.Close();
            if (DevConsoleHost.Instance != null)
                UnityEngine.Object.DestroyImmediate(DevConsoleHost.Instance.gameObject);
            if (m_Settings != null)
                UnityEngine.Object.DestroyImmediate(m_Settings);
            m_Settings = null;
            DevConsole.ResetForTests();
        }

        [TestCase(1920, 1080)]
        [TestCase(1280, 800)]
        [TestCase(1080, 1920)]
        public void OpenSection_DoesNotOverlapHudRail(int width, int height)
        {
            DevConsoleView.SetLayoutScreenOverride(width, height, 160f);
            DevHud.SetLine("Hud", "X", () => "1");
            DevConsole.Register("Sec", "One", () => { });
            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);
            DevConsole.Open();
            DevConsole.OpenSection("Sec");

            var hudRail = FindNamedRect("DevHudRail");
            var consoleRail = FindNamedRect("Rail");
            var window = FindNamedRect("SectionWindow");
            Assert.IsNotNull(hudRail);
            Assert.IsNotNull(consoleRail);
            Assert.IsNotNull(window);
            ForceLayout(window);
            ForceLayout(hudRail);
            ForceLayout(consoleRail);

            bool portrait = height > width;
            if (portrait)
            {
                Assert.IsFalse(RectsOverlapVertically(window, hudRail, 1f),
                    "SectionWindow overlaps DevHudRail vertically");
                Assert.IsFalse(RectsOverlapVertically(consoleRail, hudRail, 1f),
                    "console Rail overlaps DevHudRail vertically");

                Assert.GreaterOrEqual(RectMinY(hudRail), RectMaxY(window) - 1f,
                    "HUD should sit above the section window");
                Assert.GreaterOrEqual(RectMinY(hudRail), RectMaxY(consoleRail) - 1f,
                    "HUD should sit above the console rail");

                var canvas = FindNamedRect("DevConsoleCanvas");
                Assert.IsNotNull(canvas);
                Assert.That(RectMinX(consoleRail), Is.EqualTo(RectMinX(canvas)).Within(2f),
                    "portrait console rail left edge should match canvas left");
                Assert.That(RectMaxX(consoleRail),
                    Is.EqualTo(RectMaxX(canvas) - m_Settings.railEdgeMargin).Within(2f),
                    "portrait console rail right edge should sit inset by railEdgeMargin");
            }
            else
            {
                Assert.IsFalse(RectsOverlapHorizontally(window, hudRail, 1f),
                    "SectionWindow overlaps DevHudRail");
                Assert.IsFalse(RectsOverlapHorizontally(consoleRail, hudRail, 1f),
                    "console Rail overlaps DevHudRail");

                Assert.LessOrEqual(RectMaxX(hudRail), RectMinX(window) + 1f,
                    "HUD should sit left of the section window");
                Assert.LessOrEqual(RectMaxX(window), RectMinX(consoleRail) + 1f,
                    "section window should sit left of the console rail");

                float railW = RectMaxX(consoleRail) - RectMinX(consoleRail);
                Assert.GreaterOrEqual(
                    railW,
                    m_Settings.railMinWidth - m_Settings.railEdgeMargin - 1f,
                    "landscape console rail collapsed to a sliver");
            }
        }

        [TestCase(1920, 1080)]
        [TestCase(1280, 800)]
        public void OverlayRule_GameRectIsFullScreen(int width, int height)
        {
            DevConsoleView.SetLayoutScreenOverride(width, height, 160f);
            DevHud.SetLine("Hud", "X", () => "1");
            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);

            var game = DevHud.GameRect;
            Assert.That(game.x, Is.EqualTo(0f).Within(1f));
            Assert.That(game.y, Is.EqualTo(0f).Within(1f));
            Assert.That(game.width, Is.EqualTo(width).Within(1f));
            Assert.That(game.height, Is.EqualTo(height).Within(1f));

            var hud = DevHud.RailScreenRect;
            Assert.Greater(hud.width, 1f);
            Assert.LessOrEqual(hud.xMin, game.xMax + 1f);
            Assert.GreaterOrEqual(hud.xMax, game.xMin - 1f);
        }

        [Test]
        public void WideRule_GameRectCentred_HudInMarginWhenFits()
        {
            DevConsoleView.SetLayoutScreenOverride(2560, 1080, 160f);
            DevHud.SetLine("Hud", "X", () => "1");
            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);

            var game = DevHud.GameRect;
            Assert.That(game.width, Is.EqualTo(1920f).Within(1f));
            Assert.That(game.height, Is.EqualTo(1080f).Within(1f));
            Assert.That(game.x, Is.EqualTo(320f).Within(1f));

            float scale = DevHudLayout.SharedUiScaleFactor(m_Settings);
            float hudW = DevHudLayout.HudWidthCanvasUnits(m_Settings, scale) * scale;
            var hud = DevHud.RailScreenRect;
            Assert.LessOrEqual(hud.xMax, game.xMin + 1f);
            Assert.LessOrEqual(hudW, 320f + 1f);
        }

        [Test]
        public void WideRule_NarrowMargin_HudOverlapsGameRect()
        {
            DevConsoleView.SetLayoutScreenOverride(2200, 1080, 160f);
            DevHud.SetLine("Hud", "X", () => "1");
            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);

            var game = DevHud.GameRect;
            Assert.That(game.width, Is.EqualTo(1920f).Within(1f));
            Assert.That(game.x, Is.EqualTo((2200f - 1920f) * 0.5f).Within(1f));

            var hud = DevHud.RailScreenRect;
            Assert.Greater(hud.xMax, game.xMin + 1f, "HUD should overlap GameRect when margin is tight");
        }

        // 0.5.2: compare everything in real screen pixels (each rect mapped through its own root
        // canvas), so the HUD canvas and the console canvas cannot be compared in different spaces.
        [TestCase(1920, 1080)]
        [TestCase(1280, 720)]
        public void OpenSection_ConsoleNeverCoversHudRail_ScreenPixels(int width, int height)
        {
            DevConsoleView.SetLayoutScreenOverride(width, height, 160f);
            DevHud.SetLine("Hud", "X", () => "1");
            DevConsole.Register("Sec", "One", () => { });
            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);
            DevConsole.Open();
            DevConsole.OpenSection("Sec");
            AssertConsoleClearOfHud("open");

            // F2 off and on again while the console is open must re-lay out the console too.
            DevHud.Visible = false;
            DevConsoleHost.NotifyHudVisibilityChanged();
            DevHud.Visible = true;
            DevConsoleHost.NotifyHudVisibilityChanged();
            DevConsoleHost.HudView?.Tick(1f);
            AssertConsoleClearOfHud("after F2 off/on");
        }

        void AssertConsoleClearOfHud(string when)
        {
            var hudRail = FindNamedRect("DevHudRail");
            var consoleRail = FindNamedRect("Rail");
            var window = FindNamedRect("SectionWindow");
            Assert.IsNotNull(hudRail);
            Assert.IsNotNull(consoleRail);
            Assert.IsNotNull(window);
            Assert.IsTrue(hudRail.gameObject.activeInHierarchy, "HUD rail should be showing (" + when + ")");
            Assert.IsTrue(window.gameObject.activeInHierarchy, "section window should be showing (" + when + ")");
            ForceLayout(hudRail);
            ForceLayout(consoleRail);
            ForceLayout(window);

            Rect hud = ScreenPixelRect(hudRail);
            Rect api = DevHud.RailScreenRect;
            Assert.That(api.xMax, Is.EqualTo(hud.xMax).Within(1f),
                "DevHud.RailScreenRect disagrees with the drawn HUD rail (" + when + ")");
            Assert.IsFalse(Overlap(ScreenPixelRect(consoleRail), hud),
                "console rail covers the HUD rail (" + when + "): " + ScreenPixelRect(consoleRail) + " vs " + hud);
            Assert.IsFalse(Overlap(ScreenPixelRect(window), hud),
                "section window covers the HUD rail (" + when + "): " + ScreenPixelRect(window) + " vs " + hud);
            Assert.GreaterOrEqual(ScreenPixelRect(window).xMin, hud.xMax,
                "section window must start right of the HUD rail (" + when + ")");
        }

        // The Parity Demo's IMGUI box (with and without the HUD showing) must not be covered by the
        // console rail, the section window or the HUD rail.
        [TestCase(1920, 1080, true)]
        [TestCase(1280, 720, true)]
        [TestCase(1920, 1080, false)]
        [TestCase(1280, 720, false)]
        public void ParityDemoBox_NeverCoveredByConsoleOrHud(int width, int height, bool hudLines)
        {
            DevConsoleView.SetLayoutScreenOverride(width, height, 160f);
            if (hudLines)
                DevHud.SetLine("Hud", "X", () => "1");
            DevConsole.Register("Demo", "One", () => { });
            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);

            // Same calls the demo makes (box is placed before the console opens, so it never jumps).
            Rect gui = DevConsoleParityDemo.ComputeBoxRect(DevHud.RailScreenRect, width, height);
            DevConsole.LeftReservePixels = gui.xMax;
            // IMGUI is top-left origin; flip to bottom-left screen pixels.
            Rect box = new Rect(gui.x, height - gui.yMax, gui.width, gui.height);
            Assert.GreaterOrEqual(box.yMin, 0f);
            Assert.LessOrEqual(box.xMax, width);

            DevConsole.Open();
            DevConsole.OpenSection("Demo");
            var consoleRail = FindNamedRect("Rail");
            var window = FindNamedRect("SectionWindow");
            ForceLayout(consoleRail);
            ForceLayout(window);
            Rect railPx = ScreenPixelRect(consoleRail);
            Rect winPx = ScreenPixelRect(window);
            Assert.IsFalse(Overlap(box, railPx), "console rail covers the demo box: " + railPx + " vs " + box);
            Assert.IsFalse(Overlap(box, winPx), "section window covers the demo box: " + winPx + " vs " + box);
            Assert.Greater(winPx.width, 100f, "section window squeezed to nothing");

            var hudRail = FindNamedRect("DevHudRail");
            if (hudLines)
            {
                Assert.IsNotNull(hudRail);
                ForceLayout(hudRail);
                Rect hudPx = ScreenPixelRect(hudRail);
                Assert.IsFalse(Overlap(box, hudPx), "demo box covers the HUD rail: " + box + " vs " + hudPx);
                Assert.IsFalse(Overlap(railPx, hudPx), "console rail covers the HUD rail");
                Assert.IsFalse(Overlap(winPx, hudPx), "section window covers the HUD rail");
            }
            else
            {
                Assert.IsTrue(hudRail == null || !hudRail.gameObject.activeInHierarchy,
                    "no HUD lines: the HUD rail should not show");
            }

            DevConsole.Close();
            DevConsole.LeftReservePixels = 0f;
        }

        [Test]
        public void ParityDemo_RegistersHudLine_F2ShowsAndHidesRail()
        {
            DevConsoleView.SetLayoutScreenOverride(1920, 1080, 160f);
            DevConsoleParityDemo.RegisterHudLines();
            try
            {
                Assert.IsTrue(DevHudRegistry.HasHudContent(), "parity demo must register a HUD line");
                DevConsoleHost.EnsureExists();
                DevHud.Visible = true;
                DevConsoleHost.HudView?.Tick(1f);
                var rail = FindNamedRect("DevHudRail");
                Assert.IsNotNull(rail);
                Assert.IsTrue(rail.gameObject.activeInHierarchy, "HUD rail should show with F2 on");

                DevHud.Toggle(); // what F2 calls
                DevConsoleHost.HudView?.Tick(1f);
                Assert.IsFalse(DevHud.Visible);
                Assert.IsFalse(rail.gameObject.activeInHierarchy, "HUD rail should hide after F2");
            }
            finally
            {
                DevConsoleParityDemo.UnregisterHudLines();
            }
        }

        [Test]
        public void HudHidden_SectionWindowRegainsWidth()
        {
            DevConsoleView.SetLayoutScreenOverride(1920, 1080, 160f);
            DevHud.SetLine("Hud", "X", () => "1");
            DevConsole.Register("Sec", "One", () => { });
            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);
            DevConsole.Open();
            DevConsole.OpenSection("Sec");
            var window = FindNamedRect("SectionWindow");
            ForceLayout(window);
            float withHud = window.rect.width;

            DevHud.Visible = false;
            DevConsoleHost.NotifyHudVisibilityChanged();
            ForceLayout(window);
            float withoutHud = window.rect.width;

            Assert.Greater(withoutHud, withHud + 10f);
        }

        [Test]
        public void SortingOrder_HudBelowConsole()
        {
            DevConsoleView.SetLayoutScreenOverride(1920, 1080, 160f);
            DevHud.SetLine("Hud", "X", () => "1");
            DevConsoleHost.EnsureExists();
            DevConsole.Open();

            var hudCanvas = GameObject.Find("DevHudCanvas")?.GetComponent<Canvas>();
            var consoleCanvas = GameObject.Find("DevConsoleCanvas")?.GetComponent<Canvas>();
            Assert.IsNotNull(hudCanvas);
            Assert.IsNotNull(consoleCanvas);
            Assert.Less(hudCanvas.sortingOrder, consoleCanvas.sortingOrder);
        }

        [Test]
        public void Portrait_WindowHeightLeavesHudTopReserve()
        {
            DevConsoleView.SetLayoutScreenOverride(1080, 1920, 160f);
            DevHud.SetLine("Hud", "X", () => "1");
            DevConsole.Register("Port", "One", () => { });
            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);
            DevConsole.Open();
            DevConsole.OpenSection("Port");

            var canvas = FindNamedRect("DevConsoleCanvas");
            var window = FindNamedRect("SectionWindow");
            ForceLayout(window);
            float scale = Mathf.Max(canvas.GetComponent<Canvas>().scaleFactor, 0.01f);
            float reserve = DevHudLayout.HudTopReserveCanvasUnits(m_Settings, scale);
            Assert.That(window.rect.height,
                Is.EqualTo(canvas.rect.height - reserve).Within(2f));
        }

        [Test]
        public void Collapse_ShowsVisibleRailStrip()
        {
            DevConsoleView.SetLayoutScreenOverride(1920, 1080, 160f);
            DevConsole.Register("Sec", "One", () => { });
            DevConsoleHost.EnsureExists();
            DevConsole.Open();
            DevConsoleHost.View?.SetCollapsed(true);

            var strip = FindNamedRect("RailStrip");
            var canvas = FindNamedRect("DevConsoleCanvas");
            Assert.IsNotNull(strip);
            Assert.IsNotNull(canvas);
            Assert.IsTrue(strip.gameObject.activeInHierarchy, "RailStrip should be active when collapsed");
            ForceLayout(strip);

            Assert.Greater(strip.rect.width, 0f);
            Assert.Greater(strip.rect.height, 0f);
            Assert.GreaterOrEqual(RectMinX(strip), RectMinX(canvas) - 1f);
            Assert.LessOrEqual(RectMaxX(strip), RectMaxX(canvas) + 1f);
            Assert.GreaterOrEqual(RectMinY(strip), RectMinY(canvas) - 1f);
            Assert.LessOrEqual(RectMaxY(strip), RectMaxY(canvas) + 1f);
        }

        [Test]
        public void OverflowingRail_ContentTallerThanViewport_RowsKeepMinHeight()
        {
            DevConsoleView.SetLayoutScreenOverride(1280, 400, 160f);
            for (int i = 0; i < 30; i++)
                DevHud.SetLine("Overflow", "Row " + i, () => "v" + i);

            DevConsoleHost.EnsureExists();
            DevHud.Visible = true;
            DevConsoleHost.HudView?.Tick(1f);

            var rail = FindNamedRect("DevHudRail");
            Assert.IsNotNull(rail, "DevHudRail");
            var viewport = rail.Find("HudViewport") as RectTransform;
            var content = viewport != null ? viewport.Find("HudContent") as RectTransform : null;
            Assert.IsNotNull(viewport, "HudViewport");
            Assert.IsNotNull(content, "HudContent");

            ForceLayout(content);
            ForceLayout(viewport);
            ForceLayout(rail);

            Assert.Greater(content.rect.height, viewport.rect.height + 1f,
                "content should be taller than the viewport so the rail can scroll");

            Assert.GreaterOrEqual(RectMinX(viewport), RectMinX(rail) - 1f);
            Assert.LessOrEqual(RectMaxX(viewport), RectMaxX(rail) + 1f);
            Assert.GreaterOrEqual(RectMinY(viewport), RectMinY(rail) - 1f);
            Assert.LessOrEqual(RectMaxY(viewport), RectMaxY(rail) + 1f);
            Assert.LessOrEqual(viewport.rect.height, rail.rect.height + 1f);

            int rows = 0;
            foreach (var tr in content.GetComponentsInChildren<RectTransform>(true))
            {
                if (tr.name != "HudRow")
                    continue;
                rows++;
                float minH = 0f;
                foreach (var le in tr.GetComponentsInChildren<LayoutElement>(true))
                    minH = Mathf.Max(minH, le.minHeight);
                Assert.GreaterOrEqual(tr.rect.height, minH - 1f,
                    "HUD row squashed below min height");
            }
            Assert.Greater(rows, 10, "expected many HUD rows in the overflow fixture");

            var scroll = rail.GetComponent<ScrollRect>();
            Assert.IsNotNull(scroll);
            Assert.AreSame(content, scroll.content);
            Assert.AreSame(viewport, scroll.viewport);
            Assert.IsTrue(scroll.vertical);
            Assert.IsFalse(scroll.horizontal);
        }

        static void ForceLayout(RectTransform rt)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            Canvas.ForceUpdateCanvases();
        }

        static RectTransform FindNamedRect(string name)
        {
            if (DevConsoleHost.Instance != null)
            {
                var transforms = DevConsoleHost.Instance.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < transforms.Length; i++)
                {
                    if (transforms[i] != null && transforms[i].name == name)
                        return transforms[i] as RectTransform;
                }
            }

            var go = GameObject.Find(name);
            return go != null ? go.GetComponent<RectTransform>() : null;
        }

        /// <summary>Rect in screen pixels (bottom-left origin), via its root canvas, for Overlay or World Space.</summary>
        static Rect ScreenPixelRect(RectTransform rt)
        {
            var canvas = rt.GetComponentInParent<Canvas>(true).rootCanvas;
            var root = (RectTransform)canvas.transform;
            var c = new Vector3[4];
            var r = new Vector3[4];
            rt.GetWorldCorners(c);
            root.GetWorldCorners(r);
            float rw = Mathf.Max(r[2].x - r[0].x, 0.0001f);
            float rh = Mathf.Max(r[2].y - r[0].y, 0.0001f);
            float sx = DevConsoleView.LayoutScreenWidth / rw;
            float sy = DevConsoleView.LayoutScreenHeight / rh;
            float xMin = Mathf.Min(c[0].x, c[2].x), xMax = Mathf.Max(c[0].x, c[2].x);
            float yMin = Mathf.Min(c[0].y, c[2].y), yMax = Mathf.Max(c[0].y, c[2].y);
            return Rect.MinMaxRect(
                (xMin - r[0].x) * sx, (yMin - r[0].y) * sy,
                (xMax - r[0].x) * sx, (yMax - r[0].y) * sy);
        }

        static bool Overlap(Rect a, Rect b, float tol = 0.5f) =>
            a.xMin < b.xMax - tol && b.xMin < a.xMax - tol &&
            a.yMin < b.yMax - tol && b.yMin < a.yMax - tol;

        static float RectMinX(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Mathf.Min(c[0].x, c[1].x, c[2].x, c[3].x);
        }

        static float RectMaxX(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Mathf.Max(c[0].x, c[1].x, c[2].x, c[3].x);
        }

        static float RectMinY(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Mathf.Min(c[0].y, c[1].y, c[2].y, c[3].y);
        }

        static float RectMaxY(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Mathf.Max(c[0].y, c[1].y, c[2].y, c[3].y);
        }

        static bool RectsOverlapHorizontally(RectTransform a, RectTransform b, float tol)
        {
            return RectMinX(a) < RectMaxX(b) - tol && RectMinX(b) < RectMaxX(a) - tol;
        }

        static bool RectsOverlapVertically(RectTransform a, RectTransform b, float tol)
        {
            return RectMinY(a) < RectMaxY(b) - tol && RectMinY(b) < RectMaxY(a) - tol;
        }
    }
}
#endif
