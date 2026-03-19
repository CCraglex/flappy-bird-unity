
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour{

    public int Score;
    [SerializeField] private float timer;
    [SerializeField] GameObject[] Pipes;
    private List<GameObject> poolFree;
    private List<GameObject> poolOccupied;

    private T PullT<T>(List<T> list)
        => list != null && list.Count > 0 ? list[Random.Range(0,list.Count)] : default;

    private void Awake()
    {
        poolFree = new();
        poolOccupied = new();

        for (int i = 0; i < 12; i++)
        {
            var pipe = Instantiate(Pipes[i / 2],transform);
            pipe.GetComponent<Pipe>().spawner = this;
            poolFree.Add(pipe);
            pipe.SetActive(false);
        }

        StartCoroutine(IHandlePipes());
    }

    public IEnumerator IHandlePipes()
    {
        float dt = 0;
        while (true)
        {
            yield return null;
            dt += Time.deltaTime;

            if(dt < timer)
                continue;
            
            dt -= timer;
            var pipe = PullT(poolFree);
            pipe.SetActive(true);

            poolOccupied.Add(pipe);
            poolFree.Remove(pipe);
        }
    }

    public void RemovePipe(GameObject pipe)
    {
        poolOccupied.Remove(pipe);
        poolFree.Add(pipe);

        pipe.SetActive(false);
    }

    public void Restart()
    {
        StopAllCoroutines();

        foreach (GameObject p in poolOccupied)
            p.SetActive(false);

        poolFree.AddRange(poolOccupied);
        poolOccupied.Clear();

        Score = 0;
        StartCoroutine(IHandlePipes());
    }
}

