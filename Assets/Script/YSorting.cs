using UnityEngine;
using UnityEngine.Rendering;

public class YSorting : MonoBehaviour
{
    public Transform sortPoint;

    private SortingGroup sortingGroup;

    private void Awake()
    {
        sortingGroup = GetComponent<SortingGroup>();
    }

    private void LateUpdate()
    {
        if (sortingGroup == null || sortPoint == null)
            return;

        sortingGroup.sortingOrder =
            Mathf.RoundToInt(-sortPoint.position.y * 1000f);
    }
}
