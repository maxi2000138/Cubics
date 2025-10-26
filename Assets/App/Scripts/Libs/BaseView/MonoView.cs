using UnityEngine;

namespace App.Scripts.Libs.BaseView
{
  public class MonoView : MonoBehaviour
  {
    private RectTransform _rectTransform;
    public RectTransform rectTransform
    {
      get
      {
        if (_rectTransform == null)
          _rectTransform = GetComponent<RectTransform>();
        return _rectTransform;
      }
    }
    
    public Vector3 localPosition
    {
      get => transform.localPosition;
      set => transform.localPosition = value;
    }

    public Vector3 localScale
    {
      get => transform.localScale;

      set => transform.localScale = value;
    }

    public void SetParent(Transform container)
    {
      transform.SetParent(container, false);
    }

    public virtual void Remove()
    {
      Destroy(gameObject);
    }
  }
}