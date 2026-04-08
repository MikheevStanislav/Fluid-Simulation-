using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class Math : MonoBehaviour
{
    static public float Function_of_density(float radius, float dst)
    {
        float volue = Mathf.PI * Mathf.Pow(radius, 8) / 4;
        float value = Mathf.Max(0, radius * radius - dst * dst);
        return (value * value * value / volue);
    }
    static public float Function_of_density_diff(float radius, float dst)
    {
        if (dst > radius) return 0;
        float f = radius * radius - dst * dst;
        float scale = 24 / (Mathf.PI * Mathf.Pow(radius, 8));
        return (scale * dst * f * f);
    }
    static public float Density_calculation(Vector2 ParticlePosition)
    {
        float density = 0;

        //Optimize
        foreach (Vector2 PositionsAnotherParticles in GameManager.Instance.MoleculesPositions)
        {
            if (PositionsAnotherParticles != null)
            {
                
                float dst = (ParticlePosition - PositionsAnotherParticles).magnitude;
                float influence = Function_of_density(GameManager.Instance.smoothingRadius, dst);
                density += GameManager.Instance.mass * influence;
            }
        }

        return (density);
    }
    static public float ConvertDensityToPressure(float density)
    {
        return (GameManager.Instance.pressureMultiplier * (density - GameManager.Instance.targetdencity));
    }
    Vector2 CalculatePressureForce(Vector2 X)
    {
        Vector2 pressureForce = Vector2.zero;
        Vector3 Xposition = transform.position;

        for (int i = 0; i < GameManager.Instance.numberOfCircles; i++)
        {
            Vector3 Yposition = GameManager.Instance.MoleculesPositions[i];
            float dst = (Xposition - Yposition).magnitude;
            if (dst < 0)
                continue;
            Vector2 dir = Xposition - Yposition / dst;
            float slope = Function_of_density_diff(GameManager.Instance.smoothingRadius, dst);
            float density = Density_calculation(Yposition);
            pressureForce += -ConvertDensityToPressure(density)*dir * slope * GameManager.Instance.mass/density;
        }
        return (pressureForce);
    }
    static public void UpdateDensities()
    {
        Parallel.For(0, GameManager.Instance.numberOfCircles, i =>
        {
            GameManager.Instance.densities[i] = Density_calculation(GameManager.Instance.MoleculesPositions[i]);
        }
        );
        //for(int i =0; i < GameManager.Instance.numberOfCircles; i++)
          //GameManager.Instance.densities[i] = Density_calculation(GameManager.Instance.MoleculesPositions[i]); 
        
    }
}
