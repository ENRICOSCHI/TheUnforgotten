using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMoveSketeton : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public Animator anim;
    public float velocitaMovimento =.2f;
    [SerializeField] private float puntoRitorno = 0.10000032f;

    private Vector3 destinazione;
    private bool staAndandoAPuntoA = false;
    private SpriteRenderer spriteRenderer;
    Vector3 direzione;

    //FightZone 
    [Header("FightZone")]
    public GameObject FightZoneFront;
    public GameObject FightZoneBack;
    private bool IsInside = false;
    public FightZoneFront FightZoneFrontReference;
    public FightZoneBack FightZoneBackRefence;

    //zona attacco
    [Header("Zona attacco")]
    public GameObject AttackChecker;
    [SerializeField] private float xOffset = 1.0f; // Imposta il valore appropriato per l'offset
    public BoxCollider2D boxCollider2D; // Riferimento al BoxCollider2D che vuoi controllare
    public Transform playerTransform; // Riferimento al Transform del giocatore

    //vita giocatore
    [Header("Vita giocatore")]
    public PlayerLife VitaGiocatore;
    public bool isDead = false;

    //vita Scheletro & //danni scheletro (per animazione)
    [Header("Vita Scheletro && danni scheletro")]
    public EnemyLife vitaScheletro;
    [SerializeField] private int danno = 2;

    //Reference slime data 
    public EnemySaveDataSkeletonData EnemyDataSave;

    private GameObject spriteGameObject;


    //stato di animazione
    private enum MovementState { idle, moving , attack,death,hurt }


    private void Start()
    {
        destinazione = puntoB.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        AttackChecker.SetActive(false);
        spriteGameObject = spriteRenderer.gameObject;
        EnemyDataSave.LoadEnemiesSkeleton();
        if (isDead)
        {
            spriteGameObject.SetActive(false);
        }
        else
            spriteGameObject.SetActive(true);
    }

    private void Update()
    {
        //FightZoneScriptPart
        if (FightZoneFrontReference.IsFront)
        {
            IsInside = true;
            spriteRenderer.flipX = false;
            AttackChecker.SetActive(true);
            // Posiziona a destra del personaggio
            AttackChecker.transform.position = new Vector3(transform.position.x + xOffset, transform.position.y, transform.position.z);
            UpdateAnimationState();
        }
        else if (FightZoneBackRefence.IsBack)
        {
            IsInside = true;
            spriteRenderer.flipX = true;
            AttackChecker.SetActive(true);
            // Posiziona a sinistra del personaggio
            AttackChecker.transform.position = new Vector3(transform.position.x - xOffset, transform.position.y, transform.position.z);
            UpdateAnimationState();
        }
        else if(!FightZoneFrontReference.IsFront && !FightZoneBackRefence.IsBack)
        {
            IsInside = false;
            AttackChecker.SetActive(false);
            UpdateAnimationState();
            // Calcola la direzione verso la destinazione
            direzione = (destinazione - transform.position).normalized;

            // Muovi il nemico nella direzione della destinazione
            transform.Translate(direzione * velocitaMovimento * Time.deltaTime);

            // Verifica se il nemico ha raggiunto la destinazione
            if (Vector3.Distance(transform.position, destinazione) < puntoRitorno)
            {
                // Inverti la destinazione
                DoveVai();
                // Inverti la direzione
                staAndandoAPuntoA = !staAndandoAPuntoA;
            }
            UpdateAnimationState();
        }
        UpdateAnimationState();
    }
    private void UpdateAnimationState()
    {
        MovementState state;
        //move
        if (Mathf.Abs(direzione.x) > 0.30f)
        {
            state = MovementState.moving;
        }
        else
        {
            state = MovementState.idle;
        }
        //combattimento
        if (IsInside)
        {
            state = MovementState.attack;
        }
        //danno scheletro
        if (vitaScheletro.damage)
        {
            state = MovementState.hurt;
        }
        //morte
        if (vitaScheletro.life <= 0)
        {
            state = MovementState.death;
            isDead = true;
        }
        anim.SetInteger("state", (int)state);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica se l'oggetto che ha attivato il trigger ha un componente Transform
        if (other.GetComponent<Transform>() != null)
        {
            if (other.CompareTag("Player"))
            {
                // Ottieni la posizione dell'oggetto che ha attivato il trigger
                Vector3 otherPosition = other.transform.position;

                // Ottieni la posizione del trigger
                Vector3 triggerPosition = transform.position;

                // Confronta le posizioni X per determinare se other è a sinistra o a destra del trigger
                if (otherPosition.x > triggerPosition.x)
                {
                    //destra
                    IsInside = true;
                    AttackChecker.SetActive(true);
                    spriteRenderer.flipX = false;
                    // Posiziona a destra del personaggio
                    AttackChecker.transform.position = new Vector3(transform.position.x + xOffset, transform.position.y, transform.position.z);
                    UpdateAnimationState();
                }
                else if (otherPosition.x < triggerPosition.x)
                {
                    //sinistra
                    IsInside = true;
                    AttackChecker.SetActive(true);
                    spriteRenderer.flipX = true;
                    // Posiziona a sinistra del personaggio
                    AttackChecker.transform.position = new Vector3(transform.position.x - xOffset, transform.position.y, transform.position.z);
                    UpdateAnimationState();
                }
                UpdateAnimationState();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        IsInside = false;
        AttackChecker.SetActive(false);
        DoveVai();
        UpdateAnimationState();
    }
    private void DoveVai()
    {
        if (staAndandoAPuntoA)
        {
            destinazione = puntoB.position;
            spriteRenderer.flipX = false; // Inverti la direzione dello sprite
            // Posiziona a destra del personaggio
            AttackChecker.transform.position = new Vector3(transform.position.x + xOffset, transform.position.y, transform.position.z);
        }
        else
        {
            destinazione = puntoA.position;
            spriteRenderer.flipX = true; // Inverti la direzione dello sprite
            // Posiziona a sinistra del personaggio
            AttackChecker.transform.position = new Vector3(transform.position.x - xOffset, transform.position.y, transform.position.z);
        }
    }
    //danni inferiti al giocaotore
    void CheckIfCollider2DIsEmpty()
    {
        Collider2D playerCollider = playerTransform.GetComponent<Collider2D>();
        if (playerCollider != null)
        {
            if (boxCollider2D.IsTouching(playerCollider) && VitaGiocatore.HP >0)
            {
                //fai danno
                VitaGiocatore.HP = VitaGiocatore.HP - danno;
            }
        }
    }
    //tolgo scheletro dalla scena (richiamato nell'animazione death)
    void DistruggiScheletro()
    {
        isDead = true;
        spriteGameObject.SetActive(false);
    }
}