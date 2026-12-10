using Unity.Entities;
using UnityEngine;
using TMPro;
public class SpawnRequestSender : MonoBehaviour
{
    [SerializeField] int spawnQuantity = 20;
    int agentOnField;
    [SerializeField] TextMeshProUGUI totalAgentOnFieldTextMesh;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            SpawnFlowFieldAgentEntity();
    }

    public void SpawnFlowFieldAgentEntity() {
        Debug.Log("Spawn flow field agent request");
        World defaultWorld = World.DefaultGameObjectInjectionWorld;
        if (defaultWorld == null || !defaultWorld.IsCreated) return;

        EntityManager entityManager = defaultWorld.EntityManager;

        // Create a lightweight entity with the SpawnRequest tag
        Entity requestEntity = entityManager.CreateEntity();
        entityManager.AddComponentData(requestEntity, new SpawnRequest { spawnQuantity = spawnQuantity });

        //UI
        agentOnField += spawnQuantity;
        totalAgentOnFieldTextMesh.text = "Agents on field " + agentOnField.ToString();
    }
}
