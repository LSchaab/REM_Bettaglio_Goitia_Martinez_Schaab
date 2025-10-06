using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class gameManager : MonoBehaviour
{
    public TMP_Text bugText;
    public int bugCount = 0;
    public GameObject bugPrefab;
    public Transform spawnPoint;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bugText.text = bugCount.ToString();
    }

    public void newBug()
    {
        bugCount++;
        GameObject newBug = Instantiate(bugPrefab);
        newBug.transform.position = spawnPoint.position;
    }

    public void noBug()
    {

        bugCount--;

    }
}
