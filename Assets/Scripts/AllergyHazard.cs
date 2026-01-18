using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllergyHazard : MonoBehaviour
{
    [Header("Allergy Info")]
    public AllergyType allergyType = AllergyType.Banana;

    [Header("Danger Settings")]
    public float dangerRadius = 0.6f;
}
