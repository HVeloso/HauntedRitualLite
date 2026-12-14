using UnityEngine;

public class PlayerInputManager : MonoBehaviour, IPlayerInputManager
{
    private PlayerInputActions _playerInputs;

    public PlayerInputActions PlayerInputs
    {
        get
        {
            if (_playerInputs == null)
            {
                _playerInputs = new();
                _playerInputs.Enable();
            }

            return _playerInputs;
        }
    }
}
