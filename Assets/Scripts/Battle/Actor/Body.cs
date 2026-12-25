using System;
using UnityEngine;


public class Body : MonoBehaviour
{
    private ActorBase _actor;
    public ActorBase actor => _actor;

    private Renderer _renderer;
    public Renderer mainRenderer => _renderer;

    private SpriteRenderer _sprite;
    private ParticleSystem _particle;
    private ParticleSystem.EmissionModule _emission;

    /// <summary> true인 경우에만 겹쳐 있는 동안(Stay) 이벤트를 전달한다 </summary>
    [HideInInspector]
    public bool receiveStay;

    public event Action<Body> OnTriggerEntered;
    public event Action<Body> OnTriggerStayed;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _sprite = GetComponent<SpriteRenderer>();
        _particle = GetComponent<ParticleSystem>();
        if (_particle != null)
        {
            _emission = _particle.emission;
        }
    }

    public  void Init(ActorBase actor)
    {
        _actor = actor;

        SetVisible(false);
    }

    public void Enter(int sortingOrder)
    {
        if (_renderer != null)
        {
            _renderer.sortingOrder = sortingOrder;
        }
    }

    public void Die()
    {
        SetVisible(false);
    }

    public void FlipX(float dirX)
    {
        bool shouldFlip = dirX < 0f;
        if (_sprite != null && _sprite.flipX != shouldFlip)
        {
            _sprite.flipX = shouldFlip;
        }
    }

    public void SetVisible(bool isVisible)
    {
        if (_particle != null)
        {
            _emission.enabled = isVisible;
            if (isVisible == true)
            {
                _particle.Play();
            }
            else
            {
                _particle.Pause();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_actor == null)
        {
            return;
        }

        if (other.TryGetComponent(out Body body) && body.actor != null)
        {
            OnTriggerEntered?.Invoke(body);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (receiveStay == false || _actor == null)
        {
            return;
        }

        if (other.TryGetComponent(out Body body) && body.actor != null)
        {
            OnTriggerStayed?.Invoke(body);
        }
    }
}
