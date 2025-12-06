using UnityEngine;

public class PlataformaMuerte : MonoBehaviour
{
    private CargoLifterGameManager _gameManager;
    
    void Start()
    {
        _gameManager = FindFirstObjectByType<CargoLifterGameManager>();
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Detectar Nave o Carga
        if (collision.gameObject.GetComponent<NaveController>() != null || 
            collision.gameObject.CompareTag("Cargo") || 
            collision.gameObject.name.Contains("Carga"))
        {
            if (_gameManager != null)
            {
                _gameManager.DefeatSequence();
            }
        }
    }
}