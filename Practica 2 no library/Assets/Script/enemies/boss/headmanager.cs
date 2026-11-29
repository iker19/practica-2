using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class headmanager : MonoBehaviour
{
    [SerializeField] private float hp;
    private float maxhp;
    [SerializeField] private float speed;
    [SerializeField] private float deviationsegment;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Sprite[] attacksprite1;
    [SerializeField] private GameObject[] segments;
    [SerializeField] private GameObject vida;
    [SerializeField] private Transform[] markers;
    [SerializeField] private Transform shotpoint;
    [SerializeField] private Transform end;
    [SerializeField] private bool actiu = true;
    [SerializeField] int statusvariation = 1;
    int statusvariationlast = 0;
    [SerializeField] private int segmentmode = 0;
    int modelast = 0;
    [SerializeField] private int movementmode = 0;
    int movementlast = 0;
    [SerializeField] private int vehabiormode = 0;
    int vehabiormodelast = 0;
    [SerializeField] private int distancefrommarker = 0;
    [SerializeField] private int timerinbetween = 0;
    [SerializeField] private laserboss laser;
    [SerializeField] private GameObject transition;
    //timer between modes, timer in between movement, shoot time head, explosions at the end
    private float[] timers = { 0, 0, 0, 0 };

    private int[] randomformovement = { 0, 0, 0 };
    private int attackvariationhead = 0;
    private int explosioncount = 1;
    private bool fightended = false;


    public bool getActive()
    {
        return actiu;
    }
    public void damage(float value)
    {
        if (actiu)
        {
            hp -= value;
            vida.GetComponent<Image>().fillAmount = hp / maxhp;
            if (hp < 1)
            {
                Destroy(GetComponent<Collider2D>());
                Vector2 target = new Vector2(markers[4].position.x - distancefrommarker / 2, markers[4].position.y);
                    transform.position = new Vector2(target.x, target.y);
                    foreach (var item in segments)
                    {
                        target = new Vector2(target.x - distancefrommarker * 1.5f, target.y);
                        item.transform.position = new Vector2(target.x, item.transform.position.y);
                        item.GetComponent<segmentmanager>().destroy();

                    }
                GetComponent<Animator>().enabled = true;
                GetComponent<Animator>().SetBool("ended", true);
                Destroy(transform.GetChild(2).gameObject);
                
                actiu = false;
                segmentmode = 0;
                movementmode = 0;
                vehabiormode = 0;
            }
        }
        
    }
    public void startFight()
    {
        GetComponent<Animator>().enabled = false;
        segmentmode = 0;
        movementmode = 0;
        vehabiormode = 1;
        statusvariation = 4;
        actiu = true;
        maxhp = hp;
    }
    public void endfight()
    {
        fightended = true;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        maxhp = hp;
    }
    private void manageSegments()
    {

            for (int i = 0; i < segments.Length; i++)
            {
                var segment = segments[i];
                Vector3 positionS = segments[i].transform.position;
                Vector3 targetS = i == 0 ? end.transform.position : segments[i - 1].transform.position;

                segments[i].transform.rotation = Quaternion.LookRotation(end.forward, (targetS - positionS).normalized);
                Vector3 diff = positionS - targetS;
                diff.Normalize();
                segment.transform.position = targetS + deviationsegment * diff;
            }


    }
    private void changesegmentStates()
    {
        int number = 0;
        foreach (var segment in segments)
        {

            segment.GetComponent<segmentmanager>().setStatus(true);
            if (number < statusvariation)
            {
                segment.GetComponent<segmentmanager>().setStatus(true);

            }
            else if (number < (2 * statusvariation))
            {
                segment.GetComponent<segmentmanager>().setStatus(false);

            }
            else
            {
                number = 0;
            }
            number++;
        }
        statusvariationlast = statusvariation;
    }
    private void changesegmentMode()
    {
        int resetforlaser = statusvariation - 1;
        foreach (var segment in segments)
        {
            segment.GetComponent<segmentmanager>().resetmode();
            segment.GetComponent<segmentmanager>().setMode(segmentmode);

            if (segmentmode == 3 && resetforlaser != 0)
            {
                segment.GetComponent<segmentmanager>().setMode(3);
                resetforlaser--;
            }
            else if (resetforlaser == 0)
            {
                segment.GetComponent<segmentmanager>().setMode(0);
                resetforlaser = statusvariation - 1;
            }
            else if (segmentmode != 3)
            {
                segment.GetComponent<segmentmanager>().setMode(segmentmode);
            }

        }

        modelast = segmentmode;
    }
    private void resetPoss()
    {
        movementlast = movementmode;


        Vector2 target = new Vector2();
        switch (movementmode)
        {
            // not moving, from right to left, top and down
            case 0:
                target = new Vector2(markers[0].position.x - distancefrommarker, markers[0].position.y);
                transform.position = new Vector2(target.x, target.y);
                break;

            case 1:
                target = new Vector2(markers[0].position.x - distancefrommarker, markers[0].position.y);
                transform.position = new Vector2(target.x, target.y);
                foreach (var item in segments)
                {
                    target = new Vector2(target.x - distancefrommarker, target.y);
                    item.transform.position = new Vector2(target.x, item.transform.position.y);

                }
                break;

            case 2:
                target = new Vector2(markers[1].position.x - distancefrommarker, markers[1].position.y);
                transform.position = new Vector2(target.x, target.y);
                foreach (var item in segments)
                {
                    target = new Vector2(target.x - distancefrommarker, target.y);
                    item.transform.position = new Vector2(target.x, item.transform.position.y);

                }
                break;
            case 3:
                target = new Vector2(markers[2].position.x + distancefrommarker, markers[2].position.y);
                transform.position = new Vector2(target.x, target.y);
                foreach (var item in segments)
                {
                    target = new Vector2(target.x + distancefrommarker, target.y);
                    item.transform.position = new Vector2(target.x, item.transform.position.y);

                }
                break;
            case 4:
                target = new Vector2(markers[3].position.x + distancefrommarker, markers[3].position.y);
                transform.position = new Vector2(target.x, target.y);
                foreach (var item in segments)
                {
                    target = new Vector2(target.x + distancefrommarker, target.y);
                    item.transform.position = new Vector2(target.x, item.transform.position.y);

                }
                break;
            // up and down
            case 5:
                target = new Vector2(markers[2].position.x, markers[3].position.y + distancefrommarker);
                transform.position = new Vector2(target.x, target.y);
                foreach (var item in segments)
                {
                    target = new Vector2(target.x, target.y + distancefrommarker);
                    item.transform.position = new Vector2(item.transform.position.x, target.y);

                }
                break;
            case 6:
                target = new Vector2(markers[3].position.x, markers[2].position.y - distancefrommarker);
                transform.position = new Vector2(target.x, target.y);
                foreach (var item in segments)
                {
                    target = new Vector2(target.x, target.y - distancefrommarker);
                    item.transform.position = new Vector2(item.transform.position.x, target.y);

                }
                break;
            case 7:
                target = new Vector2(markers[4].position.x - distancefrommarker / 2, markers[4].position.y);
                transform.position = new Vector2(target.x, target.y);
                foreach (var item in segments)
                {
                    target = new Vector2(target.x - distancefrommarker * 1.5f, target.y);
                    item.transform.position = new Vector2(target.x, item.transform.position.y);

                }
                break;
        }/*
        foreach (var item in segments)
        {
            target = new Vector2(target.x + deviationsegment, target.y + deviationsegment);
            item.transform.position = new Vector2(target.x, item.transform.position.y);

        }
        */
    }
    private void movementHead()
    {
        if (movementmode != movementlast)
        {
            resetPoss();
        }
        float step = speed * Time.deltaTime;

        Vector2 target = new Vector2();

        switch (movementmode)
        {
            // not moving, from right to left, top and down
            case 0:
                break;

            case 1:
                //right top
                target = new Vector2(markers[0].position.x + distancefrommarker, markers[0].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
                break;
            case 2:
                //right bottom
                target = new Vector2(markers[1].position.x + distancefrommarker, markers[1].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
                break;
            case 3:
                //left top
                target = new Vector2(markers[2].position.x - distancefrommarker, markers[2].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
                break;
            case 4:
                //left bottom
                target = new Vector2(markers[3].position.x - distancefrommarker, markers[3].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
                break;
            case 5:
                target = new Vector2(markers[2].position.x, markers[3].position.y - distancefrommarker);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
                break;
            case 6:
                target = new Vector2(markers[3].position.x, markers[2].position.y + distancefrommarker);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 270));
                break;
            case 7:
                target = new Vector2(markers[4].position.x, markers[4].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
                break;
            case 8:
                target = new Vector2(markers[4].position.x + distancefrommarker*2, markers[4].position.y);
                transform.position = Vector3.MoveTowards(transform.position, target, step);
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
                break;
        }

    }
    private void behabior()
    {
        if (vehabiormode != vehabiormodelast)
        {
            vehabiormodelast = vehabiormode;
            timers[1] = 0;

            if (Random.Range(0, 2) == 0)
            {
                segmentmode = 1;
                if (hp < maxhp / 2)
                {
                    segmentmode = 2;

                }

            }
            else
            {
                segmentmode = 3;
            }
            randomformovement[0] = Random.Range(0, 2);
            randomformovement[1] = Random.Range(0, 2);
            if (hp < maxhp / 2)
            {
                randomformovement[2] = Random.Range(2, 3);

            }
            else
            {
                randomformovement[2] = Random.Range(3, 5);
            }
            statusvariation = randomformovement[2];
        }
        switch (vehabiormode)
        {
            // not moving
            case 0:
                break;

            case 1:
                //default movement start right

                if (timers[1] < timerinbetween)
                {
                    if (randomformovement[0] == 0)
                    {
                        movementmode = 1;
                    }
                    else
                    {
                        movementmode = 2;
                    }
                    movementHead();
                }
                else if (timers[1] < (timerinbetween * 2))
                {
                    if (randomformovement[1] == 0)
                    {
                        movementmode = 3;
                    }
                    else
                    {
                        movementmode = 4;
                    }
                    movementHead();
                }
                else if (timers[1] < (timerinbetween * 3))
                {
                    segmentmode = 1;
                    if (hp < maxhp / 2)
                    {
                        segmentmode = 2;

                    }
                    if (movementmode == 3)
                    {
                        movementmode = 5;
                    }
                    else
                    {
                        movementmode = 6;
                    }
                    movementHead();

                }
                else
                {
                    movementmode = 0;
                    if (Random.Range(0, 2) == 0)
                    {
                        if (hp < maxhp / 2)
                        {
                            segmentmode = 2;

                        }
                    }
                    else
                    {
                        segmentmode = 3;
                    }
                    timers[1] = 0;
                    vehabiormode = 2;
                }
                break;
            case 2:
                //default movement start right

                if (timers[1] < timerinbetween * 0.5)
                {
                    movementmode = 7;
                    segmentmode = 0;
                    movementHead();

                }
                else if (timers[1] < timerinbetween * 2)
                {
                    movementmode = 7;
                    segmentmode = 0;

                    movementHead();
                    if (hp<maxhp/2&&timers[3] == 0)
                    {
                        timers[3] =1;
                        laser.transform.GetChild(2).GetComponent<Animator>().SetBool("on",true);
                    }
                    timers[2] += Time.deltaTime;
                    if (timers[2] > 0.5)
                    {
                        timers[2] = 0;
                        shothead();

                    }
                    
                    

                }
                else if (timers[1] < timerinbetween * 3)
                {
                    movementmode = 8;
                    segmentmode = 0;
                    movementHead();
                    if (hp<maxhp/2&&timers[3]>0)
                    {
                        timers[3] = 0;
                        turnonlaser();
                    }

                }
                else
                {
                    if (hp<maxhp/2)
                    {
                        timers[3] = 0;
                    }
                    vehabiormode = 1;
                }

                break;
        }

    }
    // Update is called once per frame
    private void shothead()
    {
        GetComponent<AudioSource>().Play();
        bool modeattack = true;
        Sprite spriteattack = null;
        int shootmode = 0;
        if (attackvariationhead > 3)
        {
            attackvariationhead = 0;
        }
        if (attackvariationhead > 1)
        {
            modeattack = false;
            spriteattack = attacksprite1[1];
        }
        else
        {
            modeattack = true;
            spriteattack = attacksprite1[0];
        }

        attackvariationhead++;
        List<Projectile> llista = new List<Projectile>();

        for (int i = 0; i < 7; i++)
        {

            switch (i)
            {
                case 0:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
                    break;
                case 1:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 80));
                    break;
                case 2:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 70));
                    break;
                case 3:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 60));
                    break;
                case 4:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 100));
                    break;
                case 5:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 110));
                    break;
                case 6:
                    shotpoint.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 120));
                    break;
            }
            GameObject proyectil = Instantiate(projectilePrefab, shotpoint.position, shotpoint.rotation);
            Projectile script = proyectil.GetComponent<Projectile>();
            script.fire(0, 8, shotpoint.up, 3, false, modeattack, spriteattack);
        }


    }
    public void turnonlaser()
    {
        if (!laser.getPlayer())
        {

            laser.fire(true,true);
            laser.GetComponent<Animator>().SetBool("on",false);
            laser.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,0f);
            laser.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,0f);
            laser.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,0f);
        }
        else
        {

            laser.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,1f);
            laser.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,1f);
            laser.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(1f,1f,1f,1f);
            laser.GetComponent<Animator>().SetBool("on",true);
            laser.fire(false,true);
        }
        
    }
    void Update()
    {
        
        if (actiu)
        {
            //segment movement


            //movementHead();
            timers[1] += Time.deltaTime;
            behabior();


            if (statusvariation != statusvariationlast)
            {
                changesegmentStates();
            }
            if (modelast != segmentmode)
            {
                changesegmentMode();
            }
            
        }

        if (fightended)
        {
            timers[3] += Time.deltaTime;
            if (timers[3] > 0.1)
            {
                timers[3] = 0;
                if (segments.Length >= explosioncount)
                {
                    segments[segments.Length - explosioncount].GetComponent<segmentmanager>().explode();
                    explosioncount++;
                }else
                {
                    GetComponent<Animator>().SetBool("ended2", true);
                    
                }

            }
        }else{
            manageSegments();
        }

    }
    public void leveltransition()
    {
        SceneManager.LoadScene("transition2");
    }
    public void transitionstart()
    {
        transition.GetComponent<Animator>().SetBool("on",true);
    }
}

