using System;
using Unity.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

#if CINEMACHINE_UNITY_INPUTSYSTEM
using Cinemachine;
#endif

namespace TCC.Demo
{
    [DefaultExecutionOrder(-1000)]
    public sealed class DemoSceneNavigator : MonoBehaviour
    {
        private const string RegistryResourcePath = "TCC/DemoSceneNavigationRegistry";
        private const string UiRootName = "DemoSceneNavigatorUI";
        private const string CanvasName = "DemoSceneNavigationCanvas";

        private DemoSceneNavigationRegistry _registry;
        private GameObject _uiRoot;
        private Button _prevButton;
        private Button _nextButton;
        private bool _isLoading;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (FindObjectOfType<DemoSceneNavigator>() != null)
            {
                return;
            }

            var go = new GameObject(nameof(DemoSceneNavigator));
            DontDestroyOnLoad(go);
            go.AddComponent<DemoSceneNavigator>();
        }

        private void Awake()
        {
            _registry = Resources.Load<DemoSceneNavigationRegistry>(RegistryResourcePath);
        }

        private void OnEnable()
        {
#if CINEMACHINE_UNITY_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
            CinemachineCore.GetInputAxis = ReadCinemachineAxis;
#endif

            SceneManager.activeSceneChanged += OnActiveSceneChanged;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Start()
        {
            RefreshUi(SceneManager.GetActiveScene());
        }

        private void OnDisable()
        {
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (_isLoading || _registry == null)
            {
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.pKey.wasPressedThisFrame)
            {
                LoadPreviousScene();
            }
            else if (keyboard.nKey.wasPressedThisFrame)
            {
                LoadNextScene();
            }
#endif
        }

        private void OnActiveSceneChanged(Scene _, Scene next)
        {
            RefreshUi(next);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode _)
        {
            RefreshUi(scene);
        }

        private void RefreshUi(Scene scene)
        {
            DestroyExistingUi();

            if (_registry == null)
            {
                Debug.LogWarning("Demo scene navigation registry was not found in Resources/TCC.", this);
                return;
            }

            if (!TryGetNavigationScene(scene, out var navigationScene))
            {
                return;
            }

            EnsureEventSystem(navigationScene);

            var canvas = FindOverlayCanvas(navigationScene);
            if (canvas == null)
            {
                canvas = CreateOverlayCanvas(navigationScene);
            }

            CreateNavigationUi(canvas.transform, navigationScene);
        }

        private bool TryGetNavigationScene(Scene scene, out Scene navigationScene)
        {
            if (_registry.Contains(scene))
            {
                navigationScene = scene;
                return true;
            }

            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var candidate = SceneManager.GetSceneAt(i);
                if (candidate.isLoaded && _registry.Contains(candidate))
                {
                    navigationScene = candidate;
                    return true;
                }
            }

            navigationScene = default;
            return false;
        }

        private void DestroyExistingUi()
        {
            if (_uiRoot != null)
            {
                Destroy(_uiRoot);
                _uiRoot = null;
            }

            _prevButton = null;
            _nextButton = null;
        }

        private static void EnsureEventSystem(Scene scene)
        {
            var existing = EventSystem.current;
            if (existing == null)
            {
                var systems = FindObjectsOfType<EventSystem>();
                if (systems.Length > 0)
                {
                    existing = systems[0];
                }
            }

            if (existing == null)
            {
                var eventSystem = new GameObject("EventSystem");
                SceneManager.MoveGameObjectToScene(eventSystem, scene);
                eventSystem.AddComponent<EventSystem>();

#if ENABLE_INPUT_SYSTEM
                eventSystem.AddComponent<InputSystemUIInputModule>();
#else
                eventSystem.AddComponent<StandaloneInputModule>();
#endif

                return;
            }

#if ENABLE_INPUT_SYSTEM
            var standaloneInputModule = existing.GetComponent<StandaloneInputModule>();
            if (standaloneInputModule != null)
            {
                standaloneInputModule.enabled = false;
                Destroy(standaloneInputModule);
            }

            if (existing.GetComponent<InputSystemUIInputModule>() == null)
            {
                existing.gameObject.AddComponent<InputSystemUIInputModule>();
            }
#endif
        }

#if CINEMACHINE_UNITY_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
        private static float ReadCinemachineAxis(string axisName)
        {
            if (string.IsNullOrEmpty(axisName))
            {
                return 0f;
            }

            var mouse = Mouse.current;
            if (mouse == null)
            {
                return 0f;
            }

            if (string.Equals(axisName, "Mouse X", StringComparison.Ordinal))
            {
                return mouse.delta.ReadValue().x;
            }

            if (string.Equals(axisName, "Mouse Y", StringComparison.Ordinal))
            {
                return mouse.delta.ReadValue().y;
            }

            if (string.Equals(axisName, "Mouse ScrollWheel", StringComparison.Ordinal))
            {
                return mouse.scroll.ReadValue().y;
            }

            return 0f;
        }
#endif

