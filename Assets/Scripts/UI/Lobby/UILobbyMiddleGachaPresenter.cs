using System;
using System.Collections.Generic;
using UnityEngine;


public class UILobbyMiddleGachaPresenter : UILobbyMiddlePresenter<UILobbyMiddleGacha>
{
    private GachaCatalog _gachaCatalog;
    private GachaService _gachaService;
    private IPopupService _popupService;
    private IReadOnlyList<Gacha> _gachas;

    private bool _isDrawing;

    public UILobbyMiddleGachaPresenter(UILobbyMiddleGacha view, UILobbyPresenter.Deps deps) : base(view, deps)
    {
        _gachaCatalog = deps.gachaCatalog;
        _gachaService = deps.gachaService;
        _popupService = deps.popupService;
        _gachas = _gachaCatalog.list;
    }

    protected override void Bind()
    {
        _view.onGetGachaData = (index) => _gachas[index];
        _view.onGachaSelected = OnGachaSelected;
        _view.onGetItemCount = () => _gachas?.Count ?? 0;

        _view.onGacha += OnClickGacha;
    }

    protected override void Unbind()
    {
        _view.onGetGachaData = null;
        _view.onGachaSelected = null;
        _view.onGetItemCount = null;

        _view.onGacha -= OnClickGacha;
    }

    public override void Initialize()
    {
        _deps.assetService.LoadPrefab("GachaScrollItem", prefab =>
        {
            _view.SetupGachaScroll(prefab);
        });
    }

    private void OnGachaSelected(int index)
    {
        if (index < 0 || index >= _gachas.Count)
        {
            return;
        }

        _view.UpdateMainLayer(_gachas[index].id, _gachas[index].mainUI);
    }

    private async void OnClickGacha(int count)
    {
        if (_isDrawing == true)
        {
            return;
        }

        int index = _view.listIndex;
        if (index < 0 || index >= _gachas.Count)
        {
            return;
        }

        _isDrawing = true;

        try
        {
            int id = _gachas[index].id;
            var resultData = await _deps.gachaService.GachaAsync(id, count);

            if (resultData.result == ResultCode.Success)
            {
                UIGachaResultPopupData data = new UIGachaResultPopupData(id, resultData.rewards);
                _popupService.ShowPopup<UIGachaResultPopup>(
                    address: PopupName.UIGachaResultPopup,
                    data: data,
                    dependencies: new UIGachaResultPopupDependencies
                    {
                        mercenaryCatalog = _deps.mercenaryCatalog,
                        gachaService = _gachaService
                    });
            }
            else
            {
                _popupService.ShowCommonPopup(LocalizationHelper.GetCommonString("notice"),
                                              LocalizationHelper.GetErrorCodeString(resultData.result.ToString()));
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            _isDrawing = false;
        }
    }
}
