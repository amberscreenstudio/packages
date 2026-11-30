#if AMBERSCREEN_DEVCONSOLE
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmberScreen.Dev
{
    sealed partial class DevConsoleView
    {
        struct SelectableSlot
        {
            public string Section;
            public string Label;
            public Selectable Selectable;
        }

        readonly Transform m_Host;
        readonly List<DevConsoleConfirmWidget> m_Confirms = new List<DevConsoleConfirmWidget>();
        readonly List<DevConsoleReadoutWidget> m_Readouts = new List<DevConsoleReadoutWidget>();
        readonly List<DevConsoleDropdownWidget> m_Dropdowns = new List<DevConsoleDropdownWidget>();
        internal IReadOnlyList<DevConsoleDropdownWidget> DropdownWidgets => m_Dropdowns;
        internal IReadOnlyList<DevConsoleReadoutWidget> ReadoutWidgets => m_Readouts;
        readonly List<DevConsoleButtonWidget> m_Buttons = new List<DevConsoleButtonWidget>();
        readonly List<DevConsoleToggleWidget> m_Toggles = new List<DevConsoleToggleWidget>();
        readonly List<SelectableSlot> m_Selectables = new List<SelectableSlot>();
        readonly Dictionary<string, bool> m_SectionExpanded = new Dictionary<string, bool>();

        Canvas m_Canvas;
        CanvasScaler m_Scaler;
        RectTransform m_Root;
        RectTransform m_Panel;
        RectTransform m_Content;
        RectTransform m_CollapsedHeader;
        Button m_CollapsedExpandButton;
        ScrollRect m_Scroll;
        LayoutElement m_ScrollLe;
        ScrollRect m_HistoryScroll;
        LayoutElement m_HistoryLe;
        RectTransform m_HistoryContent;
        TextMeshProUGUI m_Title;
        TextMeshProUGUI m_Status;
        TextMeshProUGUI m_History;
        Button m_CollapseButton;
        LayoutElement m_TitleLe;
        LayoutElement m_StatusLe;
        LayoutElement m_CollapseLe;
        LayoutElement m_CloseLe;
        TextMeshProUGUI m_CollapseLabel;
        TextMeshProUGUI m_CloseLabel;

        Canvas m_DevCanvas;
        CanvasScaler m_DevScaler;
        Button m_DevButton;
        RectTransform m_DevButtonRt;
        Button m_CloseButton;
        LayoutElement m_HeaderLe;
        HorizontalLayoutGroup m_HeaderRow;
        VerticalLayoutGroup m_PanelVlg;

        bool m_Collapsed;
        bool m_ChromeSized;
        Rect m_LastSafeArea;
        Rect m_DevLastSafeArea;
        Vector2Int m_LastScreen;
        Vector2Int m_DevLastScreen;
        GameObject m_LastSelected;
        float m_AvailRefreshAccum;

        public bool IsDevButtonVisible =>
            m_DevCanvas != null && m_DevCanvas.gameObject.activeSelf;

        public DevConsoleView(Transform host)
        {
            m_Host = host;
            BuildCanvas();
            BuildDevButtonCanvas();
        }

        public void Dispose()
        {
            if (m_Canvas != null)
                DevConsoleUiUtil.DestroyObject(m_Canvas.gameObject);
            if (m_DevCanvas != null)
                DevConsoleUiUtil.DestroyObject(m_DevCanvas.gameObject);
        }

        public void SetVisible(bool visible)
        {
            if (m_Root != null)
                m_Root.gameObject.SetActive(visible);
            if (visible)
            {
                DevConsoleUiUtil.LogFontOnce();
                EnsureChromeSizes();
                SyncCanvasScaler();
                ApplyLayout();
            }

            if (!visible)
                SetCollapsed(false);
            UpdateDevButton();
        }

        public void OnSettingsReloaded()
        {
            m_ChromeSized = false;
            DevConsoleUiUtil.ResetFontCache();
            DevConsoleUiUtil.ResolveFont(DevConsoleHost.Settings);
            SyncCanvasScaler();
            ApplyLayout();
            SyncDevScaler();
            UpdateDevButton();
            SyncCommandLineVisibility();
        }

        public void SetCollapsed(bool collapsed)
        {
            if (m_Collapsed == collapsed)
            {
                ApplyLayout();
                return;
            }

            m_Collapsed = collapsed;
            DevConsole.SetCollapsed(collapsed);
            ApplyLayout();

            if (DevConsole.IsRailLayout())
            {
                RefreshRailChrome();
                return;
            }

            if (collapsed)
                SelectCollapsedHeader();
            else
                RestoreSelection(null, null);
        }

        public void OnSectionWindowChanged()
        {
            if (DevConsole.IsRailLayout())
                RefreshRailSectionWindow();
        }

        public bool IsPointerOverConsole()
        {
            if (DevConsole.IsRailLayout())
                return IsPointerOverRailUi();
            if (m_Root == null || !m_Root.gameObject.activeInHierarchy)
                return false;
            return RectContainsScreenPoint(m_Panel) ||
                   (m_CollapsedHeader != null && m_CollapsedHeader.gameObject.activeInHierarchy &&
                    RectContainsScreenPoint(m_CollapsedHeader));
        }

        public bool IsCommandLineFocused
        {
            get
            {
                if (m_CommandField == null || !DevConsoleHost.IsCommandLineEnabled)
                    return false;
                if (m_CommandField.isFocused)
                    return true;
                var es = EventSystem.current;
                return es != null && es.currentSelectedGameObject == m_CommandField.gameObject;
            }
        }

        /// <summary>Screen-pixel rect of the floating reopen DEV button, or zero when hidden.</summary>
        public Rect GetDevButtonScreenRect()
        {
            if (m_DevButtonRt == null || !IsDevButtonVisible)
                return Rect.zero;
            var corners = new Vector3[4];
            m_DevButtonRt.GetWorldCorners(corners);
            float xMin = Mathf.Min(corners[0].x, corners[1].x, corners[2].x, corners[3].x);
            float xMax = Mathf.Max(corners[0].x, corners[1].x, corners[2].x, corners[3].x);
            float yMin = Mathf.Min(corners[0].y, corners[1].y, corners[2].y, corners[3].y);
            float yMax = Mathf.Max(corners[0].y, corners[1].y, corners[2].y, corners[3].y);
            // Overlay / world UI corners are already in screen pixels for overlay; for world-space
            // test canvases they match the layout override coordinates used by DevHud.
            return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
        }

        public void Rebuild()
        {
            DevConsoleHost.ClearRegistryDirty();

            if (DevConsole.IsRailLayout())
            {
                RebuildRail();
                return;
            }

            if (m_Content == null)
                return;

            string keepSection = null;
            string keepLabel = null;
            CaptureSelection(ref keepSection, ref keepLabel);

            for (int i = m_Content.childCount - 1; i >= 0; i--)
                DevConsoleUiUtil.DestroyObject(m_Content.GetChild(i).gameObject);

            m_Confirms.Clear();
            m_Readouts.Clear();
            m_Dropdowns.Clear();
            m_Buttons.Clear();
            m_Toggles.Clear();
            m_Selectables.Clear();

            EnsureChromeSizes();
            SyncCanvasScaler();
            ApplyLayout();
            Canvas.ForceUpdateCanvases();

            var settings = DevConsoleHost.Settings;
            var sections = DevConsoleRegistry.GetOrderedSections();
            float contentWidth = m_Scroll != null && m_Scroll.viewport != null
                ? m_Scroll.viewport.rect.width
                : m_Content.rect.width;

            for (int s = 0; s < sections.Count; s++)
            {
                var section = sections[s];
                if (!m_SectionExpanded.ContainsKey(section.Name))
                    m_SectionExpanded[section.Name] = true;

                BuildSection(section, settings, contentWidth);
            }

            RefreshTitle();
            RefreshNotes();
            ApplyLayout();
            RestoreSelection(keepSection, keepLabel);
        }

        public void RefreshTitle()
        {
            if (m_Title == null)
                return;
            string scene = SceneManager.GetActiveScene().name;
            if (DevConsole.IsRailLayout())
                m_Title.text = "DEV  ·  " + scene;
            else
                m_Title.text = "Dev Console  ·  " + Application.version + "  ·  " + scene;
        }

        public void RefreshNotes()
        {
            if (DevConsole.IsRailLayout())
            {
                RefreshRailNotes();
                return;
            }

            if (m_Status != null)
                m_Status.text = DevConsoleRegistry.Status ?? string.Empty;

            if (m_History == null)
                return;

            var notes = DevConsoleRegistry.Notes;
            if (notes.Count == 0)
            {
                m_History.text = string.Empty;
            }
            else
            {
                var sb = new System.Text.StringBuilder(notes.Count * 24);
                int start = Mathf.Max(0, notes.Count - 4);
                for (int i = notes.Count - 1; i >= start; i--)
                {
                    if (sb.Length > 0)
                        sb.Append('\n');
                    sb.Append(notes[i]);
                }

                m_History.text = sb.ToString();
            }

            UpdateHistoryLayout();
        }

        public bool TryCloseDropdown()
        {
            for (int i = 0; i < m_Dropdowns.Count; i++)
            {
                if (m_Dropdowns[i].TryCloseDropdown())
                    return true;
            }

            return false;
        }

        public void TickOpen(float unscaledDeltaTime)
        {
            for (int i = 0; i < m_Confirms.Count; i++)
                m_Confirms[i].Tick(unscaledDeltaTime);
            for (int i = 0; i < m_Readouts.Count; i++)
                m_Readouts[i].Tick(unscaledDeltaTime);

            m_AvailRefreshAccum += unscaledDeltaTime;
            if (m_AvailRefreshAccum >= 0.25f)
            {
                m_AvailRefreshAccum = 0f;
                RefreshAvailabilityAndToggles();
            }

            var screen = new Vector2Int(Screen.width, Screen.height);
            Rect safe = Screen.safeArea;
            bool screenChanged = screen != m_LastScreen;
            bool safeChanged = safe.x != m_LastSafeArea.x || safe.y != m_LastSafeArea.y ||
                               safe.width != m_LastSafeArea.width || safe.height != m_LastSafeArea.height;

            if (screenChanged || safeChanged)
            {
                m_LastScreen = screen;
                m_LastSafeArea = safe;
                m_ChromeSized = false;
                SyncCanvasScaler();
                EnsureChromeSizes();
                ApplyLayout();
                Rebuild();
            }

            if (DevConsole.IsRailLayout())
            {
                TickPins(unscaledDeltaTime);
                TickCommandLineHistory();
                FlushPendingFlowRebuild();
            }

            FollowSelectionScroll();
            MaybeRepositionDevButton();
        }

        void FlushPendingFlowRebuild()
        {
            if (!m_PendingFlowRebuild)
                return;
            if (string.IsNullOrEmpty(DevConsole.OpenSectionName) || m_LogWindowOpen)
            {
                m_PendingFlowRebuild = false;
                return;
            }

            Canvas.ForceUpdateCanvases();
            if (m_WindowScroll == null || m_WindowScroll.viewport.rect.width <= 80f)
                return;

            m_PendingFlowRebuild = false;
            RebuildSectionWindowBody(DevConsole.OpenSectionName);
        }

        void RefreshAvailabilityAndToggles()
        {
            GameObject selected = EventSystem.current != null
                ? EventSystem.current.currentSelectedGameObject
                : null;

            if (selected != null)
            {
                for (int i = 0; i < m_Buttons.Count; i++)
                {
                    if (m_Buttons[i].Selectable != null &&
                        m_Buttons[i].Selectable.gameObject == selected &&
                        !m_Buttons[i].WillBeInteractable())
                    {
                        MoveSelectionAwayFrom(selected);
                        break;
                    }
                }
            }

            for (int i = 0; i < m_Buttons.Count; i++)
                m_Buttons[i].RefreshInteractable();
            for (int i = 0; i < m_QuickButtons.Count; i++)
                m_QuickButtons[i].RefreshInteractable();
            for (int i = 0; i < m_Toggles.Count; i++)
                m_Toggles[i].RefreshValueOnly();
        }

        void MoveSelectionAwayFrom(GameObject current)
        {
            if (EventSystem.current == null)
                return;

            int idx = -1;
            for (int i = 0; i < m_Selectables.Count; i++)
            {
                if (m_Selectables[i].Selectable != null &&
                    m_Selectables[i].Selectable.gameObject == current)
                {
                    idx = i;
                    break;
                }
            }

            for (int step = 1; step <= m_Selectables.Count; step++)
            {
                int i = idx < 0 ? step - 1 : (idx + step) % m_Selectables.Count;
                var sel = m_Selectables[i].Selectable;
                if (sel == null || sel.gameObject == current || !sel.IsInteractable())
                    continue;

                bool aboutToDisable = false;
                for (int b = 0; b < m_Buttons.Count; b++)
                {
                    if (m_Buttons[b].Selectable == sel && !m_Buttons[b].WillBeInteractable())
                    {
                        aboutToDisable = true;
                        break;
                    }
                }

                if (aboutToDisable)
                    continue;

                EventSystem.current.SetSelectedGameObject(sel.gameObject);
                return;
            }
        }

        void CaptureSelection(ref string section, ref string label)
        {
            if (EventSystem.current == null)
                return;
            var go = EventSystem.current.currentSelectedGameObject;
            if (go == null)
                return;

            if (m_CloseButton != null && go == m_CloseButton.gameObject)
            {
                section = "__chrome__";
                label = "__close__";
                return;
            }

            if (m_CollapseButton != null && go == m_CollapseButton.gameObject)
            {
                section = "__chrome__";
                label = "__collapse__";
                return;
            }

            for (int i = 0; i < m_Selectables.Count; i++)
            {
                if (m_Selectables[i].Selectable != null &&
                    m_Selectables[i].Selectable.gameObject == go)
                {
                    section = m_Selectables[i].Section;
                    label = m_Selectables[i].Label;
                    return;
                }
            }
        }

        void RestoreSelection(string section, string label)
        {
            if (EventSystem.current == null)
                return;

            if (section == "__chrome__" && label == "__close__" && m_CloseButton != null)
            {
                EventSystem.current.SetSelectedGameObject(m_CloseButton.gameObject);
                return;
            }

            if (section == "__chrome__" && label == "__collapse__" && m_CollapseButton != null &&
                m_CollapseButton.gameObject.activeInHierarchy)
            {
                EventSystem.current.SetSelectedGameObject(m_CollapseButton.gameObject);
                return;
            }

            if (!string.IsNullOrEmpty(section) || !string.IsNullOrEmpty(label))
            {
                for (int i = 0; i < m_Selectables.Count; i++)
                {
                    if (m_Selectables[i].Section == section && m_Selectables[i].Label == label &&
                        m_Selectables[i].Selectable != null && m_Selectables[i].Selectable.IsInteractable())
                    {
                        EventSystem.current.SetSelectedGameObject(m_Selectables[i].Selectable.gameObject);
                        return;
                    }
                }
            }

            for (int i = 0; i < m_Selectables.Count; i++)
            {
                if (m_Selectables[i].Selectable != null && m_Selectables[i].Selectable.IsInteractable())
                {
                    EventSystem.current.SetSelectedGameObject(m_Selectables[i].Selectable.gameObject);
                    return;
                }
            }
        }

        void SelectCollapsedHeader()
        {
            if (EventSystem.current == null || m_CollapsedExpandButton == null)
                return;
            EventSystem.current.SetSelectedGameObject(m_CollapsedExpandButton.gameObject);
        }

        void FollowSelectionScroll()
        {
            if (EventSystem.current == null || m_Scroll == null || m_Content == null)
                return;

            var go = EventSystem.current.currentSelectedGameObject;
            if (go == m_LastSelected)
                return;
            m_LastSelected = go;
            if (go == null)
                return;

            var rt = go.transform as RectTransform;
            if (rt == null || !rt.IsChildOf(m_Content))
                return;

            Canvas.ForceUpdateCanvases();
            var viewport = m_Scroll.viewport;
            Bounds itemBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, rt);
            float viewH = viewport.rect.height;
            float contentH = m_Content.rect.height;
            if (contentH <= viewH)
                return;

            float yMin = itemBounds.min.y;
            float yMax = itemBounds.max.y;
            float viewMin = -viewH * 0.5f;
            float viewMax = viewH * 0.5f;

            if (yMax > viewMax)
            {
                m_Content.anchoredPosition += new Vector2(0f, -(yMax - viewMax));
                m_Scroll.velocity = Vector2.zero;
            }
            else if (yMin < viewMin)
            {
                m_Content.anchoredPosition += new Vector2(0f, viewMin - yMin);
                m_Scroll.velocity = Vector2.zero;
            }
        }

        void BuildCanvas()
        {
            var settings = DevConsoleHost.Settings;
            DevConsoleUiUtil.ResolveFont(settings);
            DevConsoleUiUtil.ResolveSemiBold(settings);

            var canvasGo = new GameObject("DevConsoleCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(m_Host, false);
            m_Canvas = canvasGo.AddComponent<Canvas>();
            m_Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            m_Canvas.sortingOrder = DevConsoleHost.SortingOrder;

            m_Scaler = canvasGo.AddComponent<CanvasScaler>();
            SyncCanvasScaler();

            canvasGo.AddComponent<GraphicRaycaster>();

            m_Root = canvasGo.GetComponent<RectTransform>();
            DevConsoleUiUtil.Stretch(m_Root);

            if (settings.layout == DevConsoleLayout.Rail)
                BuildRailUi(settings);
            else
            {
                BuildPanel(settings);
                BuildCollapsedHeader(settings);
            }

            m_LastScreen = new Vector2Int(Screen.width, Screen.height);
            m_LastSafeArea = Screen.safeArea;
            ApplyLayout();
            SetVisible(false);
        }

        void BuildDevButtonCanvas()
        {
            var settings = DevConsoleHost.Settings;
            var theme = DevConsoleHost.ActiveTheme;
            var go = new GameObject("DevConsoleDevButtonCanvas", typeof(RectTransform));
            go.transform.SetParent(m_Host, false);
            m_DevCanvas = go.AddComponent<Canvas>();
            m_DevCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            m_DevCanvas.sortingOrder = DevConsoleHost.SortingOrder + 1;
            m_DevScaler = go.AddComponent<CanvasScaler>();
            SyncDevScaler();
            go.AddComponent<GraphicRaycaster>();

            var root = go.GetComponent<RectTransform>();
            DevConsoleUiUtil.Stretch(root);

            m_DevButtonRt = DevConsoleUiUtil.CreateRect("DevButton", root);
            m_DevButton = DevConsoleUiUtil.AddButton(m_DevButtonRt, theme.buttonNormal);
            var label = DevConsoleUiUtil.AddLabel(
                m_DevButtonRt, "Label", "DEV", 14f, TextAlignmentOptions.Midline, true);
            label.color = theme.labelColor;
            m_DevButton.onClick.AddListener(DevConsole.Toggle);
            m_DevCanvas.gameObject.SetActive(false);
            UpdateDevButton();
        }

        void SyncCanvasScaler()
        {
            if (m_Scaler == null)
                return;

            var settings = DevConsoleHost.Settings;
            m_Canvas.sortingOrder = DevConsoleHost.SortingOrder;
            bool portrait = DevConsoleUiUtil.IsPortraitScaledLayout(settings);

            m_Scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            if (portrait)
                m_Scaler.scaleFactor = DevConsoleUiUtil.PortraitScaleFactor(settings);
            else if (s_LayoutScreenWidth > 0)
                m_Scaler.scaleFactor = 1f;
            else
                m_Scaler.scaleFactor = DevConsoleUiUtil.LandscapeScaleFactor(settings);

            ApplyLayoutScreenCanvasSize();
        }

        /// <summary>
        /// Scale used for safe-area → canvas-unit layout. Prefer the scaler (and SharedUiScaleFactor)
        /// over <see cref="Canvas.scaleFactor"/>, which stays 1 for World Space test canvases until
        /// we force it in <see cref="ApplyLayoutScreenCanvasSize"/>.
        /// </summary>
        internal float LayoutScaleFactor
        {
            get
            {
                if (m_Scaler != null && m_Scaler.scaleFactor > 0.01f)
                    return m_Scaler.scaleFactor;
                return Mathf.Max(DevHudLayout.SharedUiScaleFactor(DevConsoleHost.Settings), 0.01f);
            }
        }

        void ApplyLayoutScreenCanvasSize()
        {
            if (s_LayoutScreenWidth <= 0 || m_Root == null || m_Canvas == null)
                return;

            // Overlay canvases always match Screen; use World Space so edit-mode
            // layout tests can pin an exact logical resolution (pixels / scaleFactor).
            float sf = m_Scaler != null ? Mathf.Max(m_Scaler.scaleFactor, 0.01f) : 1f;
            m_Canvas.renderMode = RenderMode.WorldSpace;
            // World Space normally reports scaleFactor 1; keep it in sync with the scaler so
            // layout math and EditMode assertions (Portrait_DpiScale) see the intended DPI scale.
            m_Canvas.scaleFactor = sf;
            m_Root.anchorMin = new Vector2(0.5f, 0.5f);
            m_Root.anchorMax = new Vector2(0.5f, 0.5f);
            m_Root.pivot = new Vector2(0.5f, 0.5f);
            m_Root.anchoredPosition3D = Vector3.zero;
            m_Root.localScale = Vector3.one;
            m_Root.sizeDelta = new Vector2(s_LayoutScreenWidth / sf, s_LayoutScreenHeight / sf);
        }

        void SyncDevScaler()
        {
            if (m_DevScaler == null)
                return;

            var settings = DevConsoleHost.Settings;
            if (m_DevCanvas != null)
                m_DevCanvas.sortingOrder = DevConsoleHost.SortingOrder + 1;

            m_DevScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            if (DevConsoleUiUtil.IsPortraitScaledLayout(settings))
                m_DevScaler.scaleFactor = DevConsoleUiUtil.PortraitScaleFactor(settings);
            else if (s_LayoutScreenWidth > 0)
                m_DevScaler.scaleFactor = 1f;
            else
                m_DevScaler.scaleFactor = DevConsoleUiUtil.LandscapeScaleFactor(settings);

            ApplyDevButtonLayoutScreenCanvasSize();
        }

        void ApplyDevButtonLayoutScreenCanvasSize()
        {
            if (s_LayoutScreenWidth <= 0 || m_DevCanvas == null)
                return;
            var root = m_DevCanvas.transform as RectTransform;
            if (root == null)
                return;
            float sf = m_DevScaler != null ? Mathf.Max(m_DevScaler.scaleFactor, 0.01f) : 1f;
            m_DevCanvas.renderMode = RenderMode.WorldSpace;
            m_DevCanvas.scaleFactor = sf;
            root.anchorMin = new Vector2(0.5f, 0.5f);
            root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.anchoredPosition3D = Vector3.zero;
            root.localScale = Vector3.one;
            root.sizeDelta = new Vector2(s_LayoutScreenWidth / sf, s_LayoutScreenHeight / sf);
        }

        void PlaceDevButtonInSafeArea()
        {
            if (m_DevButtonRt == null || m_DevCanvas == null)
                return;

            var settings = DevConsoleHost.Settings;
            var theme = DevConsoleHost.ActiveTheme;
            float scale = Mathf.Max(m_DevCanvas.scaleFactor, 0.01f);
            float size = Mathf.Max(
                36f,
                Mathf.Min(settings.railCollapsedWidth, DevConsoleUiUtil.MinTouch(settings, m_DevCanvas)));
            float margin = settings.railEdgeMargin;

            int sw = LayoutScreenWidth;
            int sh = LayoutScreenHeight;
            Rect safe = LayoutSafeArea;
            bool portrait = sh > sw;

            float safeL = safe.x / scale;
            float safeB = safe.y / scale;
            float safeR = (safe.x + safe.width) / scale;
            float safeT = (safe.y + safe.height) / scale;

            m_DevButtonRt.sizeDelta = new Vector2(size, size);

            if (portrait)
            {
                // Bottom-right of the safe area, inset by railEdgeMargin.
                m_DevButtonRt.anchorMin = new Vector2(0f, 0f);
                m_DevButtonRt.anchorMax = new Vector2(0f, 0f);
                m_DevButtonRt.pivot = new Vector2(1f, 0f);
                m_DevButtonRt.anchoredPosition = new Vector2(safeR - margin, safeB + margin);
            }
            else
            {
                // Right edge, top of the rail (top of safe − margin).
                m_DevButtonRt.anchorMin = new Vector2(0f, 0f);
                m_DevButtonRt.anchorMax = new Vector2(0f, 0f);
                m_DevButtonRt.pivot = new Vector2(1f, 1f);
                m_DevButtonRt.anchoredPosition = new Vector2(safeR - margin, safeT - margin);
            }

            // Never overlap the DevHud rect — nudge away if needed.
            AvoidHudOverlap(size, margin, safeL, safeB, safeR, safeT, portrait);

            m_DevLastSafeArea = safe;
            m_DevLastScreen = new Vector2Int(sw, sh);

            if (m_DevButton != null)
            {
                var img = m_DevButton.targetGraphic as Image;
                if (img != null)
                    img.color = theme.buttonNormal;
                DevConsoleUiUtil.ApplyButtonColors(m_DevButton, theme.buttonNormal);
            }

            var label = m_DevButtonRt.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.fontSize = DevConsoleUiUtil.FontSize(settings, m_DevCanvas) * 0.8f;
                label.color = theme.labelColor;
            }
        }

        void AvoidHudOverlap(
            float size, float margin,
            float safeL, float safeB, float safeR, float safeT,
            bool portrait)
        {
            Rect hud = DevHud.RailScreenRect;
            if (hud.width <= 1f || hud.height <= 1f || m_DevButtonRt == null)
                return;

            float scale = Mathf.Max(m_DevCanvas != null ? m_DevCanvas.scaleFactor : 1f, 0.01f);
            // DevHud rect is in screen pixels; convert to canvas units for comparison.
            float hxMin = hud.xMin / scale;
            float hxMax = hud.xMax / scale;
            float hyMin = hud.yMin / scale;
            float hyMax = hud.yMax / scale;

            Vector2 pos = m_DevButtonRt.anchoredPosition;
            // Button rect in canvas units from bottom-left (anchor 0,0).
            float bxMax = pos.x;
            float bxMin = pos.x - size;
            float byMax = portrait ? pos.y + size : pos.y;
            float byMin = portrait ? pos.y : pos.y - size;

            bool overlap = bxMin < hxMax && hxMin < bxMax && byMin < hyMax && hyMin < byMax;
            if (!overlap)
                return;

            if (portrait)
            {
                // HUD is a top strip — keep bottom-right; push down if somehow overlapping.
                pos.y = Mathf.Min(pos.y, hyMin - margin - size);
                pos.y = Mathf.Max(pos.y, safeB + margin);
            }
            else
            {
                // HUD is a left rail — stay on the right; push right of HUD if needed.
                pos.x = Mathf.Max(pos.x, hxMax + margin + size);
                pos.x = Mathf.Min(pos.x, safeR - margin);
            }

            m_DevButtonRt.anchoredPosition = pos;
        }

        internal void MaybeRepositionDevButton()
        {
            if (!IsDevButtonVisible || m_DevButtonRt == null)
                return;

            Rect safe = LayoutSafeArea;
            var screen = new Vector2Int(LayoutScreenWidth, LayoutScreenHeight);
            if (safe.x == m_DevLastSafeArea.x && safe.y == m_DevLastSafeArea.y &&
                safe.width == m_DevLastSafeArea.width && safe.height == m_DevLastSafeArea.height &&
                screen == m_DevLastScreen)
                return;

            SyncDevScaler();
            PlaceDevButtonInSafeArea();
        }

        void UpdateDevButton()
        {
            if (m_DevButton == null || m_DevCanvas == null)
                return;

            var settings = DevConsoleHost.Settings;
            bool show = settings.showReopenButton && !DevConsole.IsOpen;
            bool wasShown = m_DevCanvas.gameObject.activeSelf;
            m_DevCanvas.gameObject.SetActive(show);

            if (show)
            {
                SyncDevScaler();
                PlaceDevButtonInSafeArea();
                if (!wasShown)
                    DevConsoleHost.NotifyDevButtonShown(true);
            }
            else if (wasShown)
            {
                DevConsoleHost.NotifyDevButtonShown(false);
            }
        }

        void EnsureChromeSizes()
        {
            if (m_Canvas == null)
                return;

            Canvas.ForceUpdateCanvases();
            var settings = DevConsoleHost.Settings;
            float font = DevConsoleUiUtil.FontSize(settings, m_Canvas);
            float titleH = DevConsoleUiUtil.TitleBarHeight(settings, m_Canvas);
            float pad = settings.layout == DevConsoleLayout.MobilePortrait
                ? 8f * DevConsoleUiUtil.DpToCanvas(m_Canvas)
                : 8f;
            int pi = Mathf.RoundToInt(pad);

            if (m_PanelVlg != null)
            {
                m_PanelVlg.padding = new RectOffset(pi, pi, pi, pi);
                m_PanelVlg.spacing = settings.spacing;
            }

            ApplyHeaderChrome(titleH, font);
            ApplyCollapsedHeaderChrome(titleH, font);

            if (m_History != null)
            {
                DevConsoleUiUtil.StyleLabel(m_History, false);
                m_History.fontSize = font * 0.75f;
                m_History.textWrappingMode = TextWrappingModes.Normal;
            }

            UpdateHistoryLayout();
            if (m_Panel != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(m_Panel);
            m_ChromeSized = true;
        }

        void ApplyHeaderChrome(float titleH, float font)
        {
            float btn = Mathf.Max(16f, titleH - 6f);

            if (m_HeaderLe != null)
            {
                m_HeaderLe.minHeight = titleH;
                m_HeaderLe.preferredHeight = titleH;
                m_HeaderLe.flexibleHeight = 0f;
                m_HeaderLe.layoutPriority = 2;
            }

            if (m_HeaderRow != null)
            {
                m_HeaderRow.childControlWidth = true;
                m_HeaderRow.childControlHeight = true;
                m_HeaderRow.childForceExpandWidth = false;
                m_HeaderRow.childForceExpandHeight = true;
                m_HeaderRow.childScaleWidth = false;
                m_HeaderRow.childScaleHeight = false;
                m_HeaderRow.padding = new RectOffset(6, 6, 2, 2);
                m_HeaderRow.spacing = 6f;
            }

            if (m_TitleLe != null)
            {
                m_TitleLe.preferredHeight = titleH;
                m_TitleLe.flexibleHeight = 0f;
                m_TitleLe.flexibleWidth = 1.2f;
                m_TitleLe.minWidth = 80f;
            }

            if (m_StatusLe != null)
            {
                m_StatusLe.preferredHeight = titleH;
                m_StatusLe.flexibleHeight = 0f;
                m_StatusLe.flexibleWidth = 1f;
                m_StatusLe.minWidth = 40f;
            }

            if (m_Title != null)
            {
                DevConsoleUiUtil.StyleLabel(m_Title, true);
                m_Title.fontSize = font;
                m_Title.color = DevConsoleUiUtil.Accent;
            }

            if (m_Status != null)
            {
                DevConsoleUiUtil.StyleLabel(m_Status, false);
                m_Status.fontSize = font * 0.85f;
            }

            ApplyChromeButtonSize(m_CollapseLe, m_CollapseLabel, btn, font);
            ApplyChromeButtonSize(m_CloseLe, m_CloseLabel, btn, font);
        }

        static void ApplyChromeButtonSize(
            LayoutElement le, TextMeshProUGUI label, float btn, float font)
        {
            if (le != null)
            {
                le.minWidth = btn;
                le.preferredWidth = btn;
                le.minHeight = btn;
                le.preferredHeight = btn;
                le.flexibleWidth = 0f;
                le.flexibleHeight = 0f;
            }

            if (label != null)
            {
                DevConsoleUiUtil.StyleLabel(label, true);
                label.fontSize = font * 0.9f;
            }
        }

        void ApplyCollapsedHeaderChrome(float titleH, float font)
        {
            if (m_CollapsedHeader == null)
                return;

            m_CollapsedHeader.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, titleH);
            m_CollapsedHeader.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 180f);
            var label = m_CollapsedHeader.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                DevConsoleUiUtil.StyleLabel(label, true);
                label.fontSize = font * 0.9f;
            }
        }

        void UpdateHistoryLayout()
        {
            if (m_HistoryLe == null || m_HistoryScroll == null)
                return;

            var notes = DevConsoleRegistry.Notes;
            if (notes.Count == 0)
            {
                m_HistoryScroll.gameObject.SetActive(false);
                m_HistoryLe.minHeight = 0f;
                m_HistoryLe.preferredHeight = 0f;
                m_HistoryLe.flexibleHeight = 0f;
                return;
            }

            var settings = DevConsoleHost.Settings;
            float font = DevConsoleUiUtil.FontSize(settings, m_Canvas);
            m_HistoryScroll.gameObject.SetActive(true);
            float line = Mathf.Max(font * 0.75f * 1.2f, 14f);
            float h = line * 4f + 8f;
            m_HistoryLe.minHeight = h;
            m_HistoryLe.preferredHeight = h;
            m_HistoryLe.flexibleHeight = 0f;

            if (m_HistoryContent != null && m_History != null)
            {
                m_History.ForceMeshUpdate();
                float contentH = Mathf.Min(Mathf.Max(m_History.preferredHeight + 8f, line), h);
                m_HistoryContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentH);
            }
        }

        void BuildPanel(DevConsoleSettings settings)
        {
            float titleH = DevConsoleUiUtil.TitleBarHeight(settings, m_Canvas);

            var theme = DevConsoleHost.ActiveTheme;
            m_Panel = DevConsoleUiUtil.CreateRect("Panel", m_Root);
            var panelImg = DevConsoleUiUtil.AddImage(m_Panel, DevConsoleUiUtil.PanelBg);
            DevConsoleTheme.ApplySurface(panelImg, theme.panelBackground);
            m_PanelVlg = m_Panel.gameObject.AddComponent<VerticalLayoutGroup>();
            int pad = Mathf.RoundToInt(theme.padding + 2f);
            m_PanelVlg.padding = new RectOffset(pad, pad, pad, pad);
            m_PanelVlg.spacing = theme.spacing > 0f ? theme.spacing : settings.spacing;
            m_PanelVlg.childAlignment = TextAnchor.UpperCenter;
            m_PanelVlg.childControlWidth = true;
            m_PanelVlg.childControlHeight = true;
            m_PanelVlg.childForceExpandWidth = true;
            m_PanelVlg.childForceExpandHeight = false;

            var header = DevConsoleUiUtil.CreateRect("Header", m_Panel);
            m_HeaderLe = header.gameObject.AddComponent<LayoutElement>();
            m_HeaderLe.minHeight = titleH;
            m_HeaderLe.preferredHeight = titleH;
            m_HeaderLe.flexibleHeight = 0f;
            m_HeaderLe.layoutPriority = 2;

            m_HeaderRow = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            m_HeaderRow.childAlignment = TextAnchor.MiddleCenter;
            m_HeaderRow.spacing = 6f;
            m_HeaderRow.childControlWidth = true;
            m_HeaderRow.childControlHeight = true;
            m_HeaderRow.childForceExpandWidth = false;
            m_HeaderRow.childForceExpandHeight = true;
            m_HeaderRow.childScaleWidth = false;
            m_HeaderRow.childScaleHeight = false;
            m_HeaderRow.padding = new RectOffset(6, 6, 2, 2);

            var titleRt = DevConsoleUiUtil.CreateRect("Title", header);
            m_TitleLe = titleRt.gameObject.AddComponent<LayoutElement>();
            m_TitleLe.flexibleWidth = 1.2f;
            m_TitleLe.minWidth = 80f;
            m_TitleLe.preferredHeight = titleH;
            m_TitleLe.flexibleHeight = 0f;
            m_Title = titleRt.gameObject.AddComponent<TextMeshProUGUI>();
            DevConsoleUiUtil.StyleLabel(m_Title, true);
            m_Title.fontSize = 16f;
            m_Title.color = DevConsoleUiUtil.Accent;
            m_Title.alignment = TextAlignmentOptions.MidlineLeft;
            m_Title.raycastTarget = false;

            var statusRt = DevConsoleUiUtil.CreateRect("Status", header);
            m_StatusLe = statusRt.gameObject.AddComponent<LayoutElement>();
            m_StatusLe.flexibleWidth = 1f;
            m_StatusLe.minWidth = 40f;
            m_StatusLe.preferredHeight = titleH;
            m_StatusLe.flexibleHeight = 0f;
            m_Status = statusRt.gameObject.AddComponent<TextMeshProUGUI>();
            DevConsoleUiUtil.StyleLabel(m_Status, false);
            m_Status.fontSize = 14f;
            m_Status.color = DevConsoleUiUtil.TextColor;
            m_Status.alignment = TextAlignmentOptions.MidlineRight;
            m_Status.raycastTarget = false;

            m_CollapseButton = CreateChromeButton(
                header, "Collapse", "-", false, () => SetCollapsed(true),
                out m_CollapseLe, out m_CollapseLabel);

            m_CloseButton = CreateChromeButton(
                header, "Close", "×", true, DevConsole.Close,
                out m_CloseLe, out m_CloseLabel);

            var scrollRt = DevConsoleUiUtil.CreateRect("Scroll", m_Panel);
            m_ScrollLe = scrollRt.gameObject.AddComponent<LayoutElement>();
            m_ScrollLe.flexibleHeight = 1f;
            m_ScrollLe.minHeight = 80f;
            m_Scroll = scrollRt.gameObject.AddComponent<ScrollRect>();
            DevConsoleUiUtil.AddImage(scrollRt, DevConsoleHost.ActiveTheme.scrollWell);

            var viewport = DevConsoleUiUtil.CreateRect("Viewport", scrollRt);
            DevConsoleUiUtil.Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            var vpImg = viewport.gameObject.AddComponent<Image>();
            // Near-invisible graphic so ScrollRect receives raycasts.
            vpImg.color = new Color(1, 1, 1, 0.01f);

            m_Content = DevConsoleUiUtil.CreateRect("Content", viewport);
            m_Content.anchorMin = new Vector2(0, 1);
            m_Content.anchorMax = new Vector2(1, 1);
            m_Content.pivot = new Vector2(0.5f, 1f);
            DevConsoleUiUtil.FitTopStretchContent(m_Content);
            var contentV = m_Content.gameObject.AddComponent<VerticalLayoutGroup>();
            contentV.spacing = settings.spacing;
            contentV.childAlignment = TextAnchor.UpperCenter;
            contentV.childControlWidth = true;
            contentV.childControlHeight = true;
            contentV.childForceExpandWidth = true;
            contentV.childForceExpandHeight = false;
            var contentFitter = m_Content.gameObject.AddComponent<ContentSizeFitter>();
            contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            m_Scroll.content = m_Content;
            m_Scroll.viewport = viewport;
            m_Scroll.horizontal = false;
            m_Scroll.vertical = true;
            m_Scroll.movementType = ScrollRect.MovementType.Clamped;

            var histScroll = DevConsoleUiUtil.CreateRect("HistoryScroll", m_Panel);
            m_HistoryLe = histScroll.gameObject.AddComponent<LayoutElement>();
            m_HistoryLe.minHeight = 0f;
            m_HistoryLe.preferredHeight = 0f;
            DevConsoleUiUtil.AddImage(histScroll, DevConsoleHost.ActiveTheme.historyWell);
            m_HistoryScroll = histScroll.gameObject.AddComponent<ScrollRect>();
            histScroll.gameObject.SetActive(false);

            var histVp = DevConsoleUiUtil.CreateRect("Viewport", histScroll);
            DevConsoleUiUtil.Stretch(histVp);
            histVp.gameObject.AddComponent<RectMask2D>();

            m_HistoryContent = DevConsoleUiUtil.CreateRect("Content", histVp);
            m_HistoryContent.anchorMin = new Vector2(0, 1);
            m_HistoryContent.anchorMax = new Vector2(1, 1);
            m_HistoryContent.pivot = new Vector2(0.5f, 1f);
            DevConsoleUiUtil.FitTopStretchContent(m_HistoryContent, 40f);

            m_History = m_HistoryContent.gameObject.AddComponent<TextMeshProUGUI>();
            DevConsoleUiUtil.StyleLabel(m_History, false);
            m_History.fontSize = 12f;
            m_History.color = DevConsoleHost.ActiveTheme.mutedColor;
            m_History.alignment = TextAlignmentOptions.TopLeft;
            m_History.textWrappingMode = TextWrappingModes.Normal;
            m_History.overflowMode = TextOverflowModes.Ellipsis;
            m_History.raycastTarget = false;
            var histMargins = m_History.margin;
            histMargins.x = 6f;
            histMargins.z = 6f;
            histMargins.y = 2f;
            histMargins.w = 2f;
            m_History.margin = histMargins;

            m_HistoryScroll.content = m_HistoryContent;
            m_HistoryScroll.viewport = histVp;
            m_HistoryScroll.horizontal = false;
            m_HistoryScroll.vertical = true;
            m_HistoryScroll.movementType = ScrollRect.MovementType.Clamped;
        }

        void BuildCollapsedHeader(DevConsoleSettings settings)
        {
            float titleH = DevConsoleUiUtil.TitleBarHeight(settings, m_Canvas);
            float font = settings.fontSize;
            m_CollapsedHeader = DevConsoleUiUtil.CreateRect("CollapsedHeader", m_Root);
            m_CollapsedHeader.anchorMin = new Vector2(1, 1);
            m_CollapsedHeader.anchorMax = new Vector2(1, 1);
            m_CollapsedHeader.pivot = new Vector2(1, 1);
            m_CollapsedHeader.sizeDelta = new Vector2(180f, titleH);
            m_CollapsedHeader.anchoredPosition = new Vector2(-8f, -8f);

            m_CollapsedExpandButton = DevConsoleUiUtil.AddButton(m_CollapsedHeader, DevConsoleUiUtil.PanelBg);
            var label = DevConsoleUiUtil.AddLabel(
                m_CollapsedHeader, "Label", "Dev Console >", font * 0.9f,
                TextAlignmentOptions.Midline, semiBold: true);
            DevConsoleUiUtil.StyleLabel(label, true);
            m_CollapsedExpandButton.onClick.AddListener(() => SetCollapsed(false));
            m_CollapsedHeader.gameObject.SetActive(false);
            SyncCommandLineVisibility();
        }

        internal void ApplyLayoutPublic() => ApplyLayout();

        void ApplyLayout()
        {
            var settings = DevConsoleHost.Settings;
            SyncCanvasScaler();
            SyncDevScaler();

            if (settings.layout == DevConsoleLayout.Rail)
            {
                ApplyRailLayout();
                return;
            }

            bool dockCollapsed = settings.layout == DevConsoleLayout.DockRight && m_Collapsed;
            if (m_CollapsedHeader != null)
                m_CollapsedHeader.gameObject.SetActive(dockCollapsed && DevConsole.IsOpen);
            if (m_Panel != null)
                m_Panel.gameObject.SetActive(!dockCollapsed);

            if (m_CollapseButton != null)
                m_CollapseButton.gameObject.SetActive(true);

            if (m_Panel == null || m_Canvas == null)
                return;

            float scale = LayoutScaleFactor;
            Rect safe = Screen.safeArea;
            m_LastSafeArea = safe;
            float hudLeft = DevHudLayout.HudLeftReserveCanvasUnits(settings, scale);
            float hudTop = DevHudLayout.HudTopReserveCanvasUnits(settings, scale);
            float leftPx = Mathf.Max(hudLeft * scale,
                DevConsole.LeftReservePixels > 0f ? DevConsole.LeftReservePixels + settings.railEdgeMargin * scale : 0f);
            float hudLeftFrac = Screen.width > 0f ? leftPx / Screen.width : 0f;
            float hudTopFrac = Screen.height > 0f ? hudTop * scale / Screen.height : 0f;

            switch (settings.layout)
            {
                case DevConsoleLayout.DockRight:
                {
                    float fracW = safe.width * settings.dockRightScreenFraction / scale;
                    float dockW = Mathf.Max(settings.dockRightWidth, fracW);
                    m_Panel.anchorMin = new Vector2(1, 0);
                    m_Panel.anchorMax = new Vector2(1, 1);
                    m_Panel.pivot = new Vector2(1, 0.5f);
                    m_Panel.anchoredPosition = Vector2.zero;
                    m_Panel.offsetMin = new Vector2(-dockW, 0f);
                    m_Panel.offsetMax = Vector2.zero;
                    break;
                }

                case DevConsoleLayout.MobilePortrait:
                {
                    float sx = safe.x / Screen.width;
                    float sy = safe.y / Screen.height;
                    float sw = safe.width / Screen.width;
                    float sh = safe.height / Screen.height;
                    m_Panel.anchorMin = new Vector2(sx, sy);
                    m_Panel.anchorMax = new Vector2(sx + sw, sy + sh - hudTopFrac);
                    m_Panel.offsetMin = Vector2.zero;
                    m_Panel.offsetMax = Vector2.zero;
                    m_Panel.pivot = new Vector2(0.5f, 0.5f);
                    break;
                }

                default:
                {
                    float sx = safe.x / Screen.width;
                    float sy = safe.y / Screen.height;
                    float sw = safe.width / Screen.width;
                    float sh = safe.height / Screen.height;
                    float fx = Mathf.Clamp01(settings.floatingScreenFraction.x);
                    float fy = Mathf.Clamp01(settings.floatingScreenFraction.y);
                    float insetX = sw * (1f - fx) * 0.5f;
                    float insetY = sh * (1f - fy) * 0.5f;
                    float minX = sx + insetX + hudLeftFrac;
                    float maxX = sx + sw - insetX;
                    if (maxX < minX + 0.05f)
                        maxX = minX + 0.05f;
                    m_Panel.anchorMin = new Vector2(minX, sy + insetY);
                    m_Panel.anchorMax = new Vector2(maxX, sy + sh - insetY - hudTopFrac);
                    m_Panel.offsetMin = Vector2.zero;
                    m_Panel.offsetMax = Vector2.zero;
                    m_Panel.pivot = new Vector2(0.5f, 0.5f);
                    m_Panel.anchoredPosition = Vector2.zero;
                    m_Panel.sizeDelta = Vector2.zero;
                    break;
                }
            }

            if (m_ScrollLe != null)
            {
                m_ScrollLe.flexibleHeight = 1f;
                m_ScrollLe.minHeight = 80f;
                m_ScrollLe.preferredHeight = -1f;
            }

            UpdateHistoryLayout();
        }

        void BuildSection(DevConsoleSection section, DevConsoleSettings settings, float contentWidth)
        {
            float font = DevConsoleUiUtil.FontSize(settings, m_Canvas);
            bool expanded = m_SectionExpanded[section.Name];

            var header = DevConsoleUiUtil.CreateRect("Section_" + section.Name, m_Content);
            var headerLe = header.gameObject.AddComponent<LayoutElement>();
            float h = DevConsoleUiUtil.MinTouch(settings, m_Canvas) * 0.9f;
            headerLe.minHeight = h;
            headerLe.preferredHeight = h;
            var headerBtn = DevConsoleUiUtil.AddButton(header, DevConsoleHost.ActiveTheme.sectionHeader);
            string arrow = expanded ? "v" : ">";
            string title = string.IsNullOrEmpty(section.Name) ? "(default)" : section.Name;
            DevConsoleUiUtil.AddLabel(
                header, "Label", $"{arrow} {title}", font,
                TextAlignmentOptions.MidlineLeft, semiBold: true);
            string sectionName = section.Name;
            headerBtn.onClick.AddListener(() =>
            {
                m_SectionExpanded[sectionName] = !m_SectionExpanded[sectionName];
                Rebuild();
            });
            m_Selectables.Add(new SelectableSlot
            {
                Section = section.Name,
                Label = "__header__",
                Selectable = headerBtn
            });

            if (!expanded)
                return;

            int cols = ResolveColumnCount(settings, contentWidth);
            float cellH = DevConsoleUiUtil.MinTouch(settings, m_Canvas);
            float cellW = cols <= 1
                ? contentWidth
                : (contentWidth - settings.spacing * (cols - 1)) / cols;
            if (cellW < 1f)
                cellW = Mathf.Max(settings.minEntryWidth, 80f);

            var gridRt = DevConsoleUiUtil.CreateRect("Grid_" + section.Name, m_Content);
            var grid = gridRt.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(cellW, cellH);
            grid.spacing = new Vector2(settings.spacing, settings.spacing);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = cols;
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            var gridLe = gridRt.gameObject.AddComponent<LayoutElement>();
            gridLe.flexibleWidth = 1f;
            List<DevConsoleEntry> multiline = null;

            for (int i = 0; i < section.Entries.Count; i++)
            {
                var entry = section.Entries[i];
                if (!DevConsoleRegistry.IsEffectivelyVisible(entry))
                    continue;

                switch (entry.Kind)
                {
                    case DevConsoleEntryKind.SubHeader:
                        // Classic grid layouts ignore sub-headers (Rail window draws them).
                        break;
                    case DevConsoleEntryKind.Button:
                    {
                        var w = new DevConsoleButtonWidget(gridRt, entry, settings, m_Canvas);
                        m_Buttons.Add(w);
                        m_Selectables.Add(new SelectableSlot
                        {
                            Section = entry.Section,
                            Label = entry.Label,
                            Selectable = w.Selectable
                        });
                        break;
                    }
                    case DevConsoleEntryKind.Toggle:
                    {
                        var w = new DevConsoleToggleWidget(gridRt, entry, settings, m_Canvas);
                        m_Toggles.Add(w);
                        m_Selectables.Add(new SelectableSlot
                        {
                            Section = entry.Section,
                            Label = entry.Label,
                            Selectable = w.Selectable
                        });
                        break;
                    }
                    case DevConsoleEntryKind.Dropdown:
                    {
                        var w = new DevConsoleDropdownWidget(gridRt, entry, settings, m_Canvas);
                        m_Dropdowns.Add(w);
                        m_Selectables.Add(new SelectableSlot
                        {
                            Section = entry.Section,
                            Label = entry.Label,
                            Selectable = w.Selectable
                        });
                        break;
                    }
                    case DevConsoleEntryKind.Confirm:
                    {
                        var w = new DevConsoleConfirmWidget(gridRt, entry, settings, m_Canvas);
                        m_Confirms.Add(w);
                        m_Selectables.Add(new SelectableSlot
                        {
                            Section = entry.Section,
                            Label = entry.Label,
                            Selectable = w.Selectable
                        });
                        break;
                    }
                    case DevConsoleEntryKind.Readout:
                    {
                        if (entry.ReadoutMultiline)
                        {
                            // Grid cells are one row tall; multi-line readouts go full width under the grid.
                            (multiline ??= new List<DevConsoleEntry>()).Add(entry);
                            break;
                        }
                        var w = new DevConsoleReadoutWidget(gridRt, entry, settings, m_Canvas);
                        m_Readouts.Add(w);
                        break;
                    }
                }
            }

            if (multiline != null)
            {
                for (int i = 0; i < multiline.Count; i++)
                    m_Readouts.Add(new DevConsoleReadoutWidget(m_Content, multiline[i], settings, m_Canvas));
            }
        }

        static int ResolveColumnCount(DevConsoleSettings settings, float contentWidth)
        {
            if (settings.layout == DevConsoleLayout.MobilePortrait)
                return DevConsoleUiUtil.SafeAreaWidthDp() >= 360f ? 2 : 1;

            if (settings.autoColumns)
                return DevConsoleUiUtil.ComputeAutoColumns(
                    contentWidth, settings.minEntryWidth, settings.spacing);

            return Mathf.Max(1, settings.columns);
        }

        static Button CreateChromeButton(
            Transform parent,
            string name,
            string text,
            bool isClose,
            UnityEngine.Events.UnityAction onClick,
            out LayoutElement le,
            out TextMeshProUGUI label)
        {
            var rt = DevConsoleUiUtil.CreateRect(name, parent);
            le = rt.gameObject.AddComponent<LayoutElement>();
            le.minWidth = 26f;
            le.preferredWidth = 26f;
            le.minHeight = 26f;
            le.preferredHeight = 26f;
            le.flexibleWidth = 0f;
            le.flexibleHeight = 0f;

            Color hover = isClose
                ? DevConsoleUiUtil.ChromeCloseHover
                : DevConsoleUiUtil.ChromeButtonHighlight;
            var btn = DevConsoleUiUtil.AddChromeButton(
                rt,
                DevConsoleUiUtil.ChromeButtonBg,
                hover,
                isClose ? hover : (Color?)null);
            label = DevConsoleUiUtil.AddLabel(
                rt, "Label", text, 14f, TextAlignmentOptions.Midline, semiBold: true);
            if (btn != null)
                btn.onClick.AddListener(onClick);
            return btn;
        }
    }
}
#endif
