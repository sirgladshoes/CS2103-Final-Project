
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CloudManager : MonoBehaviour
{

    class Cloud {
        private Transform transform;
        private SpriteRenderer renderer;

        private float drift;
        private Vector2 position;
        private float paralaxScalar = 0.7f;
        private Vector2 scrollStart = new Vector2(0f, 0f);

        public Cloud(Transform transform, SpriteRenderer renderer, Sprite sprite){
            this.transform = transform;
            this.renderer = renderer;
            renderer.sprite = sprite;
        }

        public void spawnRandom(float leftBound, float rightBound, float lowerBound, float upperBound, float widthBuffer, float driftMagnitude)
        {
            scrollStart = new Vector2((rightBound+leftBound)/2, (upperBound+lowerBound)/2);
            int direction = (int) Mathf.Sign(Random.Range(-1, 1));
            drift = driftMagnitude*direction;
            float x;
            if (direction == -1) {x = rightBound + Random.Range(0f, 1f)*widthBuffer;} else {x = leftBound - Random.Range(0f, 1f)*widthBuffer;}
            float randY = Random.Range(lowerBound, upperBound);
            position = new Vector2(x, randY);
        }

        public void updateCloud(Vector2 scrollPosition)
        {
            position = new Vector2(position.x+drift*Time.deltaTime, position.y);
            transform.position = position+(scrollPosition-scrollStart)*paralaxScalar;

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
    private float widthBuffer = 0.7f; 


    private Cloud[] clouds;

    public Vector2 calculateCameraSize()
    {
        //aspectRatio = 1.0f;
        float cameraHeight = camera.Value.Lens.OrthographicSize * 2f;
        float aspectRatio = Camera.main.aspect;
        float cameraWidth = cameraHeight * aspectRatio;
        return new Vector2(cameraWidth, cameraHeight);
    }

    public void initializeRandomClouds()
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
        cloud.spawnRandom(leftBound, rightBound, lowerBound, upperBound, widthBuffer, cloudDriftSpeed);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        if (camera.Value == null)
            return;

        initializeRandomClouds();
    }

    // Update is called once per frame
    public void Update()
    {
        if(camera.Value == null)
            return;

        if(clouds == null)
            initializeRandomClouds();

        Vector2 cameraSize = calculateCameraSize();

        CinemachineCamera cam = camera.Value;

        Vector2 camPosition = cam.transform.position;

        float leftBound = camPosition.x - cameraSize.x/2 - widthBuffer;
        float rightBound = camPosition.x + cameraSize.x/2 + widthBuffer;

        foreach(Cloud cloud in clouds)
        {
            cloud.updateCloud(camPosition);
            if (cloud.isOutOfBounds(leftBound, rightBound))
            {
                spawnRandomCloud(cloud);
            }
        }
    }
}
