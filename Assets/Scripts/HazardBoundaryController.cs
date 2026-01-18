using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardBoundaryController : MonoBehaviour
{
    public OVRCameraRig cameraRig;
    public AllergyHazard hazard;
    public Renderer boundaryRenderer;

    void Start()
    {
        float diameter = hazard.dangerRadius * 5f;
        boundaryRenderer.transform.localScale =
            new Vector3(diameter, diameter, diameter);
    }

    void Update()
    {
        if (!cameraRig || !hazard) return;

        float distance = Vector3.Distance(
            cameraRig.centerEyeAnchor.position,
            hazard.transform.position
        );

        Debug.Log($"Distance to banana: {distance:F2} m");

        boundaryRenderer.enabled = true;
        boundaryRenderer.material.color =
            boundaryRenderer.material.color =
                distance < hazard.dangerRadius
                    ? new Color(1f, 0f, 0f, 0.25f)   // red, transparent
                    : new Color(1f, 1f, 0f, 0.25f);  // yellow, transparent

    }

}
