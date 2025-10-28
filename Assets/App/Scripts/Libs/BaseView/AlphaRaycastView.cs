using System;
using UnityEngine;
using UnityEngine.UI;

namespace App.Scripts.Libs.BaseView
{
  [RequireComponent(typeof(Image))]
  public class AlphaRaycastView : MonoView, ICanvasRaycastFilter
  {
    [SerializeField] [Range(0, 1)] private float _alphaThreshold = 0.1f;
    [SerializeField] private Image _image;

    private RectTransform _rectTransform;

    private void Awake()
    {
      _rectTransform = (RectTransform)transform;
    }

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
      if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _rectTransform, screenPoint, eventCamera, out var localPoint) ==
          false)
        return false;

      var uv = GetNormalizedUV(localPoint);
      var texCoord = GetTextureCoordinate(uv);

      if (IsInsideTexture(texCoord) == false)
        return false;

      var pixelAlpha = _image.sprite.texture.GetPixel(texCoord.x, texCoord.y).a;
      return pixelAlpha >= _alphaThreshold;
    }

    private Vector2 GetNormalizedUV(Vector2 localPoint)
    {
      var rect = _rectTransform.rect;
      return new Vector2(
        Mathf.InverseLerp(rect.xMin, rect.xMax, localPoint.x),
        Mathf.InverseLerp(rect.yMin, rect.yMax, localPoint.y)
      );
    }

    private Vector2Int GetTextureCoordinate(Vector2 uv)
    {
      var spriteRect = _image.sprite.textureRect;
      var x = Mathf.FloorToInt(spriteRect.x + spriteRect.width * uv.x);
      var y = Mathf.FloorToInt(spriteRect.y + spriteRect.height * uv.y);
      return new Vector2Int(x, y);
    }

    private bool IsInsideTexture(Vector2Int texCoord) => texCoord.x >= 0 &&
                                                         texCoord.x < _image.sprite.texture.width &&
                                                         texCoord.y >= 0 &&
                                                         texCoord.y < _image.sprite.texture.height;
  }
}