using UnityEngine;
using UnityEngine.EventSystems; 

public class ObjetoClickeable : MonoBehaviour, IPointerDownHandler 
{
    public enum TipoObjeto { Normal, TrampaMala, VidaExtra }
    
    [Header("Configuración del Objeto")]
    public TipoObjeto tipoDeObjeto = TipoObjeto.Normal;
    public AudioClip sonidoPersonalizado; 

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (gameManager != null && gameManager.isGameActive)
        {
            switch (tipoDeObjeto)
            {
                case TipoObjeto.Normal:
                    gameManager.SumarPuntos(10); 
                    break;
                case TipoObjeto.TrampaMala:
                    gameManager.RestarVida(); 
                    break;
                case TipoObjeto.VidaExtra:
                    gameManager.SumarVida(); 
                    break;
            }
            
            AudioClip sonidoAJugar = sonidoPersonalizado;
            if (sonidoAJugar == null) sonidoAJugar = gameManager.clickObjetoSFX;
            gameManager.ReproducirSonido(sonidoAJugar);
        }
        
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Limite"))
        {
            if (gameManager != null && gameManager.isGameActive)
            {
                
                if (tipoDeObjeto == TipoObjeto.Normal)
                {
                    gameManager.RestarVida(); 
                }
            }
            Destroy(gameObject);
        }
    }
}