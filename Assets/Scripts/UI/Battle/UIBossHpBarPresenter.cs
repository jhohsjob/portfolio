using System;


/// <summary> 보스 소환 이벤트를 받아 체력바를 표시하고, 체력 변화와 사망을 반영한다 </summary>
public class UIBossHpBarPresenter : IDisposable
{
    private readonly UIBossHpBar _view;

    private Enemy _boss;

    public UIBossHpBarPresenter(UIBossHpBar view)
    {
        _view = view;

        if (_view == null)
        {
            return;
        }

        EventHelper.AddEventListener(EventName.BossSpawned, OnBossSpawned);
        EventHelper.AddEventListener(EventName.BattleStatus, OnBattleStatus);
    }

    public void Dispose()
    {
        if (_view != null)
        {
            EventHelper.RemoveEventListener(EventName.BossSpawned, OnBossSpawned);
            EventHelper.RemoveEventListener(EventName.BattleStatus, OnBattleStatus);
        }

        Detach();
    }

    private void OnBossSpawned(object sender, object data)
    {
        if (data is not Enemy enemy)
        {
            return;
        }

        Detach();

        _boss = enemy;
        _boss.onHpChanged += OnHpChanged;
        _boss.onDeath += OnBossDeath;

        _view.Show(enemy.roleName, enemy.GetHpData());
    }

    private void OnHpChanged(ChangeHpData data)
    {
        _view.SetHp(data);
    }

    private void OnBossDeath(Enemy enemy)
    {
        Detach();
        _view.Hide();
    }

    // 전투가 끝나면 보스가 살아 있어도 체력바를 숨긴다
    private void OnBattleStatus(object sender, object data)
    {
        if (data is BattleStatus status && (status == BattleStatus.Win || status == BattleStatus.Lose))
        {
            Detach();
            _view.Hide();
        }
    }

    private void Detach()
    {
        if (_boss == null)
        {
            return;
        }

        _boss.onHpChanged -= OnHpChanged;
        _boss.onDeath -= OnBossDeath;
        _boss = null;
    }
}
