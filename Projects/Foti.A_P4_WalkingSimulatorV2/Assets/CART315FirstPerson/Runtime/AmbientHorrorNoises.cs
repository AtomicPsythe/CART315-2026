using System.Collections;
using UnityEngine;

namespace Cart315.FirstPerson
{
    public class AmbientHorrorNoises : MonoBehaviour
    {
        // audio/sound variables
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip[] horrorAudio;
        [SerializeField] private Transform playerTransform;

        // time delay for sounds to play
        [SerializeField] private float minDelay = 12f;
        [SerializeField] private float maxDelay = 28f;

        // distance from where it is played in relation to the player
        [SerializeField] private float minDistance = 8f;
        [SerializeField] private float maxDistance = 18f;


        private void Start()
        {
            if (horrorAudio.Length > 0)
            {
                StartCoroutine(PlayRandomSoundsRoutine());
            }
        }

        private IEnumerator PlayRandomSoundsRoutine()
        {
            while (true)
            {
                float waitTime = Random.Range(minDelay, maxDelay);
                yield return new WaitForSeconds(waitTime);

                // selects a random area in a circle around the player to play the sound (as if it is coming from a distance)
                Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minDistance, maxDistance);
                Vector3 soundPos = playerTransform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

                AudioClip chosenClip = horrorAudio[Random.Range(0, horrorAudio.Length)];
                AudioSource.PlayClipAtPoint(chosenClip, soundPos, 0.85f);
            }
        }
    }
}
