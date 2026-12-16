using UnityEngine;
using Reflex.Attributes;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CharacterAttributes))]
public class StalkerStateMachine : MonoBehaviour
{
    [Header("State Parameters")]
    [SerializeField] private SpiritAccelerationParameters _accelerationParameters;
    [SerializeField] private StalkerPredictionParameters _predictionParameters;
    [SerializeField] private StalkerChasingParameters _chasingParameters;
    [SerializeField] private StalkerDashParameters _dashParameters;
    [SerializeField] private StalkerRunningAwayParameters _runningAwayParameters;

    // Attributes
    private CharacterAttributes _ghostAttributes;

    // Properties
    public CharacterAttributes GhostAttributes => _ghostAttributes;
    public StalkerPredictionParameters PredictionParameters => _predictionParameters;
    public StalkerChasingParameters ChasingParameters => _chasingParameters;
    public StalkerDashParameters DashParameters => _dashParameters;
    public StalkerRunningAwayParameters RunningAwayParameters => _runningAwayParameters;
    public SpiritAccelerationParameters AccelerationParameters => _accelerationParameters;

    public Rigidbody2D GhostRigidbody2D { get; private set; }
    public Transform GhostTransform => transform;
    public Transform PlayerTransform => _playerTransform;

    public GhostPhysicsHandler PhysicsHandler { get; private set; }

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
        SetState(new StalkerPredictChasingState(this));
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
