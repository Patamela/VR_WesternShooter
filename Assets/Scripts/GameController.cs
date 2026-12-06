using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Collections;

public class GameController : MonoBehaviour
{
    private List<GameObject> _cans; 
    private List<GameObject> _cansToRespawn = new List<GameObject>();
    private int _score = 0;

    public TextMeshProUGUI scoreText;
    
    public static GameController Instance {get; private set;}

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        _cans = new List<GameObject>(GameObject.FindGameObjectsWithTag("Cans"));
    }
    
    public void TargetHit(GameObject go)
    {
        if (_cans.Contains(go))
        {
            _score += 10;
            _cans.Remove(go);
            Debug.Log("Score " +_score);
            scoreText.text = "Score: " + _score;
            _cansToRespawn.Add(go);
            StartCoroutine(DesactivateCan(go));
        }
    }

    public void RespawnCans()
    {   
        foreach (GameObject can in _cansToRespawn)
        {
            if (can != null)
            {
                can.GetComponent<RespawnLata>().Respawn();
                _cans.Add(can);
            }
        }
        _cansToRespawn.Clear();
    }

    IEnumerator DesactivateCan(GameObject go)
    {   
        yield return new WaitForSeconds(5f);
        go.SetActive(false);    
    }
}
