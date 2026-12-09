using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostStateMachine : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [Space]
    [SerializeField] private CharacterAttributes _ghostAttributes;
    [Space]
    [SerializeField] private SpiritGhostDeccelerationParameters _deccelerationParameters;
    [SerializeField] private SpiritGhostDashParameters _dashParameters;

    public CharacterAttributes GhostAttributes => _ghostAttributes;
    public SpiritGhostDeccelerationParameters DeccelerationParameters => _deccelerationParameters;
    public SpiritGhostDashParameters DashParameters => _dashParameters;

    public Rigidbody2D GhostRigidbody2D { get; private set; }
    public Transform GhostTransform => transform;
    public Transform PlayerTransform => _playerTransform;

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
