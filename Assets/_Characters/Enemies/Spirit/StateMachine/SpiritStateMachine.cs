using Reflex.Attributes;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CharacterAttributes))]
public class SpiritStateMachine : MonoBehaviour
{
    [Header("State Parameters")]
    [SerializeField] private SpiritAccelerationParameters _accelerationParameters;
    [SerializeField] private SpiritDashParameters _dashParameters;
    [SerializeField] private SpiritIdleParameters _deccelerationParameters;
    
    // Attributes
    private CharacterAttributes _ghostAttributes;

    // Properties
    public SpiritAccelerationParameters AccelerationParameters => _accelerationParameters;
    public SpiritIdleParameters DeccelerationParameters => _deccelerationParameters;
    public SpiritDashParameters DashParameters => _dashParameters;

    public CharacterAttributes GhostAttributes => _ghostAttributes;

    public GhostPhysicsHandler PhysicsHandler { get; private set; }
    public Rigidbody2D GhostRigidbody2D { get; private set; }
    public Transform GhostTransform => transform;
    public Transform PlayerTransform => _playerTransform;

    // States
    private IGhostState _state;

    // Dependency Injection
    [Inject] private IPlayerReferenceManager _referenceManager;
    private Transform _playerTransform;

    // MonoBehaviour
    private void Awake()
    {
        GhostRigidbody2D = GetComponent<Rigidbody2D>();
        _ghostAttributes = GetComponent<CharacterAttributes>();
        _playerTransform = _referenceManager.GetTransform();

        PhysicsHandler = new(GhostRigidbody2D, _playerTransform);
    }

    private void Start()
    {
        SetState(new SpiritChasingState(this));
    }

    private void FixedUpdate()
    {
        _state.FixedUpdate();
    }

    // State Functions
    public void SetState(IGhostState newState)
    {
        _state = newState;
    }
}
