using UnityEngine;
using UnityEngine.InputSystem;

public class WalkingEffectsManager : MonoBehaviour
{
    public AudioSource audioSourceWalk;
    public AudioSource audioSourceRun;
    private PlayerInput _playerInputComponent;
    private PlayerInput _playerInput;
    private InputAction _move;
    private InputAction _run;
    private bool _toucheMoveHasBeenPressed;
    
    private bool _toucheMovePressed;
    private bool _toucheRunHasBeenPressed;

    private bool _isRunning;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _isRunning = false;
        _toucheRunHasBeenPressed = false;
        _toucheMoveHasBeenPressed = false;
        if (!_playerInputComponent)
        {
            _playerInputComponent = FindFirstObjectByType<PlayerInput>();
        }
        if (_playerInputComponent)
        {
            _move = _playerInputComponent.actions.FindAction("Move");
            if (_move == null){
                Debug.Log("l'action Move n'existe pas");
            }
            _run = _playerInputComponent.actions.FindAction("Sprint");
            if (_run == null){
                Debug.Log("l'action Sprint n'existe pas");
            }
        }

        //StartCoroutine(PlayFootSteps());
    }

    void Update()
    {
        if (_move.IsPressed())
        {
            Debug.Log("Mouvement");
            TriggerStepsChecker();
        }
        else
        {
            _toucheMoveHasBeenPressed = false;
            audioSourceWalk.Stop();
        }
        if (_run.IsPressed())
        {
            RunPressed();
        }
        else
        {
            _toucheRunHasBeenPressed = false;
            _isRunning = false;
            audioSourceRun.Stop();
        }
    }

    private void TriggerStepsChecker()
    {
        if (!_toucheMoveHasBeenPressed && !_toucheRunHasBeenPressed)
        {
            _toucheMoveHasBeenPressed = true;
            audioSourceWalk.Play();
        }
        if (_toucheRunHasBeenPressed && _toucheMoveHasBeenPressed && !_isRunning)
        {
            audioSourceWalk.Stop();
            audioSourceRun.Play();
            _isRunning = true;
            _toucheMoveHasBeenPressed = false;
        }
    }

    private void RunPressed()
    {
        if (_toucheRunHasBeenPressed == false)
        {
            _toucheRunHasBeenPressed = true;
        }
    }
}
