using UnityEngine;
using UnityEditor;

public class AutoColliders
{
    [MenuItem("Tools/Jose/Generar Colliders")]
    static void GenerarColliders()
    {
        int contador = 0;

        foreach (GameObject objeto in Selection.gameObjects)
        {
            if (EditorUtility.IsPersistent(objeto))
                continue;

            MeshFilter[] meshes =
                objeto.GetComponentsInChildren<MeshFilter>();

            foreach (MeshFilter mesh in meshes)
            {
                if (mesh.sharedMesh == null)
                    continue;

                if (mesh.GetComponent<Collider>() != null)
                    continue;

                if (mesh.GetComponentInParent<Rigidbody>() != null)
                    continue;

                MeshCollider collider =
                    Undo.AddComponent<MeshCollider>(mesh.gameObject);

                collider.sharedMesh = mesh.sharedMesh;

                contador++;
            }
        }

        Debug.Log("Colliders generados: " + contador);
    }
}
