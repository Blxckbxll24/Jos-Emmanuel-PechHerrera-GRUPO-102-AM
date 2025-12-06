using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Transform cargo;
    [SerializeField] private Transform ship;
    [SerializeField] private Transform meta; 
    [SerializeField] private float distanciaMeta = 2f; 
    [SerializeField] private bool buscarAutomatico = true;
    
    [SerializeField] private float limiteInferiorY = -10f; 
    
    private bool _juegoTerminado = false;
    private NaveController _shipController;
    
    void Start()
    {
        if (buscarAutomatico)
        {
            BuscarReferencias();
        }
    }
    
    void Update()
    {
        if (_juegoTerminado) return;
        
        if (cargo != null)
        {
            if (cargo.position.y < Camera.main.transform.position.y + limiteInferiorY)
            {
                DefeatSequence();
            }
        }
        
        if (ship != null && cargo != null && meta != null)
        {
            float distanciaNaveAMeta = Vector2.Distance(ship.position, meta.position);
            float distanciaCargaAMeta = Vector2.Distance(cargo.position, meta.position);
            
            if (distanciaNaveAMeta <= distanciaMeta && distanciaCargaAMeta <= distanciaMeta)
            {
                VictorySequence();
            }
        }
    }
    
    private void BuscarReferencias()
    {
        _shipController = FindAnyObjectByType<NaveController>();
        if (_shipController != null)
        {
            ship = _shipController.transform;
        }
        
        GameObject cargoObj = GameObject.FindGameObjectWithTag("Cargo");
        if (cargoObj == null)
        {
            cargoObj = GameObject.Find("Carga");
        }
        if (cargoObj == null)
        {
            cargoObj = GameObject.Find("Esfera");
        }
        
        if (cargoObj != null)
        {
            cargo = cargoObj.transform;
        }
        
        GameObject metaObj = GameObject.FindGameObjectWithTag("Finish");
        if (metaObj == null)
        {
            metaObj = GameObject.Find("Meta");
        }
        
        if (metaObj != null)
        {
            meta = metaObj.transform;
        }
    }
    
    public async void DefeatSequence()
    {
        if (_juegoTerminado) return;
        
        _juegoTerminado = true;
        
        
        MostrarMensaje("¡HAS PERDIDO!", Color.red);
        

        if (_shipController != null)
        {
            _shipController.MarkAsDefeated();
        }
        

        await Awaitable.WaitForSecondsAsync(2f);
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private async void VictorySequence()
    {
        if (_juegoTerminado) return;
        
        _juegoTerminado = true;
        
        MostrarMensaje("¡VICTORIA! 🎉", Color.green);
        
        if (_shipController != null)
        {
            _shipController.MarkAsDefeated();
        }
        
        await Awaitable.WaitForSecondsAsync(3f);
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    

    public void FinalizarJuego(bool esVictoria)
    {
        if (esVictoria)
        {
            VictorySequence();
        }
        else
        {
            DefeatSequence();
        }
    }
    
    private void MostrarMensaje(string mensaje, Color color)
    {
        Debug.Log($"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{mensaje}</color>");
    }
}
