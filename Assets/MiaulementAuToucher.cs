using UnityEngine;

public class MiaulementAuToucher : MonoBehaviour
{
    // Référence au fichier audio que vous allez glisser-déposer dans l'Inspecteur
    public AudioClip miaulementClip; 
    
    // Référence au composant Audio Source (sera automatiquement trouvé sur cet objet)
    private AudioSource audioSource; 

    // Nom du tag des contrôleurs VR (souvent "GameController" ou le tag de votre main)
    public string tagDuControleur = "PlayerHand"; 
    

    void Start()
    {
        // Récupère le composant AudioSource sur l'objet au démarrage
        audioSource = GetComponent<AudioSource>();
        
        // S'assure que le clip est affecté au composant (si on l'a laissé vide à l'étape 1)
        if (audioSource != null && miaulementClip != null)
        {
            audioSource.clip = miaulementClip;
        }
    }

    // Cette fonction est appelée lorsqu'un autre Collider entre dans le Collider Trigger du chat
    private void OnTriggerEnter(Collider other)
    {
        // 1. Vérifie si l'objet qui touche est bien un contrôleur (ou ce que vous définissez comme "main")
        if (other.CompareTag(tagDuControleur))
        {
            // 2. Vérifie si le son n'est pas déjà en cours de lecture
            if (audioSource != null && !audioSource.isPlaying)
            {
                // 3. Joue le son !
                audioSource.Play();
                
                // OPTIONNEL : Désactive le script pendant une courte période pour éviter le spam audio
                // StartCoroutine(DésactiverTemporairement()); 
            }
        }
    }
}