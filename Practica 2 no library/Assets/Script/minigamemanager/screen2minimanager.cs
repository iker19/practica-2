using UnityEngine;

public class screen2minimanager : MonoBehaviour
{
    [SerializeField] private GameManager manager;
    [SerializeField] private GameObject transition;
    [SerializeField] private GameObject[] barra;
    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private PlayerControllerAlt player;
    [SerializeField] private CameraManager camara;
    [SerializeField] private Transform respawns;

    private int respawnactual = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager.setStage(1);
        respawnactual = 0;
        Debug.Log(manager.getStage());
        transition.GetComponent<Animator>().SetBool("on",false);
        GameManager.Instancia.setTransition(transition);
        GameManager.Instancia.setBarra(barra);
        GameManager.Instancia.setDialogue(dialogue);
        GameManager.Instancia.setPlayer(null);
        GameManager.Instancia.setPlayerAlt(player);
        GameManager.Instancia.setCamara(camara);
    }
    public void Respawn()
    {
        player.transform.position = respawns.GetChild(respawnactual).position;
        player.damage();
    }
    public void changeRespawn(int number)
    {
        respawnactual = number;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
