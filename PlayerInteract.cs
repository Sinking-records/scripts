using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    [Tooltip("Kuinka pitkälle pelaaja ylettyy koskemaan esineisiin.")]
    [SerializeField] private float interactionDistance = 3f;

    [Tooltip("Säteen paksuus/säde. Mitä suurempi arvo, sitä helpompi kohteisiin on osua (kokeile 0.1 - 0.3).")]
    [SerializeField] private float interactionRadius = 0.2f;

    [Tooltip("Valitse mitkä Layerit voivat ottaa osumia (aseta esim. 'Everything' tai luo oma 'Interactable' layer).")]
    [SerializeField] private LayerMask interactableLayer = ~0; // ~0 tarkoittaa oletuksena 'Everything'

    private Camera playerCamera;
    private PlayerUi playerUi;
    private InputManager inputManager;
    
    // Pidetään muistissa kohde, jota katsottiin viime framessa suorituskyvyn parantamiseksi
    private Interactable _currentInteractable;

    void Start()
    {
        // Haetaan kamerakomponentti PlayerLook-skriptistä, tai varmuuden vuoksi pääkamera jos se puuttuu
        PlayerLook playerLook = GetComponent<PlayerLook>();
        playerCamera = playerLook != null ? playerLook.cam : Camera.main;
        
        playerUi = GetComponent<PlayerUi>();
        inputManager = GetComponent<InputManager>();
    }

    void Update()
    {
        CheckForInteractable();
        HandleInteractionInput();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        
        // Piirretään punainen apuviiva Scene-näkymään editorissa
        Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.red);
        
        // Käytetään paksua SphereCastia tavallisen ohuen Raycastin sijaan
        if (Physics.SphereCast(ray.origin, interactionRadius, ray.direction, out RaycastHit hit, interactionDistance, interactableLayer))
        {
            // Haetaan Interactable-komponentti osutusta kohteesta
            Interactable interactable = hit.collider.GetComponent<Interactable>();

            if (interactable != null)
            {
                // Päivitetään UI-teksti VAIN silloin, kun katsottava kohde oikeasti vaihtuu
                if (interactable != _currentInteractable)
                {
                    _currentInteractable = interactable;
                    playerUi.UpdateText(_currentInteractable.interactionPrompt);
                }
                return; // Kohde löytyi ja käsiteltiin, poistutaan metodista
            }
        }

        // Jos säde ei osunut mihinkään tai kohteessa ei ollut Interactable-skriptiä
        if (_currentInteractable != null)
        {
            _currentInteractable = null;
            playerUi.UpdateText(""); // Tyhjennetään UI-teksti vain kerran, kun katse siirtyy pois
        }
    }

    private void HandleInteractionInput()
    {
        // Jos emme parhaillaan katso mitään interactable-kohdetta, ei kuunnella näppäintä
        if (_currentInteractable == null) return;

        // Kun painetaan E-näppäintä, suoritetaan kohteen toiminnallisuus
        if (Input.GetKeyDown(KeyCode.E))
        {
            _currentInteractable.BaseInteract();
        }
    }
}
