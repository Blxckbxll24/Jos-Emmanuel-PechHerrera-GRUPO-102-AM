using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class NaveController : MonoBehaviour
{
    public float thrustForce = 10f; 
    public float lateralForce = 8f;

    public Renderer thrusterRenderer; 
    public Color activeColor = Color.yellow; 
    private Color _defaultColor;

    private Rigidbody2D _rb;
    private float _steerDirection; 
    private bool _isThrusting = false;
    private bool _gameStarted = false; 

    private CargoLifterGameManager _gameManager; 
    private bool _isDefeated = false;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
     
        if (thrusterRenderer != null)
        {
            _defaultColor = thrusterRenderer.material.color;
        }
        
        _rb.gravityScale = 0f;
        _rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _rb.bodyType = RigidbodyType2D.Dynamic;
        _rb.simulated = true;
    }
    
    void Start()
    {
       
        _gameManager = Object.FindFirstObjectByType<CargoLifterGameManager>();
    }

    void FixedUpdate()
    {
        if (!_gameStarted || _isDefeated) return;

      
        if (_steerDirection != 0)
        {
            Debug.Log($"Aplicando fuerza lateral: {_steerDirection}");
            _rb.AddForce(Vector2.right * _steerDirection * lateralForce, ForceMode2D.Force);
        }
        
        if (_isThrusting)
        {
            Debug.Log($"Aplicando thrust: {thrustForce}");
            _rb.AddForce(Vector2.up * thrustForce, ForceMode2D.Force);
        }
        if (transform.position.y < Camera.main.transform.position.y - 10f)
        {
            if (_gameManager != null) _gameManager.DefeatSequence();
        }
    }


    public void OnThrust(InputAction.CallbackContext context)
    {
        Debug.Log($"OnThrust llamado: started={context.started}, canceled={context.canceled}");
        
        if (_isDefeated) return;

        if (!_gameStarted)
        {
            Debug.Log("Iniciando juego con Thrust");
            StartGame();
        }

        if (context.started)
        {
            Debug.Log("Thrust INICIADO");
            _isThrusting = true;
            ApplyThrusterFeedback(true);
        }
        else if (context.canceled)
        {
            Debug.Log("Thrust CANCELADO");
            _isThrusting = false;
            ApplyThrusterFeedback(false);
        }
    }

    public void OnSteer(InputAction.CallbackContext context)
    {
        if (_isDefeated) return;
        
        _steerDirection = context.ReadValue<float>();

        if (!_gameStarted && _steerDirection != 0 && (context.started || context.performed))
        {
            StartGame();
        }
    }

    private void StartGame()
    {
        Debug.Log("StartGame() - Activando gravedad y juego");
        _gameStarted = true;
        
     
        _rb.constraints = RigidbodyConstraints2D.None;
        _rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        _rb.gravityScale = 1f; 
        _rb.linearDamping = 5f;
        Debug.Log($"Gravedad activada: {_rb.gravityScale}, LinearDamping: {_rb.linearDamping}");
    }

    private void ApplyThrusterFeedback(bool isActive)
    {
        if (thrusterRenderer != null)
        {
            thrusterRenderer.material.color = isActive ? activeColor : _defaultColor;
        }
    }

    public void MarkAsDefeated()
    {
        _isDefeated = true;
        _rb.linearVelocity = Vector2.zero; 
        _rb.angularVelocity = 0;
        _ = ReloadSceneAsync();
    }

    private async Awaitable ReloadSceneAsync()
    {
        await Awaitable.WaitForSecondsAsync(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}