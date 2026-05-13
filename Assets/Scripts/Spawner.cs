using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Listas de Prefabs (Arrastra aquí)")]
    public GameObject[] prefabsNormales;
    public GameObject[] prefabsMalos;
    public GameObject[] prefabsVida;

    [Header("Físicas de Lanzamiento")]
    public float fuerzaMinimaArriba = 12f;
    public float fuerzaMaximaArriba = 16f; 
    public float fuerzaLateral = 2f; 

    [Header("Configuración de Dificultad")]
    public float tiempoBaseSpawns = 2f; 
    public float probabilidadVida = 5f; 
    public float probabilidadMaloBase = 15f; 
    
    public GameManager gameManager; 
    private float tiempoSiguienteSpawn;

    void Update()
    {
        if (gameManager == null || !gameManager.isGameActive) return;

        int nivel = gameManager.score / 50;
        float tiempoActualSpawns = Mathf.Max(0.6f, tiempoBaseSpawns - (nivel * 0.25f));

        if (Time.time >= tiempoSiguienteSpawn)
        {
            LanzarObjetoSegunProbabilidad(nivel);
            tiempoSiguienteSpawn = Time.time + tiempoActualSpawns;
        }
    }

    void LanzarObjetoSegunProbabilidad(int nivel)
    {
        float probMaloActual = Mathf.Min(45f, probabilidadMaloBase + (nivel * 10f));
        float dado = Random.Range(0f, 100f);
        GameObject prefabElegido = null;

        if (dado < probabilidadVida && prefabsVida.Length > 0)
        {
            prefabElegido = prefabsVida[Random.Range(0, prefabsVida.Length)];
        }
        else if (dado < (probabilidadVida + probMaloActual) && prefabsMalos.Length > 0)
        {
            prefabElegido = prefabsMalos[Random.Range(0, prefabsMalos.Length)];
        }
        else if (prefabsNormales.Length > 0)
        {
            prefabElegido = prefabsNormales[Random.Range(0, prefabsNormales.Length)];
        }

        if (prefabElegido != null)
        {
            GameObject objeto = Instantiate(prefabElegido, transform.position, Quaternion.identity);
            Rigidbody rb = objeto.GetComponent<Rigidbody>();
            
            if (rb != null)
            {
                float fuerzaY = Random.Range(fuerzaMinimaArriba, fuerzaMaximaArriba);
                float fuerzaX = Random.Range(-fuerzaLateral, fuerzaLateral);
                rb.AddForce(new Vector3(fuerzaX, fuerzaY, 0), ForceMode.Impulse);
                rb.AddTorque(new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f)));
            }
        }
    }
}