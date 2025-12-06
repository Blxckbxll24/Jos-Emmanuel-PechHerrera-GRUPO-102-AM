using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks; // Necesario para Awaitable

public class CargoLifterGameManager : MonoBehaviour
{
    [SerializeField] private NaveController ship;
    [SerializeField] private Transform cargo;
    [SerializeField] private Transform meta;
    
    [SerializeField] private GameObject panelVictoria; 
    [SerializeField] private GameObject panelDerrota; 
    

    [SerializeField] private float distanciaParaGanar = 2.0f; 
    [SerializeField] private float tiempoEsperaReinicio = 3.0f;

    private bool _juegoTerminado = false;

    void Start()
    {
        if (ship == null) ship = FindFirstObjectByType<NaveController>();
        
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
    }

    void Update()
    {
        if (_juegoTerminado) return;
        if (cargo != null)
        {
            if (cargo.position.y < Camera.main.transform.position.y - 10f)
            {
                DefeatSequence();
            }
        }

        if (ship != null && cargo != null && meta != null)
        {
            float distNave = Vector2.Distance(ship.transform.position, meta.position);
            float distCarga = Vector2.Distance(cargo.position, meta.position);

            if (distNave <= distanciaParaGanar && distCarga <= distanciaParaGanar)
            {
                VictorySequence();
            }
        }
    }

    public async void DefeatSequence()
    {
        if (_juegoTerminado) return;
        _juegoTerminado = true;

        if (ship != null) ship.MarkAsDefeated();

        if (panelDerrota != null) panelDerrota.SetActive(true);

        await Awaitable.WaitForSecondsAsync(tiempoEsperaReinicio);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public async void VictorySequence()
    {
        if (_juegoTerminado) return;
        _juegoTerminado = true;


        if (ship != null) ship.MarkAsDefeated();

        if (panelVictoria != null) panelVictoria.SetActive(true);

        await Awaitable.WaitForSecondsAsync(tiempoEsperaReinicio);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}