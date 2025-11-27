using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class GrassClipperManager : MonoBehaviour
{
    [Header("Shader needs to compile a max on initialization. Changing this requires a Unity editor reboot!")]
    public int maxShapes = 16;

    Matrix4x4[] inv;
    Vector4[] size;
    float[] type;

    void Awake()
    {
        inv = new Matrix4x4[maxShapes];
        size = new Vector4[maxShapes];
        type = new float[maxShapes];
    }

    void LateUpdate()
    {
        int count = 0;
        
        inv = new Matrix4x4[maxShapes];
        size = new Vector4[maxShapes];
        type = new float[maxShapes];

        foreach (var c in GrassClipperShape.Instances)
        {
            if (!c.gameObject.activeInHierarchy)
                continue;
            
            if (count >= maxShapes)
                break;

            inv[count] = c.GetInverseMatrix();
            size[count] = c.GetSize();
            type[count] = c.GetShapeType();

            count++;
        }
        
        Shader.SetGlobalInteger("_ShapeCount", count);
        Shader.SetGlobalMatrixArray("_ShapeInvMatrix", inv);
        Shader.SetGlobalVectorArray("_ShapeParams", size);
        Shader.SetGlobalFloatArray("_ShapeType", type);
    }
}
