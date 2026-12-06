using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Common
{
    /// <summary>
    /// Shared uGUI styling helpers for applying 9-sliced theme sprites, fonts, button states, and close buttons.
    /// </summary>
    public static class UiStyleHelper
    {
        public static bool ShouldUseSliced(float left, float bottom, float right, float top)
        {
            return left > 0f || bottom > 0f || right > 0f || top > 0f;
        }

        public static bool ShouldUseSliced(Vector4 border)
        {
            return ShouldUseSliced(border.x, border.y, border.z, border.w);
        }

        public static void ApplySpriteOrFallback(
            Image image,
            Sprite sprite,
            Color spriteTint,
            Color fallbackColor,
            bool preserveAspectWhenSimple = false)
        {
            if (image == null)
            {
                return;
            }

            if (sprite != null)
            {
                image.sprite = sprite;
                bool sliced = ShouldUseSliced(sprite.border);
                image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
                image.pixelsPerUnitMultiplier = 1f;
                image.preserveAspect = !sliced && preserveAspectWhenSimple;
                image.color = spriteTint;
            }
            else
            {
                image.sprite = null;
                image.type = Image.Type.Simple;
                image.preserveAspect = false;
                image.color = fallbackColor;
            }
        }

        public static void ApplyFont(TextMeshProUGUI tmp, UiThemeSO theme)
        {
            if (tmp == null)
            {
                return;
            }

            TMP_FontAsset targetFont = theme != null && theme.Font != null
                ? theme.Font
                : TMP_Settings.defaultFontAsset;

            if (targetFont != null)
            {
                tmp.font = targetFont;
            }
        }

        public static void ConfigureButtonTransitions(Button button)
        {
            if (button == null)
            {
                return;
            }

            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.06f, 1.06f, 1.06f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.75f, 0.75f, 0.75f, 0.65f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
        }

        public static Button CreateCloseButton(
            Transform parent,
            UiThemeSO theme,
            Color fallbackBgColor,
            float width,
            float fontSize,
            Action onClick)
        {
            var go = new GameObject("CloseButton");
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();

            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.minWidth = width;

            Image bg = go.AddComponent<Image>();
            Sprite bgSprite = theme != null ? theme.ButtonSquareTintableSprite : null;
            Color tint = theme != null ? theme.DangerTint : fallbackBgColor;
            ApplySpriteOrFallback(bg, bgSprite, tint, fallbackBgColor);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = bg;
            ConfigureButtonTransitions(button);
            button.onClick.AddListener(() => onClick?.Invoke());

            Sprite closeIcon = theme != null ? theme.CloseIconSprite : null;
            if (closeIcon != null)
            {
                var iconGo = new GameObject("Icon");
                iconGo.transform.SetParent(go.transform, false);
                RectTransform iconRect = iconGo.AddComponent<RectTransform>();
                iconRect.anchorMin = Vector2.zero;
                iconRect.anchorMax = Vector2.one;
                iconRect.offsetMin = new Vector2(16f, 16f);
                iconRect.offsetMax = new Vector2(-16f, -16f);

                Image iconImg = iconGo.AddComponent<Image>();
                iconImg.sprite = closeIcon;
                iconImg.preserveAspect = true;
                iconImg.color = Color.white;
                iconImg.raycastTarget = false;
            }
            else
            {
                var labelGo = new GameObject("Label");
                labelGo.transform.SetParent(go.transform, false);
                RectTransform labelRect = labelGo.AddComponent<RectTransform>();
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.offsetMin = new Vector2(6f, 4f);
                labelRect.offsetMax = new Vector2(-6f, -4f);

                TextMeshProUGUI tmp = labelGo.AddComponent<TextMeshProUGUI>();
                ApplyFont(tmp, theme);
                tmp.text = "X";
                tmp.fontSize = fontSize;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Color.white;
                tmp.enableAutoSizing = false;
                tmp.overflowMode = TextOverflowModes.Ellipsis;
                tmp.raycastTarget = false;
            }

            return button;
        }
    }
}

