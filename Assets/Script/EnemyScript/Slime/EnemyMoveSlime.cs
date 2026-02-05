using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMoveSlime : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public Animator anim;
    public float velocitaMovimento = .2f;
    [SerializeField] private float puntoRitorno = 0.1f;

    private Transform destinazione;
    private bool staAndandoAPuntoA = false;
    private SpriteRenderer spriteRenderer;
    private Vector3 direzione;

    // FightZone 
    [Header("FightZone")]
    public GameObject FightZoneFront;
    public GameObject FightZoneBack;
    private bool IsInside = false;
    public FightZoneFront FightZoneFrontReference;
    public FightZoneBack FightZoneBackRefence;

    //vita giocatore
    [Header("vita giocatore")]
    public PlayerLife vitaGiocatore;
    public bool isDead = false;

    //vita Slime & //danni slime (per animazione)
    [Header("vita slime & danni slime")]
    public EnemyLife vitaSlime;
    [SerializeField] private int danno = 1;

    //Reference slime data 
    public EnemySaveDataSlime EnemyDataSave;

    private GameObject spriteGameObject;

    // Stato di animazione
    private enum MovementState { idle, moving, attack, death, hurt }

    private void Start()
    {
        destinazione = puntoB;
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteGameObject = spriteRenderer.gameObject;
        EnemyDataSave.LoadEnemiesSlime();
        if (isDead)
        {
            spriteGameObject.SetActive(false);
        }
        else
            spriteGameObject.SetActive(true);
    }
    private void Awake()
    {
        EnemyDataSave.LoadEnemiesSlime();//controllo se isDead è stato messo a true
        if (isDead)
        {
            vitaSlime.life = 0;
        }
    }

    private void Update()
    {
        // FightZoneScriptPart
        if (FightZoneFrontReference.IsFront)
        {
            IsInside = true;
        }
        else if (FightZoneBackRefence.IsBack)
        {
            IsInside = true;
        }
        else if (!FightZoneFrontReference.IsFront && !FightZoneBackRefence.IsBack)
        {
            IsInside = false;

            // Calcola la direzione verso la destinazione
            direzione = (destinazione.position - transform.position).normalized;

            // Verifica se il nemico ha raggiunto la destinazione
            if (Mathf.Abs(direzione.x) > 0.01f)
            {
                // Il personaggio è in movimento orizzontale
                if (direzione.x > 0)
                {
                    // Destinazione a destra, guarda a destra
                    if(spriteRenderer!= null)
                        spriteRenderer.flipX = true;
                }
                else
                {
                    // Destinazione a sinistra, guarda a sinistra
                    if (spriteRenderer != null)
                        spriteRenderer.flipX = false;
                }
            }

            // Muovi il nemico nella direzione della destinazione
            transform.position += direzione * velocitaMovimento * Time.deltaTime;
            if (Vector3.Distance(transform.position, destinazione.position) < puntoRitorno)
            {
                // Inverti la destinazione
                DoveVai();
            }
        }

        // Aggiorna lo stato di animazione
        UpdateAnimationState();
    }

    private void UpdateAnimationState()
    {
        MovementState state;
        // Move
        if (Mathf.Abs(direzione.x) > 0.30f)
        {
            state = MovementState.moving;
        }
        else
        {
            state = MovementState.idle;
        }
        // Combattimento
        if (IsInside)
        {
            state = MovementState.attack;
        }
        //danno slime
        if (vitaSlime.damage)
        {
            state = MovementState.hurt;
        }
        //morte
        if(vitaSlime.life <= 0)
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
                    // Destra
                    IsInside = true;
                    if (spriteRenderer != null)
                        spriteRenderer.flipX = true;
                }
                else if (otherPosition.x < triggerPosition.x)
                {
                    // Sinistra
                    IsInside = true;
                    if (spriteRenderer != null)
                        spriteRenderer.flipX = false;
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        IsInside = false;
        DoveVai();
    }

    private void DoveVai()
    {
        staAndandoAPuntoA = !staAndandoAPuntoA; // Inverti la direzione

        if (staAndandoAPuntoA)
        {
            destinazione = puntoA;
            if (spriteRenderer != null)
                spriteRenderer.flipX = true; // Inverti la direzione dello sprite
        }
        else
        {
            destinazione = puntoB;
            if (spriteRenderer != null)
                spriteRenderer.flipX = false; // Inverti la direzione dello sprite
        }
    }
    void DanniAlGiocatore()
    {
        if(vitaGiocatore.HP>0)
            vitaGiocatore.HP-=danno;
    }
    //tolgo slime dalla scena (richiamato nell'animazione death)
    void DistruggiSlime()
    {
        isDead = true;
        spriteGameObject.SetActive(false);
    }
}