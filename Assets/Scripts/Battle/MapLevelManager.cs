using System;
using System.Collections.Generic;
using UnityEngine;


public class MapLevelManager : MonoBehaviour
{
    private IBattleState _battleState;

    private IReadOnlyList<MapPhase> _phases;
    private int _phaseIndex;
    private MapPhase _currentPhase;
    private float _spawnTime = 0f;

    private float _spawnTimer = 0f;
    private int _waveCount = 0;

    private Transform _mapOriginal;
    public Transform mapOriginal => _mapOriginal;

    public event Action<int> OnSpawn;
    public event Action<MapPhase> OnPhaseChanged;

    private int _totalWave; // 페이즈가 바뀌어도 초기화하지 않음
    private int _finalWave;

    void Update()
    {
        if (_battleState == null || _battleState.IsRunning() == false)
        {
            return;
        }

        _spawnTimer += Time.deltaTime;
        if (_spawnTimer < _spawnTime)
        {
            return;
        }

        _spawnTimer = 0f;

        // 소환 전에 "이제 N번째 웨이브 차례"라고 알림
        EventHelper.Send(EventName.WaveStarting, this, new WaveInfo(_totalWave + 1, _finalWave));

        // 여기서 클리어됐다면 소환하지 않음
        if (_battleState.IsRunning() == false)
        {
            return;
        }

        _totalWave++;
        OnSpawn?.Invoke(_currentPhase.spawnCount);
        CheckNextPhase();
    }

    public void Init(IBattleState battleState, Stage stage)

    {
        _battleState = battleState;

        _phases = stage.phases;
        _mapOriginal = stage.map;

        if (_phases == null || _phases.Count == 0)
        {
            Debug.LogError($"[MapLevelManager] '{stage.name}' 스테이지에 페이즈가 없습니다.");
            _battleState = null;
            return;
        }
        _finalWave = GetFinalWave();

        SetPhase(0);
    }

    private void CheckNextPhase()
    {
        _waveCount++;

        bool hasNext = _phaseIndex + 1 < _phases.Count;
        if (hasNext && _currentPhase.waveCount > 0 && _waveCount >= _currentPhase.waveCount)
        {
            SetPhase(_phaseIndex + 1);
        }
    }

    private void SetPhase(int index)
    {
        _phaseIndex = index;
        _currentPhase = _phases[index];
        _waveCount = 0;
        _spawnTime = _currentPhase.respawnTime;

        OnPhaseChanged?.Invoke(_currentPhase);
    }
    
    private int GetFinalWave()
    {
        int total = 0;
        foreach (var phase in _phases)
        {
            if (phase.waveCount <= 0) return 0; // 무한 페이즈
            total += phase.waveCount;
        }
        return total;
    }

#if DEBUG_MODE
    public string debugPhase => _phases == null ? "-" : $"{_phaseIndex + 1} / {_phases.Count}";

    public void DebugNextLevel()
    {
        if (_phases != null && _phaseIndex + 1 < _phases.Count)
        {
            SetPhase(_phaseIndex + 1);
        }
    }
#endif
}
