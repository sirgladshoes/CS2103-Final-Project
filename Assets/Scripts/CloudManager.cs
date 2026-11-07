
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CloudManager : MonoBehaviour
{

    class Cloud {
        private Transform transform;
        private SpriteRenderer renderer;
        private Sprite sprite;
        private float drift;

        public Cloud(Transform transform, SpriteRenderer renderer, Sprite sprite){
            this.transform = transform;
            this.renderer = renderer;
            this.sprite = sprite;
            renderer.sprite = sprite;
        }

        public void spawnRandom(float leftBound, float rightBound, float lowerBound, float upperBound, float driftMagnitude)
        {
            int direction = (int) Mathf.Sign(Random.Range(-1, 1));
            drift = driftMagnitude*direction;
            float x;
            if (direction == -1) {x = rightBound;} else {x = leftBound;}
            float randY = Random.Range(lowerBound, upperBound);
            transform.position = new Vector2(x, randY);
        }

        public void updateCloud()
        {
            transform.position = new Vector2(transform.position.x+drift*Time.deltaTime, transform.position.y);

        }

        public bool isOutOfBounds(float xMin, float xMax)
        {
            return xMin > transform.position.x || xMax < transform.position.x;
        }


    }
    [SerializeField] 
    private int cloudCount = 10; 
    [SerializeField] 
    private GameObject cloudPrefab;
    [SerializeField] 
    private List<Sprite> cloudSprites; 
    [SerializeField] 
    private CrossSceneReference<CinemachineCamera> camera; 
    [SerializeField] 
    private float cloudDriftSpeed = 2f; 


    private Cloud[] clouds;

    Vector2 calculateCameraSize()
    {
        float aspectRatio = (float) Screen.height/Screen.width;
        //aspectRatio = 1.0f;
        float cameraWidth = camera.Value.Lens.OrthographicSize * 2f;
        float cameraHeight = cameraWidth/aspectRatio;
        return new Vector2(cameraWidth, cameraHeight);
    }

    void initializeRandomClouds()
    {
        Transform myTransform = GetComponent<Transform>();
        clouds = new Cloud[cloudCount];

        for(int i = 0; i<cloudCount; i++)
        {
            GameObject cloudObj = Instantiate(cloudPrefab);
            cloudObj.transform.SetParent(myTransform);
            Transform transform = cloudObj.GetComponent<Transform>();
            SpriteRenderer spriteRenderer = cloudObj.GetComponent<SpriteRenderer>();
            int spriteIndex = Random.Range(0, cloudSprites.Count);
            Sprite cloudSprite = cloudSprites[spriteIndex];
            clouds[i] = new Cloud(transform, spriteRenderer, cloudSprite);
            spawnRandomCloud(clouds[i]);
        }
    }

    void spawnRandomCloud(Cloud cloud)
    {
        Vector2 cameraSize = calculateCameraSize();

        CinemachineCamera cam = camera.Value;

        float leftBound = cam.transform.position.x - cameraSize.x/2;
        float rightBound = cam.transform.position.x + cameraSize.x/2;
        float lowerBound = cam.transform.position.y - cameraSize.y/2;
        float upperBound = cam.transform.position.y + cameraSize.y/2;
        cloud.spawnRandom(leftBound, rightBound, lowerBound, upperBound, cloudDriftSpeed);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (camera.Value == null)
            return;

        initializeRandomClouds();
    }

    // Update is called once per frame
    void Update()
    {
        if(camera.Value == null)
            return;

        if(clouds == null)
            initializeRandomClouds();

        Vector2 cameraSize = calculateCameraSize();

        CinemachineCamera cam = camera.Value;

        float leftBound = cam.transform.position.x - cameraSize.x/2;
        float rightBound = cam.transform.position.x + cameraSize.x/2;

        foreach(Cloud cloud in clouds)
        {
            cloud.updateCloud();
            if (cloud.isOutOfBounds(leftBound, rightBound))
            {
                spawnRandomCloud(cloud);
            }
        }
    }
}
