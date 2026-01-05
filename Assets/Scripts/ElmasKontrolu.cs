using UnityEngine;

public class ElmasKontrolu : MonoBehaviour
{
    [SerializeField] float donmeHizi = 0.5f;
    [SerializeField] AudioSource elmasToplama;
    [SerializeField] int elmasScore = 100;
    void Update()
    {
        transform.Rotate (0, donmeHizi,0,Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        Score.totalScore += elmasScore;
        elmasToplama.Play();
        Destroy(gameObject);
    }
}
