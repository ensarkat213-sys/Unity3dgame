using UnityEngine;

public class StateController : MonoBehaviour
{
    private PlayerState _currentPlayerState = PlayerState.Idle;

    private void Start()
    {
        ChangeState(PlayerState.Idle);
    }

    public void ChangeState(PlayerState newPlayerstate)
    {
        if (_currentPlayerState == newPlayerstate) { return; }
        _currentPlayerState = newPlayerstate;
    }

    public PlayerState GetCurrentState()
    {
        return _currentPlayerState;

    }
}
