using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostStateMachine : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [Space]
    [SerializeField] private CharacterAttributes _ghostAttributes;
    [Space]
    [SerializeField] private SpiritAccelerationParameters _accelerationParameters;
    [SerializeField] private SpiritIdleParameters _deccelerationParameters;
    [SerializeField] private SpiritDashParameters _dashParameters;

    public CharacterAttributes GhostAttributes => _ghostAttributes;
    public SpiritAccelerationParameters AccelerationParameters => _accelerationParameters;
    public SpiritIdleParameters DeccelerationParameters => _deccelerationParameters;
    public SpiritDashParameters DashParameters => _dashParameters;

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
        SetState(new SpiritChasingBehaviour(this));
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
