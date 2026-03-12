using System.Collections.Generic;
using UnityEngine;

public class SupCam : MonoBehaviour
{
    public FocusLevel FocusLevel;
    public List<GameObject> Players;
    public float DepthUpdateSpeed = 5f;
    public float AngleUpdateSpeed = 7f;
    public float PositionUpdateSpeed = 5f;

    public float DepthMax = -10f;
    public float DepthMin = -22f;
    
    public float AngleMax = 11f;
    public float AngleMin = 3f;

    float shakeDuration = 0f;
    float shakeStrength = 0.3f;
    float zoomKick = 0f;

    private float CameraEulerX;
    private Vector3 CameraPosition;

    void Start()
    {
        Players.Add(FocusLevel.gameObject);

    }

    public void CameraZoomKick(float amount)
    {
        zoomKick = amount;
    }
    
    void LateUpdate()
    {
        CalculateCameraLocaltions();
        MoveCamera();

        if (shakeDuration > 0)
        {
            transform.position += (Vector3)Random.insideUnitCircle * shakeStrength;
            shakeDuration -= Time.unscaledDeltaTime;
        }
    }

    public void CameraShake(float duration, float strength)
    {
        shakeDuration = duration;
        shakeStrength = strength;
    }

    private void MoveCamera()
    {
        Vector3 position =gameObject.transform.position;
        if (position != CameraPosition)
        {
            Vector3 targetPosition = Vector3.zero;
            targetPosition.x = Mathf.MoveTowards(position.x, CameraPosition.x, PositionUpdateSpeed * Time.unscaledDeltaTime);
            targetPosition.y = Mathf.MoveTowards(position.y, CameraPosition.y, PositionUpdateSpeed * Time.unscaledDeltaTime);
            targetPosition.z = Mathf.MoveTowards(position.z, CameraPosition.z, DepthUpdateSpeed * Time.unscaledDeltaTime);
            gameObject.transform.position = targetPosition;
        }
        Vector3 localEulerAngles = gameObject.transform.localEulerAngles;
        if (localEulerAngles.x != CameraEulerX)
        {
            Vector3 targetEulerAngle = new Vector3(CameraEulerX, localEulerAngles.y, localEulerAngles.z);
            gameObject.transform.localEulerAngles = Vector3.MoveTowards(localEulerAngles, targetEulerAngle, AngleUpdateSpeed * Time.unscaledDeltaTime);
        }
    }
    private void CalculateCameraLocaltions()
    {
        Vector3 averageCenter = Vector3.zero;
        Vector3 totalPositions = Vector3.zero;
        Bounds playerBounds = new Bounds();
        
        for (int i = 0; i < Players.Count; i++)
        {
            Vector3 playerPosition = Players[i].transform.position;
            if (!FocusLevel.FocusBounds.Contains(playerPosition))
            {
                float playerX = Mathf.Clamp(playerPosition.x, FocusLevel.FocusBounds.min.x, FocusLevel.FocusBounds.max.x); 
                float playerY = Mathf.Clamp(playerPosition.y, FocusLevel.FocusBounds.min.y, FocusLevel.FocusBounds.max.y);
                float playerZ = Mathf.Clamp(playerPosition.z, FocusLevel.FocusBounds.min.z, FocusLevel.FocusBounds.max.z);
                playerPosition = new Vector3(playerX, playerY, playerZ);
            }
            totalPositions += playerPosition;
            playerBounds.Encapsulate(playerPosition);
        }
        averageCenter = (totalPositions / Players.Count);

        float extents = (playerBounds.extents.x + playerBounds.extents.y);
        float lerpPercent = Mathf.InverseLerp(0, (FocusLevel.HalfXBounds + FocusLevel.HalfYBounds) / 2, extents);

        float depth = Mathf.Lerp(DepthMax, DepthMin, lerpPercent) + zoomKick;
        float angle = Mathf.Lerp(AngleMax, AngleMin, lerpPercent);

        // ค่อย ๆ คืนค่า zoom
        zoomKick = Mathf.Lerp(zoomKick, 0f, 8f * Time.unscaledDeltaTime);

        CameraEulerX = angle;
        CameraPosition = new Vector3(averageCenter.x, averageCenter.y, depth);
    }
}
