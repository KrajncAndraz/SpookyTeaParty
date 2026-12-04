using System.Collections.Generic;
using System.Linq;
using Unity.XR.CoreUtils;
using UnityEngine;

public class SugarBehaviour : MonoBehaviour
{
    private List<GameObject> childGameObjects = new();
    private const string removerTag = "TeaCup";
    private HashSet<Collider> _inside = new();

    void Start()
    {
        gameObject.GetChildGameObjects(childGameObjects);
        childGameObjects.Reverse();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(removerTag))
        {
            _inside.Add(other);
        }
    }

    void OnTriggerExit(Collider other)
    {
        _inside.Remove(other);
    }

    void Update()
    {
        _inside.RemoveWhere(c => c == null || !c.gameObject.activeInHierarchy || !c.enabled);

        List<int> ids = new();
        foreach(var cup in _inside)
        {
            var steamingCup = cup.GetComponentInParent<TeaCupBehaviour>();
            if(steamingCup.IsSteaming)
            {
                GameObject nextActive = childGameObjects.FirstOrDefault();
                nextActive.SetActive(false);
                childGameObjects.Remove(nextActive);
                ids.Add(cup.GetComponentIndex());
            }
        }

        for(int i = 0; i < ids.Count; i++)
        {
            _inside.RemoveWhere(x => x.GetComponentIndex() == ids[i]);
        }
    }
}
