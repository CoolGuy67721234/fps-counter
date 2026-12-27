using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;
using UnityEngine.SceneManagement;
using BepInEx.Configuration;

namespace FPSCounter
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        ConfigEntry<KeyCode> toggleKeyConfig;
        ConfigEntry<TextAlignmentOptions> alignmentConfig;
        ConfigEntry<float> sizeConfig;
        ConfigEntry<Color> zeroColor, midColor, targetColor, doubleTargetColor;

        private void Awake()
        {
            toggleKeyConfig = Config.Bind("General", "ToggleKey", KeyCode.F6, "The key used to toggle FPS showing.");
            alignmentConfig = Config.Bind("General", "TextAlignment", TextAlignmentOptions.TopRight, "The alignment of the text that shows your FPS.");
            sizeConfig = Config.Bind("General", "FontSize", 18f, "The text's font size.");
            zeroColor = Config.Bind("General", "ZeroColor", Color.red, "The color the text uses at 0 FPS.");
            midColor = Config.Bind("General", "MidColor", Color.yellow, "The color the text uses when the FPS is half the target framerate.");
            targetColor = Config.Bind("General", "TargetColor", Color.green, "The color the text uses at the same FPS as the target framerate.");
            doubleTargetColor = Config.Bind("General", "DoubleTargetColor", Color.blue, "The color the text uses at FPS that's double the target framerate.");

            GameObject canvasGO = new GameObject("FramerateCanvas");

            Canvas c = canvasGO.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = short.MaxValue; //assuming a typical game no other canvas has a value of this or higher

            CanvasScaler cs = canvasGO.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            canvasGO.AddComponent<GraphicRaycaster>();

            GameObject textGO = new GameObject("Text (TMP)");

            //anything but using an AssetBundle fr
            FpsShower fpsScript = textGO.AddComponent<FpsShower>();
            fpsScript.fontSize = sizeConfig.Value;
            fpsScript.zeroColor = zeroColor.Value;
            fpsScript.midColor = midColor.Value;
            fpsScript.targetColor = targetColor.Value;
            fpsScript.doubleTargetColor = doubleTargetColor.Value;
            fpsScript.toggleKey = toggleKeyConfig.Value;
            fpsScript.alignment = alignmentConfig.Value;

            textGO.transform.SetParent(canvasGO.transform);

            DontDestroyOnLoad(canvasGO);
        }
    }

    public class FpsShower : MonoBehaviour
    {
        TextMeshProUGUI text;
        float goodDelta;
        public float fontSize = 12f;
        public Color zeroColor, midColor, targetColor, doubleTargetColor;
        public KeyCode toggleKey;
        public TextAlignmentOptions alignment;

        void Update()
        {
            if(text == null)
            {
                text = gameObject.AddComponent<TextMeshProUGUI>(); //in my defense adding the component in Start() didn't work
                text.rectTransform.anchoredPosition = Vector2.zero;
                text.rectTransform.anchorMin = Vector2.zero;
                text.rectTransform.anchorMax = Vector2.one;
                text.rectTransform.pivot = Vector2.one * 0.5f;
                text.rectTransform.sizeDelta = Vector2.zero;
                text.raycastTarget = false;
                text.alignment = alignment;
                text.fontSize = fontSize;
                return;
            }

            if (Input.GetKeyDown(toggleKey))
                text.enabled = !text.enabled;

            text.text = (Mathf.Round(10f / Time.unscaledDeltaTime) * 0.1f).ToString("0.0", CultureInfo.InvariantCulture) + " FPS";

            goodDelta = 1f / (float)(Application.targetFrameRate <= 0 ? Screen.currentResolution.refreshRateRatio.value : Application.targetFrameRate);

            //added comments because i somehow messed up the first time
            if (Time.unscaledDeltaTime > goodDelta) //less fps than target
            {
                if (Time.unscaledDeltaTime > goodDelta * 2f) //less fps than half the target
                    text.color = Color.Lerp(zeroColor, midColor, goodDelta * 2f / Time.unscaledDeltaTime);
                else //fps more or equal to half the target
                    text.color = Color.Lerp(midColor, targetColor, goodDelta * 2f / Time.unscaledDeltaTime - 1f);
            }
            else //fps more or equal to target
                text.color = Color.Lerp(targetColor, doubleTargetColor, goodDelta / Time.unscaledDeltaTime - 1f);
        }
    }
}
