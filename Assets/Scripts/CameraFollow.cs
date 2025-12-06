using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; 
    [SerializeField] private float smoothSpeed = 0.125f;
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);
    [SerializeField] private bool buscarNaveAutomatico = true;
    [SerializeField] private bool mostrarDebug = false;
    
    [Header("Altura de Cámara")]
    [SerializeField] private bool alturaFija = true; 
    [SerializeField] private float fixedCameraY = 5f; 
    
    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        BuscarNave();
    }
    
    void LateUpdate()
    {
        if (target == null && buscarNaveAutomatico)
        {
            BuscarNave();
            return;
        }
        
        if (target != null)
        {
            Vector3 posicionDeseada;
            
            if (alturaFija)
            {
                posicionDeseada = new Vector3(target.position.x, fixedCameraY, offset.z);
            }
            else
            {

                posicionDeseada = target.position + offset;
            }
            
            Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, smoothSpeed);
            
            if (alturaFija)
            {
                posicionSuavizada.y = fixedCameraY;
            }
            
            posicionSuavizada.z = offset.z;
            transform.position = posicionSuavizada;
        }

    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {

        
        Invoke("BuscarNave", 0.1f);
    }
    
    private void BuscarNave()
    {
        NaveController naveScript = FindAnyObjectByType<NaveController>();
        
        if (naveScript != null)
        {
            target = naveScript.transform;
            
            
            Vector3 posicionInicial = alturaFija 
                ? new Vector3(target.position.x, fixedCameraY, offset.z)
                : target.position + offset;
            transform.position = posicionInicial;
        }
        else
        {
            target = null;
        }
    }
    
    public void AsignarObjetivo(Transform nuevoObjetivo)
    {
        target = nuevoObjetivo;
        

    }
    
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
