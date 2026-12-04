using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class CookiesBehaviour : MonoBehaviour
{
    public TMP_Text label;
    public Transform start;
    public Transform end;
    public float animationDuration = 10f;
    private float _progress = 0f;
    private const string activatorTag = "TeaCup";
    private HashSet<Collider> _inside = new();

    void Start()
    {
        label.gameObject.SetActive(false);
        label.alpha = 1f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!label.gameObject.activeSelf && other.CompareTag(activatorTag))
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

        if (!label.gameObject.activeSelf)
        {
            foreach (var cup in _inside)
            {
                var sweetenedCup = cup.GetComponentInParent<TeaCupBehaviour>();
                if (sweetenedCup.IsSweetened)
                {
                    label.gameObject.SetActive(true);
                    break;
                }
            }

            if(label.gameObject.activeSelf)
            {
                for (int i = 0; i < _inside.Count; i++)
                {
                    _inside.RemoveWhere(x => x.GetComponentIndex() == i);
                }
            }
        }

        if (label.gameObject.activeSelf && _progress < 1f)
        {
            _progress = Mathf.MoveTowards(_progress, 1f, Time.deltaTime / Mathf.Max(animationDuration, 0.01f));
            label.gameObject.transform.localPosition = Vector3.Lerp(start.localPosition, end.localPosition, _progress);
            label.gameObject.transform.localScale = Vector3.Lerp(start.localScale, end.localScale, _progress);
            label.alpha = 1f - _progress * animationDuration * 0.25f;
        }
    }
}
