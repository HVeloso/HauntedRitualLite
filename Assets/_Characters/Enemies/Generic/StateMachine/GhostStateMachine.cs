using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostStateMachine : MonoBehaviour
{
    [SerializeField] private CharacterAttributes _ghostAttributes;
    [SerializeField] private Transform _target;

    public Rigidbody2D GhostRigidbody2D { get; private set; }
    public CharacterAttributes GhostAttributes => _ghostAttributes;
    public Transform GhostTransform => transform;
    public Transform TargetTransform => _target;

    private IGhostState _state;

    private void Awake()
    {
        GhostRigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        SetState(new GhostFollowBehaviour(this));
    }

    private void FixedUpdate()
    {
        _state.FixedUpdate();
    }

    public void SetState(IGhostState newState)
    {
        _state = newState;
    }
}
