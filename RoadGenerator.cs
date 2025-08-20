using UnityEngine;
using System.Collections.Generic; // Muhimu kwa ajili ya List

public class RoadGenerator : MonoBehaviour
{
    public GameObject roadSegmentPrefab; // Prefab ya segment ya barabara
    public int numberOfActiveSegments = 10; // Idadi ya segments zitakazoonekana
    public Transform playerTransform; // Marejeleo kwa mchezaji

    private List<GameObject> activeSegments = new List<GameObject>(); // Orodha ya segments zinazotumika
    private float lastZPosition = 0f; // Z-position ya mwisho ya segment iliyozalishwa
    private float segmentLength; // Urefu wa segment moja

    void Start()
    {
        // Pata urefu wa segment kutoka kwenye prefab
        if (roadSegmentPrefab == null)
        {
            Debug.LogError("Road Segment Prefab is not assigned in RoadGenerator!");
            enabled = false;
            return;
        }

        MeshRenderer prefabMesh = roadSegmentPrefab.GetComponent<MeshRenderer>();
        if (prefabMesh != null)
        {
            segmentLength = prefabMesh.bounds.size.z;
        }
        else
        {
            // Kama haina MeshRenderer, tunatumia scale ya transform na factor ya 10 (kwa Plane)
            // Plane na scale ya 1 ina urefu wa units 10
            segmentLength = roadSegmentPrefab.transform.localScale.z * 10f;
        }

        // Tengeneza segments za mwanzo
        for (int i = 0; i < numberOfActiveSegments; i++)
        {
            SpawnRoadSegment();
        }
    }

    void Update()
    {
        // Angalia kama mchezaji amepita segment ya zamani na anahitaji mpya kuzalishwa
        // Tunazalisha segment mpya wakati player anapofikia katikati ya segment iliyoko mbele ya segments zinazotumika
        if (playerTransform.position.z > (lastZPosition - (numberOfActiveSegments * segmentLength / 2) - (segmentLength / 2)))
        {
            SpawnRoadSegment(); // Zalisha segment mpya mbele
            DeleteOldestSegment(); // Futa segment ya zamani nyuma
        }
    }

    void SpawnRoadSegment()
    {
        // Tengeneza instance mpya ya road segment prefab
        GameObject newSegment = Instantiate(roadSegmentPrefab, new Vector3(0, 0, lastZPosition), Quaternion.identity);

        // Ongeza segment mpya kwenye orodha ya segments zinazotumika
        activeSegments.Add(newSegment);

        // Sasisha Z-position ya segment inayofuata
        lastZPosition += segmentLength;
    }

    void DeleteOldestSegment()
    {
        // Kama kuna segments za kutosha kufuta (zaidi ya idadi inayotakiwa)
        if (activeSegments.Count > numberOfActiveSegments)
        {
            // Pata segment ya zamani zaidi
            GameObject oldestSegment = activeSegments[0];

            // Futa segment kutoka kwenye orodha
            activeSegments.RemoveAt(0);

            // Futa segment kutoka kwenye scene
            Destroy(oldestSegment);
        }
    }
}