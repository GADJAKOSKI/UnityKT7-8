using UnityEngine;

public class BubbleSortCubes : MonoBehaviour
{
    [Header("Cubes")]
    public Transform[] cubes;

    [Header("Arrangement")]
    public Transform startPoint;
    public float spacing = 0.3f;

    public void SortAndArrange()
    {
        for (int i = 0; i < cubes.Length - 1; i++)
        {
            for (int j = 0; j < cubes.Length - 1 - i; j++)
            {
                float volumeA = GetVolume(cubes[j]);
                float volumeB = GetVolume(cubes[j + 1]);

                if (volumeA < volumeB)
                {
                    Transform temp = cubes[j];

                    cubes[j] = cubes[j + 1];

                    cubes[j + 1] = temp;
                }
            }
        }

        float currentX = 0f;

        for (int i = 0; i < cubes.Length; i++)
        {
            Renderer cubeRenderer = cubes[i].GetComponent<Renderer>();

            float width = cubeRenderer.bounds.size.x;

            Vector3 position = startPoint.position;

            position.x += currentX + width / 2f;

            cubes[i].position = position;

            currentX += width + spacing;
        }
    }

    private float GetVolume(Transform cube)
    {
        Vector3 scale = cube.lossyScale;

        return scale.x * scale.y * scale.z;
    }
}
