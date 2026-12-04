using System.Collections.Generic;
using UnityEngine;

public class TeaPotBehaviour : MonoBehaviour
{
    public GameObject lid;
    public Transform closed;
    public Transform open;
    public float animationDuration = 2f;

    private HashSet<Collider> _boxesInside = new();
    private HashSet<Collider> _cupsInside = new();
    private const string openerTag = "TeaBox";
    private float _progress = 0f;
    public bool IsAnimating = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(openerTag))
        {
            _boxesInside.Add(other);
        }

        var cup = other.GetComponentInParent<TeaCupBehaviour>();
        if (cup != null && !cup.IsSteaming)
        {
            _cupsInside.Add(other);
        }
    }

    void OnTriggerExit(Collider other)
    {
        _boxesInside.Remove(other);
        _cupsInside.Remove(other);
    }

    void Update()
    {
        _boxesInside.RemoveWhere(c => c == null || !c.gameObject.activeInHierarchy || !c.enabled);
        _cupsInside.RemoveWhere(c => c == null || !c.gameObject.activeInHierarchy || !c.enabled);

        _cupsInside.RemoveWhere(c =>
        {
            var cup = c.GetComponentInParent<TeaCupBehaviour>();
            return cup == null || cup.IsSteaming;
        });

        if (!IsAnimating && _boxesInside.Count > 0 && _cupsInside.Count > 0)
        {
            bool hasBox = false, hasCup = false;
            foreach (var b in _boxesInside)
            {
                var box = b.GetComponentInParent<TeaBoxBehaviour>();
                if (box != null && box.IsOpen)
                {
                    hasBox = true;
                    break;
                }
            }
            foreach (var c in _cupsInside)
            {
                var cup = c.GetComponentInParent<TeaCupBehaviour>();
                if (cup != null && cup.IsInContactWithBox)
                {
                    hasCup = true;
                    break;
                }
            }

            if(hasBox && hasCup)
            {
                IsAnimating = true;
            }
        }

        if (IsAnimating)
        {
            _progress = Mathf.MoveTowards(_progress, 2f, Time.deltaTime / Mathf.Max(animationDuration, 0.01f));

            lid.transform.localPosition = _progress <= 1f
                ? Vector3.Lerp(closed.localPosition, open.localPosition, _progress)
                : Vector3.Lerp(open.localPosition, closed.localPosition, _progress - 1f);

            if (_progress >= 2f)
            {
                IsAnimating = false;
                _progress = 0f;
            }
        }
    }
}