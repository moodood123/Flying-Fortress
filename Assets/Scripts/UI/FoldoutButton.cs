using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class FoldoutButton : MonoBehaviour
{
    [SerializeField] private RectTransform _primarySurface;
    [SerializeField] private RectTransform _foldoutGroup;
    
    private RectTransform _rt;

    private void Awake()
    {
        _rt = GetComponent<RectTransform>();
    }
    
    public void OnStartHover()
    {
        ShowFoldout();
    }

    public void OnEndHover()
    {
        HideFoldout();
    }
    
    private void HideFoldout()
    {
        _rt.sizeDelta = new Vector2(_rt.sizeDelta.x, _primarySurface.sizeDelta.y);
        _foldoutGroup.gameObject.SetActive(false);
    }

    private void ShowFoldout()
    {
        _rt.sizeDelta = new Vector2(_rt.sizeDelta.x, _foldoutGroup.sizeDelta.y + _primarySurface.sizeDelta.y);
        _foldoutGroup.gameObject.SetActive(true);
    }
}
