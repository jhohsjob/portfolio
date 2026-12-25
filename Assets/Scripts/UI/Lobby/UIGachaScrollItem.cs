using UnityEngine;
using UnityEngine.UI;


public class UIGachaScrollItem : InfiniteScrollItem
{
    [SerializeField]
    private Button _btn;

    private GameObject _scrollUI;

    private void Awake()
    {
        _btn.onClick.AddListener(OnClickItem);
    }

    public void SetUI(GameObject scroll)
    {
        if (scroll == null)
        {
            return;
        }

        // 내가 아직 소유한 UI만 숨긴다. 다른 아이템이 가져갔다면 건드리지 않는다.
        if (_scrollUI != null && _scrollUI != scroll && _scrollUI.transform.parent == _root)
        {
            _scrollUI.SetActive(false);
        }

        if (scroll.transform.parent != _root)
        {
            scroll.transform.SetParent(_root, false);
        }

        _scrollUI = scroll;
        _scrollUI.SetActive(true);
    }

    public void OnClickItem()
    {
        _scroll.MoveToIndex(index);
    }
}
