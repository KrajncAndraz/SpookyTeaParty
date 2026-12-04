using System.Collections.Generic;
using System.Linq;
using Unity.XR.CoreUtils;
using UnityEngine;

public class TeaBoxBehaviour : MonoBehaviour
{
    public GameObject lid;
    public float rotationAngle = -160f;
    public float rotationDuration = 2f;
    public Vector3 rotationAxis = Vector3.right;
    public bool IsOpen => Quaternion.Angle(lid.transform.localRotation, _openRotation) < 1f;
    private const string openerTag = "TeaPot";
    private HashSet<Collider> _potsInside = new();
    private HashSet<Collider> _cupsInside = new();
    private Quaternion _closedRotation;
    private Quaternion _openRotation;
    private List<GameObject> childGameObjects = new();

    void Start()
    {
        _closedRotation = lid.transform.localRotation;
        _openRotation = _closedRotation * Quaternion.AngleAxis(rotationAngle, rotationAxis.normalized);

        gameObject.GetChildGameObjects(childGameObjects);
        childGameObjects.Reverse();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(openerTag))
        {
            _potsInside.Add(other);
        }

        var cup = other.GetComponentInParent<TeaCupBehaviour>();
        if (cup != null && !cup.IsSteaming && childGameObjects.Count > 1)
        {
            _cupsInside.Add(other);
        }
    }

    void OnTriggerExit(Collider other)
    {
        _potsInside.Remove(other);
        _cupsInside.Remove(other);
    }

    void Update()
    {
        _potsInside.RemoveWhere(c => c == null || !c.gameObject.activeInHierarchy || !c.enabled);
        _cupsInside.RemoveWhere(c => c == null || !c.gameObject.activeInHierarchy || !c.enabled);

        Quaternion target = _potsInside.Count > 0 ? _openRotation : _closedRotation;
        float degreesPerSecond = Mathf.Abs(rotationAngle) / Mathf.Max(rotationDuration, 0.01f);

        lid.transform.localRotation = Quaternion.RotateTowards(
            lid.transform.localRotation, target, degreesPerSecond * Time.deltaTime);

        if (_cupsInside.Count == 1 && childGameObjects.Count > 1 && IsOpen)
        {
            GameObject nextActive = childGameObjects.FirstOrDefault();
            nextActive.SetActive(false);
            childGameObjects.Remove(nextActive);
            _cupsInside.Remove(_cupsInside.FirstOrDefault());
        }
    }
}