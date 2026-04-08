using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ParticlesGenerator : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GenerateCircles();
        if (GameManager.Instance.Molecules.Length == GameManager.Instance.numberOfCircles)
            Debug.Log("Yes");
        else
            Debug.Log("No");

    }
    private void GenerateCircles()
    {
        Vector3 startPosition;
        int circlePerRow = (int)Mathf.Sqrt(GameManager.Instance.numberOfCircles);
        int circlePerCol = (GameManager.Instance.numberOfCircles - 1) / (circlePerRow - 1);
        float spacing = GameManager.Instance.spacebetweenCircle + GameManager.Instance.particleRadius;

        for(int i = 0; i < GameManager.Instance.numberOfCircles; i++) 
        {

            startPosition = new Vector3((i % circlePerRow - circlePerCol / 2f + 0.5f) * spacing, (i / circlePerRow - circlePerCol / 2f + 0.5f) * spacing, 0);

            GameObject particles = new GameObject("BlueCircle" + i);


            SpriteRenderer spriteRenderer = particles.AddComponent<SpriteRenderer>();


            spriteRenderer.sprite = Resources.Load<Sprite>("Circle");


            spriteRenderer.color = new Color(0f / 255f, 0f / 255f, 205f / 255f);
            particles.transform.localScale = new Vector3(GameManager.Instance.particleRadius, GameManager.Instance.particleRadius, 1);
            particles.transform.position = startPosition;
            ParticlesPhysic particlesPhysic = particles.AddComponent<ParticlesPhysic>();
            particlesPhysic.Position = particles.transform.position;
            particlesPhysic.Index = i;
            GameManager.Instance.Molecules[i] = particles;
            GameManager.Instance.MoleculesPositions[i] = startPosition;

        }
        Math.UpdateDensities();
    }
}
