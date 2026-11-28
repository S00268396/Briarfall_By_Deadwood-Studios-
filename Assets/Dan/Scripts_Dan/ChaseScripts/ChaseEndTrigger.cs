using UnityEngine;

public class ChaseEndTrigger : MonoBehaviour
{
    [SerializeField] private GameObject enemyFollow;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            DespawnChasers();

            //if we want the enemyFollow to spawn back in after the chase scene just uncomment theses lines 
            //if (enemyFollow != null)
            //{
            //    enemyFollow.SetActive(true);
            //}
        }


    }

    void DespawnChasers()
    {
        GameObject[] activerChasers = GameObject.FindGameObjectsWithTag("Chaser");

        foreach(GameObject chaser in activerChasers)
        {
            Destroy(chaser);
        }
    }
}
