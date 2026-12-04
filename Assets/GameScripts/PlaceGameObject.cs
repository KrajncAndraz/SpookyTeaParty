using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class PlaceGameObject : MonoBehaviour
{
    private ARTrackedImageManager _trackedImageManager;
    public GameObject[] ArPrefabs;
    private readonly Dictionary<TrackableId, GameObject> _instantiatedPrefabs = new Dictionary<TrackableId, GameObject>();

    void Awake()
    {
        _trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        _trackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    }

    void OnDisable()
    {
        _trackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            var imageName = trackedImage.referenceImage.name;

            foreach (var curPrefab in ArPrefabs)
            {
                if (string.Compare(curPrefab.name, imageName, StringComparison.OrdinalIgnoreCase) == 0
                    && !_instantiatedPrefabs.ContainsKey(trackedImage.trackableId))
                {
                    var newPrefab = Instantiate(curPrefab, trackedImage.transform);
                    _instantiatedPrefabs[trackedImage.trackableId] = newPrefab;
                }
            }
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            if (_instantiatedPrefabs.TryGetValue(trackedImage.trackableId, out var prefab))
            {
                prefab.SetActive(trackedImage.trackingState == TrackingState.Tracking);
            }
        }

        foreach (var removed in eventArgs.removed)
        {
            TrackableId trackableId = removed.Key;

            if (_instantiatedPrefabs.TryGetValue(trackableId, out var prefab))
            {
                Destroy(prefab);
                _instantiatedPrefabs.Remove(trackableId);
            }
        }
    }
}