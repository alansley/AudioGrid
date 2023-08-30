using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SimpleStarfieldManager : MonoBehaviour
{
    /// <summary>
    /// Reference to the transform holding all our stars - we rotate this slowly.
    /// </summary>
    [SerializeField] private Transform _starHolderTransform;
    
    /// <summary>
    /// Prefab for each star - just a quad with a standard particle texture.
    /// </summary>
    [SerializeField] private GameObject _starPrefab;

    /// <summary>
    /// How many stars should we display?
    /// </summary>
    [SerializeField] private int _numStars = 1000;

    /// <summary>
    /// We generate our star X/Y positions by picking a random value on the X-axis and then rotating it around the
    /// Z-axis. This stops stars from being too close to the center where they'll clip through the near plane.
    /// </summary>
    [SerializeField] private Vector2 _distanceFromOriginSpawnRange = new Vector2(10f, 50f);

    /// <summary>
    /// Min/Max spawn location on the Z-axis in local space.
    /// </summary>
    [SerializeField] private Vector2 _minMaxSpawnZ_LS; // When stars reach the max value they get reset to the min

    /// <summary>
    /// How quickly the stars move towards the camera.
    /// </summary>
    [SerializeField] private float _zMovementSpeed = -5f;

    /// <summary>
    /// How quickly to rotate the camera on the Z-axis (rotating the camera is less computationally expensive than
    /// rotating each star individually!). 
    /// </summary>
    [SerializeField] private float _camZRotationSpeed = 10f;
    
    /// <summary>
    /// Our list of stars that we update each frame.
    /// </summary>
    private List<GameObject> _stars;

    //private float pushAwayFromCenter = 5f;
    
    // Start is called before the first frame update
    void Start()
    {
        if (!_starPrefab) { Debug.LogError("No star prefab attached!"); }
        
        // Create all our stars
        _stars = new List<GameObject>();
        for (int i = 0; i < _numStars; ++i)
        {
            var star = Instantiate(_starPrefab, _starHolderTransform);

            // Generate star position (an offset and then rotated a random amount around the Z-axis)
            float distanceFromOrigin = Random.Range(_distanceFromOriginSpawnRange.x, _distanceFromOriginSpawnRange.y);
            float rotationAngleRads = Random.Range(0f, (float)(2.0 * Math.PI));
            float y = 0f; // We rotate the point (which was placed on the X-axis) so we don't need to adjust the y position
            float z = Random.Range(_minMaxSpawnZ_LS.x, _minMaxSpawnZ_LS.y);

            var starPosition = RotateAboutZAxisRads(new Vector3(distanceFromOrigin, y, z), rotationAngleRads);
            star.transform.localPosition = starPosition; //new Vector3(x, y, z);
            
            _stars.Add(star);
        }
    }

    // Update is called once per frame
    void Update()
    {
        float deltaTime = Time.deltaTime;
        float zMovementSpeedTimesDeltaTime = _zMovementSpeed * deltaTime;

        for (int i = 0; i < _numStars; ++i)
        {
            var localPosition = _stars[i].transform.localPosition;
            localPosition.z += zMovementSpeedTimesDeltaTime;

            // Reset to back when a star passes max Z
            if (localPosition.z < _minMaxSpawnZ_LS.x) localPosition.z = _minMaxSpawnZ_LS.y;
            
            // Set the position
            _stars[i].transform.localPosition = localPosition;
        }
        
        // Rotate the star holder on the Z-axis
        var starHolderRotation = _starHolderTransform.transform.eulerAngles;
        starHolderRotation.z += _camZRotationSpeed * deltaTime;
        _starHolderTransform.rotation = Quaternion.Euler(starHolderRotation);
    }

    private Vector3 RotateAboutZAxisRads(Vector3 point, float angleRads)
    {
        // Rotation about the z-axis:
        // x' = x*cos q - y*sin q
        // y' = x*sin q + y*cos q
        // z' = z
            
        //float angleRads = angleDegs * (float)Math.PI / 180.0f;

        float cosTheta = (float)Math.Cos(angleRads);
        float sinTheta = (float)Math.Sin(angleRads);
		
        return new Vector3(point.x * cosTheta - point.y * sinTheta, point.x * sinTheta + point.y * cosTheta, point.z);
    }
}