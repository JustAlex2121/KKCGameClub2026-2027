using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audiosource;
    [SerializeField] private AudioClip stationaryClip;
    [SerializeField] private AudioClip curiousClip;
    [SerializeField] private AudioClip huntingClip;
    [SerializeField] private AggressionMeter aggressionmeter;
    [SerializeField] private Transform mechtransform;
    [SerializeField] private float maxhearing = 25f;

    private AggressionMeter.AggressionLevel previousLevel;


    private void Awake()
    {
        if (!audiosource) audiosource = GetComponent<AudioSource>();
        if (!aggressionmeter) aggressionmeter = GetComponent<AggressionMeter>();
    }



    private void Update()
    {
        AggressionMeter.AggressionLevel currentLevel = aggressionmeter.GetLevel();

        if(currentLevel != previousLevel)
       { 
            switch (currentLevel)
            {
                case AggressionMeter.AggressionLevel.Stationary:
                audiosource.clip =  stationaryClip;
                break;

                case AggressionMeter.AggressionLevel.Curious:
                audiosource.clip = curiousClip;
                break;

                case AggressionMeter.AggressionLevel.Hunting:
                audiosource.clip = huntingClip;
                break;

            }
            audiosource.Play();
            previousLevel = currentLevel;
       } 

       if (mechtransform == null) return;

        float distance = Vector3.Distance(transform.position, mechtransform.position);

        audiosource.volume = Mathf.InverseLerp(maxhearing, 0f, distance);
    }
}
