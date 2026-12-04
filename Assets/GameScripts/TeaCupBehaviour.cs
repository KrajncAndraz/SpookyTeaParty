using System.Collections.Generic;
using UnityEngine;

public class TeaCupBehaviour : MonoBehaviour
{
    public GameObject tea;
    public float animationDuration = 120f;
    public Transform _emptyTrasform, _fullTransform;
    public ParticleSystem steam;

    private const string TeaPotTag = "TeaPot";
    private const string TeaBoxTag = "TeaBox";
    private const string SugarTag = "Sugar";

    private HashSet<Collider> _inside = new();
    private float _progress = 0f;
    public bool IsSteaming = false;
    public bool IsSweetened = false;
    public bool IsInContactWithBox = false;

    void OnTriggerEnter(Collider other)
    {
        if (!IsSteaming && (other.CompareTag(TeaPotTag) || other.CompareTag(TeaBoxTag)))
        {
            _inside.Add(other);
        }

        if (IsSteaming && other.CompareTag(SugarTag))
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

        if (!IsSteaming)
        {
            bool hasPot = false, hasOpenBox = false;
            foreach (var c in _inside)
            {
                var pot = c.GetComponentInParent<TeaPotBehaviour>();
                if (pot != null && pot.IsAnimating) hasPot = true;

                var box = c.GetComponentInParent<TeaBoxBehaviour>();
                if (box != null && box.IsOpen)
                {
                    hasOpenBox = true;
                    IsInContactWithBox = true;
                }
                else
                {
                    IsInContactWithBox = false;
                }
            }

            if (hasPot && hasOpenBox)
            {
                IsSteaming = true;
                if (steam != null)
                {
                    steam.Play();
                }
            }
        }
        else
        {
            bool hasSugar = false;
            foreach (var c in _inside)
            {
                if (c.CompareTag(SugarTag))
                {
                    hasSugar = true;
                }
            }

            if (hasSugar)
            {
                IsSweetened = true;
                if (steam != null)
                {
                    steam.Stop();
                }
            }
        }

        if (IsSteaming && _progress < 1f)
        {
            _progress = Mathf.MoveTowards(_progress, 1f, Time.deltaTime / Mathf.Max(animationDuration, 0.01f));
            tea.transform.localPosition = Vector3.Lerp(_emptyTrasform.localPosition, _fullTransform.localPosition, _progress);
            tea.transform.localRotation = Quaternion.Slerp(_emptyTrasform.localRotation, _fullTransform.localRotation, _progress);
            tea.transform.localScale = Vector3.Lerp(_emptyTrasform.localScale, _fullTransform.localScale, _progress);
        }
    }
}