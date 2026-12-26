using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class DraggableItem : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler
{
    public Transform nearestTransform;
    private Transform secondClosestTransform;
    public bool check;
    public bool topElement;
    public Touch touch;

    private void Update()
    {
        // Check if there are any touches
        if (Input.touchCount > 0)
        {
            // Use the first touch
            touch = Input.GetTouch(0);

            // Set the object's position to the touch position
            //transform.position = touch.position;

            // You can also check for specific touch phases if needed
            // For example, only move the object when the touch begins
            if (touch.phase == TouchPhase.Began)
            {
                // Do something when the touch begins
            }
        }
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        if(topElement)
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(topElement)
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(topElement)
        {
            nearestTransform = FindNearestTransform();
            TileCell temp = nearestTransform.gameObject.GetComponent<TileCell>();
                    // Check if the nearest transform overlaps with any tile
            if (nearestTransform != null && IsOverlapping(nearestTransform))
            {
                        // If yes, find the second closest transform
                secondClosestTransform = FindSecondClosestTransform();
                        // Move the UI element to the second closest transform
                if (secondClosestTransform != null)
                {
                    transform.position = secondClosestTransform.position;
                }
            }
            else
            {
                        // Snap the UI element to the nearest transform
                if (nearestTransform != null)
                {
                    transform.position = nearestTransform.position;
                    this.gameObject.transform.parent.parent.GetComponent<TileBoard>().AddNewRow();
                }
            }
        }
    }
    private bool CheckCondition(Transform transform, Transform tilesInList)
    {
        if(transform == tilesInList)
        {
            return true;
        }
        else
        {
            return false;   
        }
    }

    private Transform FindNearestTransform()
    {
        Transform nearest = null;
        float minDistance = float.MaxValue;
        foreach (Transform targetTransform in gameObject.transform.parent.GetComponent<TileGrid>().allCells)
        {
            float distance = Vector3.Distance(transform.position, targetTransform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = targetTransform;
            }
        }
        return nearest;
    }

    public bool IsOverlapping(Transform target)
    {
        Tile temp1 = null;
        Tile temp2 = null;

        foreach (Tile tile in gameObject.transform.parent.parent.GetComponent<TileBoard>().tiles)
        {
            if (tile.transform != null && tile.transform.position == target.position)
            {
                temp1 = this.gameObject.GetComponent<Tile>();
                temp2 = tile;
                if(tile.gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text == this.gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text)
                {
                    gameObject.transform.parent.parent.GetComponent<TileBoard>().success.Play();
                    this.gameObject.transform.parent.parent.GetComponent<TileBoard>().MergeTiles(temp1, temp2);


                    StartCoroutine(this.gameObject.transform.parent.GetComponent<TileGrid>().tempCCC());

                    #region modified code
                    //if (tile.gameObject.GetComponent<DraggableItem>().topElement)
                    //{
                    //    this.gameObject.transform.parent.parent.GetComponent<TileBoard>().MergeTiles(temp1, temp2);
                    //}
                    //else
                    //{
                    //    this.gameObject.transform.position = this.gameObject.GetComponent<Tile>().prevPos;
                    //}
                    #endregion
                }
                else
                {
                    // send it to previous position it held before
                    this.gameObject.transform.position = this.gameObject.GetComponent<Tile>().prevPos;
                }
                return true;
            }
        }
        return false;
    }

    private Transform FindSecondClosestTransform()
    {
        Transform secondClosest = null;
        float minDistance = float.MaxValue;

        foreach (Transform targetTransform in gameObject.transform.parent.GetComponent<TileGrid>().allCells)
        {
            if (targetTransform != nearestTransform)
            {
                float distance = Vector3.Distance(transform.position, targetTransform.position);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    secondClosest = targetTransform;
                }
            }
        }

        return secondClosest;
    }

























    //private Transform FindNearestTransform()
    //{
    //    Transform nearest = null;
    //    float minDistance = float.MaxValue;

    //    foreach (Transform targetTransform in gameObject.transform.parent.GetComponent<TileGrid>().allCells)
    //    {
    //        float distance = Vector3.Distance(transform.position, targetTransform.position);

    //        if (distance < minDistance)
    //        {
    //            minDistance = distance;
    //            nearest = targetTransform;
    //        }
    //    }

    //    return nearest;
    //}
}






























