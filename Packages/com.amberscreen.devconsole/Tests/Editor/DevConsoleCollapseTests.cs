#if AMBERSCREEN_DEVCONSOLE
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace AmberScreen.Dev.Tests
{
    public class DevConsoleCollapseTests
    {
        /// <summary>
        /// <see cref="GameObject.Find"/> skips inactive objects; collapsed Rail / Expand still need
        /// to be addressable from tests.
        /// </summary>
        static GameObject FindInclInactive(string name)
        {
            if (DevConsoleHost.Instance != null)
            {
                var transforms = DevConsoleHost.Instance.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < transforms.Length; i++)
                {
                    if (transforms[i] != null && transforms[i].name == name)
                        return transforms[i].gameObject;
                }
            }

            return GameObject.Find(name);
        }

        DevConsoleSettings m_Settings;

        [SetUp]
        public void SetUp()
        {
            DevConsole.ResetForTests();
            m_Settings = ScriptableObject.CreateInstance<DevConsoleSettings>();
            m_Settings.ApplyCompactDefaults();
            m_Settings.layout = DevConsoleLayout.Rail;
            m_Settings.rememberState = false;
            m_Settings.enableAttributeDiscovery = false;
            m_Settings.enableProviderDiscovery = false;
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

        [Test]
        public void CollapseButton_ShowsStripWithSectionIcons()
        {
            DevConsoleView.SetLayoutScreenOverride(1920, 1080, 160f);
            DevConsole.Register("Alpha", "One", () => { });
            DevConsole.Register("Beta", "Two", () => { });
            DevConsoleHost.EnsureExists();
            DevConsole.Open();
            Assert.IsTrue(DevConsole.IsOpen);

            FindInclInactive("Collapse").GetComponent<Button>().onClick.Invoke();

            Assert.IsTrue(DevConsole.IsOpen, "− must not close the console");
            Assert.IsTrue(DevConsole.IsCollapsed, "− must collapse");
            Assert.IsFalse(DevConsole.BlocksGame, "collapsed strip must not block");

            var strip = FindInclInactive("RailStrip");
            Assert.IsNotNull(strip);
            Assert.IsTrue(strip.activeInHierarchy);
            var rail = FindInclInactive("Rail");
            Assert.IsNotNull(rail);
            Assert.IsFalse(rail.activeSelf);

            var icons = strip.transform.Find("Icons");
            Assert.IsNotNull(icons);
            int stripButtons = 0;
            for (int i = 0; i < icons.childCount; i++)
            {
                if (icons.GetChild(i).name.StartsWith("Strip_", System.StringComparison.Ordinal))
                    stripButtons++;
            }
            Assert.AreEqual(2, stripButtons, "one strip button per section");
            Assert.IsNotNull(FindInclInactive("Strip_Alpha"));
            Assert.IsNotNull(FindInclInactive("Strip_Beta"));
            Assert.IsNotNull(strip.transform.Find("Expand"));
        }

        [Test]
        public void Collapse_StripIcon_OpensSectionWindow()
        {
            DevConsoleView.SetLayoutScreenOverride(1920, 1080, 160f);
            DevConsole.Register("Alpha", "One", () => { });
            DevConsole.Register("Beta", "Two", () => { });
            DevConsoleHost.EnsureExists();
            DevConsole.Open();
            DevConsoleHost.View?.SetCollapsed(true);

            var icon = FindInclInactive("Strip_Alpha");
            Assert.IsNotNull(icon);
            icon.GetComponent<Button>().onClick.Invoke();

            Assert.IsTrue(DevConsole.IsCollapsed);
            Assert.AreEqual("Alpha", DevConsole.OpenSectionName);
            Assert.IsTrue(DevConsole.BlocksGame);
            var window = FindInclInactive("SectionWindow");
            Assert.IsNotNull(window);
            Assert.IsTrue(window.activeInHierarchy);
        }

        [Test]
        public void Collapse_ExpandButton_RestoresFullRail()
        {
            DevConsoleView.SetLayoutScreenOverride(1920, 1080, 160f);
            DevConsole.Register("Sec", "One", () => { });
            DevConsoleHost.EnsureExists();
            DevConsole.Open();
            DevConsoleHost.View?.SetCollapsed(true);

            var expand = FindInclInactive("Expand");
            Assert.IsNotNull(expand);
            expand.GetComponent<Button>().onClick.Invoke();

            Assert.IsFalse(DevConsole.IsCollapsed);
            Assert.IsTrue(FindInclInactive("Rail").activeSelf);
            Assert.IsFalse(FindInclInactive("RailStrip").activeSelf);
        }

        [Test]
        public void CloseButton_ClosesConsole()
        {
            DevConsoleView.SetLayoutScreenOverride(1920, 1080, 160f);
            DevConsoleHost.EnsureExists();
            DevConsole.Open();
            var closeGo = GameObject.Find("Close");
            Assert.IsNotNull(closeGo);
            closeGo.GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(DevConsole.IsOpen);
        }
    }
}
#endif