        private static Canvas FindOverlayCanvas(Scene scene)
        {
            var roots = scene.GetRootGameObjects();
            foreach (var root in roots)
            {
                var canvases = root.GetComponentsInChildren<Canvas>(true);
                foreach (var canvas in canvases)
                {
                    if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                    {
                        return canvas;
                    }
                }
            }

            return null;
        }

        private static Canvas CreateOverlayCanvas(Scene scene)
        {
            var canvasObject = new GameObject(CanvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(canvasObject, scene);

            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private void CreateNavigationUi(Transform parent, Scene scene)
        {
            _uiRoot = new GameObject(UiRootName, typeof(RectTransform), typeof(CanvasGroup));
            _uiRoot.transform.SetParent(parent, false);
            SceneManager.MoveGameObjectToScene(_uiRoot, scene);

            var rootRect = _uiRoot.GetComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(1f, 1f);
            rootRect.anchorMax = new Vector2(1f, 1f);
            rootRect.pivot = new Vector2(1f, 1f);
            rootRect.anchoredPosition = new Vector2(-24f, -24f);
            rootRect.sizeDelta = new Vector2(212f, 44f);

            _prevButton = CreateButton(_uiRoot.transform, "PrevButton", "PREV", new Vector2(0f, 0f));
            _nextButton = CreateButton(_uiRoot.transform, "NextButton", "NEXT", new Vector2(112f, 0f));

            _prevButton.onClick.AddListener(LoadPreviousScene);
            _nextButton.onClick.AddListener(LoadNextScene);
            SetButtonsInteractable(!_isLoading);
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPosition)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(100f, 44f);

            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.55f);

            var button = buttonObject.GetComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.45f);
            button.colors = colors;

            var textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(buttonObject.transform, false);

            var textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textObject.GetComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontStyle = FontStyle.Bold;
            text.fontSize = 22;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;

            return button;
        }

        private void LoadPreviousScene()
        {
            if (_registry != null
                && TryGetNavigationScene(SceneManager.GetActiveScene(), out var navigationScene)
                && _registry.TryGetAdjacent(navigationScene, -1, out var entry))
            {
                StartSceneLoad(entry);
            }
        }

        private void LoadNextScene()
        {
            if (_registry != null
                && TryGetNavigationScene(SceneManager.GetActiveScene(), out var navigationScene)
                && _registry.TryGetAdjacent(navigationScene, 1, out var entry))
            {
                StartSceneLoad(entry);
            }
        }

        private void StartSceneLoad(DemoSceneNavigationRegistry.Entry entry)
        {
            if (_isLoading)
            {
                return;
            }

            StartCoroutine(LoadSceneCoroutine(entry));
        }

        private System.Collections.IEnumerator LoadSceneCoroutine(DemoSceneNavigationRegistry.Entry entry)
        {
            _isLoading = true;
            SetButtonsInteractable(false);

            AsyncOperationHandle<SceneInstance> handle;
            try
            {
                handle = entry.SceneReference.LoadSceneAsync(LoadSceneMode.Single, true);
            }
            catch (Exception ex)
            {
                _isLoading = false;
                SetButtonsInteractable(true);
                Debug.LogError($"Failed to start demo scene load for '{entry.SceneName}': {ex.Message}", this);
                yield break;
            }

            yield return handle;

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed to load demo scene '{entry.SceneName}'.", this);
                _isLoading = false;
                SetButtonsInteractable(true);
                yield break;
            }

            _isLoading = false;
            SetButtonsInteractable(true);
        }

        private void SetButtonsInteractable(bool interactable)
        {
            if (_prevButton != null)
            {
                _prevButton.interactable = interactable;
            }

            if (_nextButton != null)
            {
                _nextButton.interactable = interactable;
            }
        }
    }

}
