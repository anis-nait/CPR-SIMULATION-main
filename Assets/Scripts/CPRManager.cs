using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CPRManager : MonoBehaviour
{
    [Header("Paramètres CPR")]
    public int targetBPM = 100; // Rythme idéal (100-120 bpm)
    public float tolerance = 15f; // Marge d'erreur
    public int maxPressions = 30;
    
    [Header("Références UI")]
    public Slider rythmGauge; // Jauge qui vacille
    public TextMeshProUGUI counterText;
    public Image fillImage; // Pour changer la couleur de la jauge (Vert/Rouge)

    [Header("Animation")]
    public Animator patientAnimator;
    public string compressionTriggerName = "Compress";

    [Header("Détection VR")]
    public Transform leftHand; // Référence à la main gauche du XR Rig
    public Transform rightHand; // Référence à la main droite
    public float compressionThreshold = 0.05f; // Distance en mètres pour valider un appui (5cm)

    private int currentPressions = 0;
    private float lastPressTime = 0f;
    private bool isPressed = false;
    private float startY; // Hauteur initiale du torse

    void Start()
    {
        startY = transform.position.y;
        UpdateUI();
        
        // Initialiser la jauge au milieu
        if(rythmGauge) rythmGauge.value = 0.5f; 
    }

    void Update()
    {
        // 1. Détection de la main la plus proche dans la zone
        // (Simplifié: on vérifie si une main descend sous le seuil)
        CheckHandInput(leftHand);
        CheckHandInput(rightHand);

        // 2. Faire redescendre la jauge doucement vers 0 si on arrête
        if(rythmGauge)
            rythmGauge.value = Mathf.Lerp(rythmGauge.value, 0, Time.deltaTime * 0.5f);
    }

    void CheckHandInput(Transform hand)
    {
        if (hand == null) return;

        // Calculer la distance verticale relative
        float distance = startY - hand.position.y;

        // Si la main descend assez bas et qu'on n'a pas déjà validé cet appui
        if (distance >= compressionThreshold && !isPressed)
        {
            RegisterCompression();
            isPressed = true; // Verrouiller pour empêcher le "spam" sur une seule descente
        }
        // Reset quand la main remonte
        else if (distance < compressionThreshold * 0.5f)
        {
            isPressed = false;
        }
    }

    void RegisterCompression()
    {
        if (currentPressions >= maxPressions) return;

        // 1. Incrémenter compteur
        currentPressions++;
        
        // 2. Jouer l'animation
        if (patientAnimator) patientAnimator.SetTrigger(compressionTriggerName);

        // 3. Calcul du Rythme
        float timeDiff = Time.time - lastPressTime;
        lastPressTime = Time.time;

        float currentBPM = 60f / timeDiff;

        // 4. Feedback Rythme (UI)
        EvaluateRhythm(currentBPM);

        UpdateUI();
    }

    void EvaluateRhythm(float bpm)
    {
        // Logique simple pour la jauge : 
        // 0.5 = Parfait. < 0.5 = Trop lent. > 0.5 = Trop rapide.
        
        float deviation = bpm - targetBPM;
        
        // Mapping du BPM sur la valeur du slider (0 à 1)
        // Si BPM == 100, val = 0.5. Si 140, val vers 1. Si 60, val vers 0.
        float sliderValue = 0.5f + (deviation / 100f); 
        rythmGauge.value = Mathf.Clamp01(sliderValue);

        // Feedback Couleur
        bool isGoodRhythm = Mathf.Abs(deviation) <= tolerance;
        if (fillImage) fillImage.color = isGoodRhythm ? Color.green : Color.red;
    }

    void UpdateUI()
    {
        if (counterText) counterText.text = $"{currentPressions} / {maxPressions}";
    }
}
