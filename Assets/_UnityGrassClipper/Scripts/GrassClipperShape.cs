using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class GrassClipperShape : MonoBehaviour
{
    public static List<GrassClipperShape> Instances = new List<GrassClipperShape>();
    
    public enum ShapeType
    {
        Box = 0,
        Sphere = 1
    }

    [SerializeField] private ShapeType shape;
    [SerializeField] private Vector3 additionalSize = Vector3.zero;
    
    [SerializeField] private bool sizeBasedOnChildBounds = false;
    public bool SizeBasedOnChildBounds => sizeBasedOnChildBounds;

    private Bounds b = new Bounds();
    public Bounds Bounds => b;

    private void OnEnable()
    {
        Instances.Add(this);
    }
    
    private void OnDisable()
    {
        Instances.Remove(this);
    }

    private void OnValidate()
    {
        if (FindFirstObjectByType<GrassClipperManager>(FindObjectsInactive.Exclude) == null)
            Debug.LogWarning("No active GrassClipperManager found in the scene!");
    }

    private void FixedUpdate()
    {
        if (SizeBasedOnChildBounds)
            b = GetCombinedChildBounds();
    }

    public Matrix4x4 GetInverseMatrix()
    {
        if (SizeBasedOnChildBounds)
        {
            // Only account for position and rotation
            Matrix4x4 boundsMatrix = Matrix4x4.TRS(
                transform.TransformPoint(b.center),
                transform.rotation,
                Vector3.one // don't scale
            );

            return boundsMatrix.inverse;
        }
        else
        {
            return transform.localToWorldMatrix.inverse;
        }
    }

    public Vector3 GetSize()
    {
        if (SizeBasedOnChildBounds)
            return (b.size * 0.5f) + additionalSize;
        
        if (shape == ShapeType.Box)
            return Vector3.one * 0.5f;

        return new Vector3(1f, 0, 0);
    }

    [ContextMenu("Get Bounds")]
    public Bounds GetCombinedChildBounds()
    {
        Renderer[] bounds = GetComponentsInChildren<Renderer>(false);
        
        if (bounds.Length == 0)
            return new Bounds(Vector3.zero, Vector3.zero);

        b = new Bounds(
            transform.InverseTransformPoint(bounds[0].bounds.center),
            transform.InverseTransformVector(bounds[0].bounds.size)
        );

        foreach (var col in bounds)
        {
            Bounds localBounds = new Bounds(
                transform.InverseTransformPoint(col.bounds.center),
                transform.InverseTransformVector(col.bounds.size)
            );
            b.Encapsulate(localBounds);
        }

        return b;
    }

    public int GetShapeType()
    {
        return (int)shape;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if (shape == ShapeType.Box)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero, Vector3.one);

            if (SizeBasedOnChildBounds)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawWireCube(b.center, b.size);
            }
        }
        else if (shape == ShapeType.Sphere)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireSphere(Vector3.zero, 1f);
        }
    }
}
